namespace VulnerableWebApi.Services
{
    public class AuthService
    {
        public bool Login(string username, string password)
        {
            if (username == "admin" && password == "password123")
            {
                return true;
            }

            return false;
        }
    }
}
