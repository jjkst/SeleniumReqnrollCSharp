using NLog;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using SeleniumReqnrollCSharp.Support;
using System.Reflection;

namespace SeleniumReqnrollCSharp.Hooks;

[Binding]
public sealed class TestHooks(FeatureContext featureContext, ScenarioContext scenarioContext)
{
    public static string RuntimeDirectory = Directory.GetParent(Assembly.GetExecutingAssembly().Location)!.FullName;
    public static string ProjectDirectory = Directory.GetParent(Assembly.GetExecutingAssembly().Location)!.Parent!.Parent!.Parent!.FullName;
    public static Logger Logger = null!;

    public static string TargetUrl { get; set; } = string.Empty;
    public static string TestEnvironment { get; set; } = string.Empty;
    public static string Username { get; set; } = string.Empty;
    public static string Password { get; set; } = string.Empty;
    public static string Browser { get; set; } = string.Empty;
    public static bool HeadlessMode { get; set; }

    private const string DriverKey = "WebDriver";

    public static IWebDriver GetDriver(ScenarioContext context) => context.Get<IWebDriver>(DriverKey);

    private static string GetParameter(TestContext testContext, string name, string defaultValue) =>
        testContext.Properties.Contains(name) ? testContext.Properties[name]!.ToString()! : defaultValue;

    #region TestRun

    [BeforeTestRun]
    public static void BeforeTestRun(TestContext testContext)
    {
        LogManager.Setup().LoadConfigurationFromFile("nlog.config");
        Logger = LogManager.GetCurrentClassLogger();

        TestEnvironment = GetParameter(testContext, "Environment", "Dev");
        TargetUrl = GetParameter(testContext, "BaseUrl", "https://www.saucedemo.com");
        Browser = GetParameter(testContext, "Browser", "Chrome");
        HeadlessMode = Convert.ToBoolean(GetParameter(testContext, "HeadlessMode", "true"));
        Username = GetParameter(testContext, "Username", "standard_user");
        Password = GetParameter(testContext, "Password", "secret_sauce");

        Logger.Info("==================== Test Run Started ====================");
        Logger.Info($"  Environment: {TestEnvironment}");
        Logger.Info($"  Target URL:  {TargetUrl}");
    }

    [AfterTestRun]
    public static void AfterTestRun()
    {
        Logger.Info("==================== Test Run Finished ====================");
        LogManager.Shutdown();
    }

    #endregion

    #region Feature

    [BeforeFeature]
    public static void BeforeFeature(FeatureContext featureContext)
    {
        Logger.Info($"---------- Feature Started: {featureContext.FeatureInfo.Title} ----------");
    }

    [AfterFeature]
    public static void AfterFeature(FeatureContext featureContext)
    {
        Logger.Info($"---------- Feature Finished: {featureContext.FeatureInfo.Title} ----------");
    }

    #endregion

    #region Scenario

    [BeforeScenario]
    public void BeforeScenario()
    {
        IWebDriver driver;
        switch (Browser.ToLower())
        {
            case "chrome":
                var chromeOptions = new ChromeOptions();
                chromeOptions.AddArgument("--start-maximized");
                chromeOptions.AddArgument("--disable-search-engine-choice-screen");
                chromeOptions.AddUserProfilePreference("credentials_enable_service", false);
                chromeOptions.AddUserProfilePreference("profile.password_manager_enabled", false);
                chromeOptions.AddUserProfilePreference("profile.password_manager_leak_detection", false);
                chromeOptions.AddExcludedArgument("enable-automation");
                if (HeadlessMode) chromeOptions.AddArgument("--headless");
                var chromeService = ChromeDriverService.CreateDefaultService(RuntimeDirectory);
                driver = new ChromeDriver(chromeService, chromeOptions);
                break;
            case "edge":
                var edgeOptions = new EdgeOptions();
                edgeOptions.AddArgument("--start-maximized");
                if (HeadlessMode) edgeOptions.AddArgument("--headless");
                var edgeService = EdgeDriverService.CreateDefaultService(RuntimeDirectory);
                driver = new EdgeDriver(edgeService, edgeOptions);
                break;
            default:
                throw new Exception($"Browser type '{Browser}' is not supported");
        }

        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(0);
        driver.Navigate().GoToUrl(TargetUrl);
        scenarioContext.Set(driver, DriverKey);

        Logger.Info($"  Scenario Started: {scenarioContext.ScenarioInfo.Title}");
        Logger.Info($"    Browser: {Browser} | Headless: {HeadlessMode}");
    }

    [AfterScenario]
    public void AfterScenario()
    {
        var status = scenarioContext.TestError == null ? "PASSED" : "FAILED";
        Logger.Info($"  Scenario Finished: {scenarioContext.ScenarioInfo.Title} [{status}]");

        if (scenarioContext.TestError != null)
            Logger.Error($"  Error: {scenarioContext.TestError.Message}");

        var driver = GetDriver(scenarioContext);

        var filename = scenarioContext.ScenarioInfo.Title.Replace(" ", string.Empty);
        Directory.CreateDirectory($"{ProjectDirectory}/TestResults");
        var screenshot = Functions.TakeScreenshot(driver);
        if (screenshot.Length > 0)
            File.WriteAllBytes($"{ProjectDirectory}/TestResults/{filename}.png", screenshot);

        driver.Quit();
    }

    #endregion

    #region Steps

    [BeforeStep]
    public void BeforeStep()
    {
        Logger.Info($"    Step: {scenarioContext.StepContext.StepInfo.StepDefinitionType} {scenarioContext.StepContext.StepInfo.Text}");
    }

    [AfterStep]
    public void AfterStep()
    {
        if (scenarioContext.TestError != null)
            Logger.Error($"    Step Failed: {scenarioContext.StepContext.StepInfo.Text}");
    }

    #endregion
}
