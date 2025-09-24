using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace iSBMarkingConfig.Utils
{
    public static class JsonUtils
    {

        private static readonly JsonSerializerSettings JsonSettings =
            new()
            {
                DateFormatString = "yyyy-MM-ddTH:mm:ss",
            };

        public static readonly JsonSerializerSettings JsonSettingsUtc =
            new()
            {
                Converters = new List<JsonConverter>
                {
                    new IsoDateTimeConverter
                    {
                        DateTimeStyles = DateTimeStyles.AdjustToUniversal,
                    }
                }
            };


        /// <summary>
        /// Gets the object to json.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data">The data.</param>
        /// <returns>System.String.</returns>
        public static string GetObjectToJson<T>(T data)
        {
            return GetObjectToJson(data, JsonSettings);
        }

        /// <summary>
        /// Gets the object to json.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data">The data.</param>
        /// <param name="settings">The settings.</param>
        /// <returns>System.String.</returns>
        public static string GetObjectToJson<T>(T data, JsonSerializerSettings settings)
        {
            return JsonConvert.SerializeObject(data, settings);
        }

        /// <summary>
        /// Gets the object from json.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="json">The json.</param>
        /// <returns>T.</returns>
        public static T GetObjectFromJson<T>(string json)
        {
            return GetObjectFromJson<T>(json, JsonSettings);
        }

        /// <summary>
        /// Gets the object from json.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="json">The json.</param>
        /// <param name="settings">The settings.</param>
        /// <returns>T.</returns>
        public static T GetObjectFromJson<T>(string json, JsonSerializerSettings settings)
        {
            return JsonConvert.DeserializeObject<T>(json, settings);
        }

        /// <summary>
        /// The log suffix
        /// </summary>
        public static readonly string LogSuffix = "".PadLeft(25, '=');

        /// <summary>
        /// The log suffix
        /// </summary>
        public static string LogSuffix2 = "".PadLeft(30, '-');

    }
}
