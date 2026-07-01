using UnityEngine;

namespace CardGame.Client.Auth
{
    public sealed class TokenStorage
    {
        private const string USER_NAME_KEY = "user_name";
        private const string USER_ID_KEY = "user_id";
        private const string REFRESH_TOKEN_KEY = "refresh_token";

        public static void SaveUserName(string userName)
        {
            PlayerPrefs.SetString(USER_NAME_KEY, userName);
            PlayerPrefs.Save();
        }

        public static void SaveUserId(string userId)
        {
            PlayerPrefs.SetString(USER_ID_KEY, userId);
            PlayerPrefs.Save();
        }

        public static void SaveRefreshToken(string refreshToken)
        {
            PlayerPrefs.SetString(REFRESH_TOKEN_KEY, refreshToken);
            PlayerPrefs.Save();
        }

        public static string GetUserName()
        {
            return PlayerPrefs.GetString(USER_NAME_KEY, string.Empty);
        }

        public static string GetUserId()
        {
            return PlayerPrefs.GetString(USER_ID_KEY, string.Empty);
        }

        public static string GetRefreshToken()
        {
            return PlayerPrefs.GetString(REFRESH_TOKEN_KEY, string.Empty);
        }

        public static void Clear()
        {
            PlayerPrefs.DeleteKey(USER_NAME_KEY);
            PlayerPrefs.DeleteKey(REFRESH_TOKEN_KEY);
            PlayerPrefs.Save();
        }
    }
}