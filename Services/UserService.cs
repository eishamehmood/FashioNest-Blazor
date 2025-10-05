namespace Blazor.Services
{
    public class UserService
    {
        private string? _loggedInUserEmail;

        public string? LoggedInUserEmail
        {
            get => _loggedInUserEmail;
            set => _loggedInUserEmail = value;
        }

        public void Logout()
        {
            _loggedInUserEmail = null; // Clear the email on logout
        }
    }
}
