using System;

namespace KalaConnect
{
    public static class Session
    {
        public static int LoggedInUserID { get; set; } = 0;
        public static string Role { get; set; } = string.Empty;

        public static bool IsLoggedIn()
        {
            return LoggedInUserID > 0;
        }

        public static void Logout()
        {
            LoggedInUserID = 0;
            Role = string.Empty;
        }
    }
}
