using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Newtonsoft.Json;

namespace iSBMarkingConfig.Models
{
    /// <summary>
    /// Значение
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class SettingsValue<T>
    {
        /// <summary>
        /// Значение
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        [JsonProperty("value")]
        public T Value { get; set; }

        /// <summary>
        /// Тип значения
        /// </summary>
        /// <value>
        /// The type of the script value.
        /// </value>
        [JsonProperty("value_type")]
        public EnSettingsValueType SettingsValueType { get; set; }

        /// <summary>
        /// Примечание
        /// </summary>
        /// <value>
        /// The note.
        /// </value>
        [JsonProperty("note")]
        public string Note { get; set; }
    }
}
