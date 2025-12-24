using System.Text.Json;
using Microsoft.AspNetCore.Http;

    namespace Sales.Web.Extensions
    {
        public static class SessionExtensions
        {
            // Phương thức lưu đối tượng vào Session (chuyển đổi sang JSON)
            public static void Set<T>(this ISession session, string key, T value)
            {
                session.SetString(key, JsonSerializer.Serialize(value));
            }

            // Phương thức lấy đối tượng từ Session (chuyển đổi từ JSON)
            public static T Get<T>(this ISession session, string key)
            {
                var value = session.GetString(key);
                // Trả về đối tượng đã được Deserialize hoặc giá trị mặc định nếu null
                return value == null ? default : JsonSerializer.Deserialize<T>(value);
            }
        }
    }

