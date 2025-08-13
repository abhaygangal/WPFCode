using Microsoft.Extensions.Logging;
using Strxr.Trader.Common.Constants;
using Strxr.Trader.Common.Utils;

namespace Strxr.Trader.Common.Helpers
{
    public static class LocalStorageHelper
    {
        private static readonly string BaseStorageFolderPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            CommonStaticHelper.ApplicationState.AppSettings.Environment.ToString(),
            AppConstants.AppShortName,
            AppUtils.GetProductVersion());

        private static readonly string TokenFileName = Path.Combine(BaseStorageFolderPath, AppConstants.TokenFileName);

        private static readonly string ConnectionIdFileName =
            Path.Combine(BaseStorageFolderPath, AppConstants.ConnectionIdFileName);

        private static readonly string UserInfoFileName =
            Path.Combine(BaseStorageFolderPath, AppConstants.UserInfoFileName);

        public static readonly string LayoutsFolderName =
            Path.Combine(BaseStorageFolderPath, AppConstants.LayoutsFolderName);

        public static readonly string WindowSettingsFileName =
            Path.Combine(BaseStorageFolderPath, AppConstants.WindowSettingsFileName);

        public static void CheckFolderForFileName(string fileName)
        {
            var directory = Path.GetDirectoryName(fileName);
            if (directory != null && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
                CommonStaticHelper.GlobalLogger.LogInformation($"Created folder {directory}");
            }
        }

        public static void SaveToFile(string fileName, string content, bool encrypt = false)
        {
            try
            {
                if (encrypt)
                {
                    content = EncryptionHelper.Encrypt(content);
                }

                CheckFolderForFileName(fileName);

                File.WriteAllText(fileName, content);
                CommonStaticHelper.GlobalLogger.LogInformation($"Successfully saved content to file {fileName}");
            }
            catch (Exception ex)
            {
                CommonStaticHelper.GlobalLogger.LogError(ex, $"Failed to save content to file {fileName}");
            }
        }

        public static string? ReadStringFromFile(string fileName, bool decrypt = false)
        {
            try
            {
                if (!File.Exists(fileName))
                {
                    CommonStaticHelper.GlobalLogger.LogError($"Cannot read from file. File does not exist {fileName}");
                    return null;
                }

                var content = File.ReadAllText(fileName);
                CommonStaticHelper.GlobalLogger.LogInformation($"Successfully read content from file {fileName}");
                return decrypt ? EncryptionHelper.Decrypt(content) : content;
            }
            catch (Exception ex)
            {
                CommonStaticHelper.GlobalLogger.LogError(ex, $"Failed to read content from file {fileName}");
                return null;
            }
        }



        public static void SaveToken(string token)
        {
            SaveToFile(TokenFileName, token, true);
        }

        public static string? LoadToken()
        {
            return ReadStringFromFile(TokenFileName, true);
        }

        public static void SaveConnectionId(string connectionId)
        {
            SaveToFile(ConnectionIdFileName, connectionId);
        }

        public static string? LoadConnectionId()
        {
            return ReadStringFromFile(ConnectionIdFileName);
        }
        public static void SaveUserInfo(string? userName, bool remember)
        {
            var rememberUser = remember ? "Y" : "N";
            var userInfo = @$"{rememberUser}|{userName}";
            SaveToFile(UserInfoFileName, userInfo);
        }

        public static string? LoadUserInfo()
        {
            var userInfo = ReadStringFromFile(UserInfoFileName);
            if (string.IsNullOrEmpty(userInfo)) return null;
            var userInfoParts = userInfo.Split("|");
            if (userInfoParts.Length != 2) return null;
            return userInfoParts[0] == "Y" ? userInfoParts[1] : null;
        }

    }
}
