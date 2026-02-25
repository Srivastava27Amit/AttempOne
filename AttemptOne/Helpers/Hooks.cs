using AventStack.ExtentReports;
using AventStack.ExtentReports.Gherkin.Model;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports.Reporter.Configuration;
using NUnit.Framework;
using TechTalk.SpecFlow;

namespace AttemptOne.Helpers
{
    [Binding]
    public sealed class Hooks
    {

        protected static AventStack.ExtentReports.ExtentReports? _extent;
        [ThreadStatic]
        protected static ExtentTest? featureName;
        [ThreadStatic]
        protected static string currentTestName;
        [ThreadStatic]
        private static ExtentTest scenario;

        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            var dir = TestContext.CurrentContext.TestDirectory + "\\";
            var fileName = "SpecFlowExtentReportV3" + ".html";

            var htmlReporter = new ExtentV3HtmlReporter(dir + fileName);

            htmlReporter.Config.Theme = Theme.Standard;
            htmlReporter.Config.ReportName = "Regression Report";
            htmlReporter.Config.DocumentTitle = "Automation Run Report";

            _extent = new AventStack.ExtentReports.ExtentReports();
            _extent.AttachReporter(htmlReporter);

            _extent.AddSystemInfo("Environment", "Local");
            _extent.AddSystemInfo("Tester", Environment.UserName);
            _extent.AddSystemInfo("MachineName", Environment.MachineName);
        }

        [BeforeFeature]
        public static void BeforeFeature()
        {
            featureName = _extent.CreateTest<Feature>(FeatureContext.Current.FeatureInfo.Title);
            Console.WriteLine("BeforeFeature");
        }
      
        [BeforeScenario]
        public void BeforeScenario()
        {
            Console.WriteLine("BeforeScenario");
            scenario = featureName.CreateNode<Scenario>(ScenarioContext.Current.ScenarioInfo.Title);
        }

        [AfterStep]
        public void InsertReportingSteps()
        {
            var stepType = ScenarioStepContext.Current.StepInfo.StepDefinitionType.ToString();
            if (ScenarioContext.Current.TestError == null)
            {
                if (stepType == "Given")
                    scenario.CreateNode<Given>(ScenarioStepContext.Current.StepInfo.Text);
                else if (stepType == "When")
                    scenario.CreateNode<When>(ScenarioStepContext.Current.StepInfo.Text);
                else if (stepType == "Then")
                    scenario.CreateNode<Then>(ScenarioStepContext.Current.StepInfo.Text);
                else if (stepType == "And")
                    scenario.CreateNode<And>(ScenarioStepContext.Current.StepInfo.Text);
            }
            else if (ScenarioContext.Current.TestError != null)
            {
                if (stepType == "Given")
                {
                    scenario.CreateNode<Given>(ScenarioStepContext.Current.StepInfo.Text).Fail(ScenarioContext.Current.TestError.Message);
                }
                else if (stepType == "When")
                {
                    scenario.CreateNode<When>(ScenarioStepContext.Current.StepInfo.Text).Fail(ScenarioContext.Current.TestError.Message);
                }
                else if (stepType == "Then")
                {
                    scenario.CreateNode<Then>(ScenarioStepContext.Current.StepInfo.Text).Fail(ScenarioContext.Current.TestError.Message);
                }
                else if (stepType == "And")
                {
                    scenario.CreateNode<And>(ScenarioStepContext.Current.StepInfo.Text).Fail(ScenarioContext.Current.TestError.Message);
                }
            }
        }

        [AfterTestRun]
        public static void AfterTestRun()
        {
            //BrowserHelper.CloseAllDrivers();
            _extent.Flush();
           
        }

        [AfterScenario]
        public static void AfterScenarioRun()
        {
            BrowserHelper.CloseAllDrivers();

        }

        public static void RenameFile()
        {
            var dir = TestContext.CurrentContext.TestDirectory + "\\";
            var oldFileName = "dashboard" + ".html";
            var newFileName = "SpecFlowExtentReport" + ".html";

            System.IO.File.Move(dir + oldFileName, dir + newFileName);
        }

    }
}
