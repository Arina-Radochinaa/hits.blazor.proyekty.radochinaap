using ProjektServerApp.Data;

namespace ProjektServerApp.Services
{
    public class AuthService
    {
        public User? CurrentUser { get; private set; }
        public bool IsAuthenticated => CurrentUser != null;
        public bool IsAdmin => CurrentUser?.Role == "Admin";

        public event Action? OnChange;

        public void Login(User user)
        {
            CurrentUser = user;
            OnChange?.Invoke();
        }

        public void Logout()
        {
            CurrentUser = null;
            OnChange?.Invoke();
        }
    }
}