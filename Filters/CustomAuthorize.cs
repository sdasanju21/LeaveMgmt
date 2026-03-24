
namespace LeaveMgmt.Filters
{
    public class CustomAuthorizeAttribute : Attribute
    {
        private readonly string UserMessage;
        public CustomAuthorizeAttribute(string message)
        {
            this.UserMessage = message;
            OnAuthorize();
        }

        public void OnAuthorize()
        {

            Console.WriteLine($"User already Authenticated {this.UserMessage}");

        }
    }

}