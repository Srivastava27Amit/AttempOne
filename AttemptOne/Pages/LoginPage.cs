namespace AttemptOne.Pages
{
    public class LoginPage : BasePage
    {
        public void EnterCred()
        {
            //OpenBrowser();
            Thread.Sleep(3000);
        }

        public void OpenLoginPAge()
        {
            NavigateToURL("https://google.com");
            Thread.Sleep(3000);
        }
    }
}
