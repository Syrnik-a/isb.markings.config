using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace iSBMarkingConfig.Models
{
    public class SettingsData
    {
        [JsonIgnore]
        public int PluginId { get; set; }

        [JsonProperty("payment_codes")]
        public SettingsValue<string> PaymentCodes { get; set; } = new()
        {
            Value = string.Empty,
            SettingsValueType = EnSettingsValueType.String,
            Note = $"Таблица соответствия видов оплаты"
        };

        [JsonProperty("tax_codes")]
        public SettingsValue<string> TaxCodes { get; set; } = new()
        {
            Value = string.Empty,
            SettingsValueType = EnSettingsValueType.String,
            Note = $"Таблица соответствия налоговых групп"
        };

        [JsonProperty("measurement_codes")]
        public SettingsValue<string> MeasurementCodes { get; set; } = new()
        {
            Value = string.Empty,
            SettingsValueType = EnSettingsValueType.String,
            Note = $"Таблица соответствия единиц измерения"
        };

        [JsonProperty("product_type_codes")]
        public SettingsValue<string> ProductTypeCodes { get; set; } = new()
        {
            Value = string.Empty,
            SettingsValueType = EnSettingsValueType.String,
            Note = $"Таблица соответствия типов товаров"
        };

        [JsonProperty("markings_url")]
        public SettingsValue<string> MarkingsUrl { get; set; } = new()
        {
            Value = "https://markirovka.sandbox.crptech.ru",
            SettingsValueType = EnSettingsValueType.String,
            Note = $"URL для проверки кодов маркировки"
        };

        [JsonProperty("markings_token")]
        public SettingsValue<string> MarkingsToken { get; set; } = new()
        {
            Value = string.Empty,
            SettingsValueType = EnSettingsValueType.String,
            Note = $"Токен для проверки кодов маркировки"
        };

        [JsonProperty("markings_document_id")]
        public SettingsValue<string> MarkingsDocumentID { get; set; } = new()
        {
            Value = "030",
            SettingsValueType = EnSettingsValueType.String,
            Note = $"Идентификатор ФОИВ"
        };

        [JsonProperty("markings_document_date")]
        public SettingsValue<string> MarkingsDocumentDate { get; set; } = new()
        {
            Value = "16.06.2022",
            SettingsValueType = EnSettingsValueType.String,
            Note = $"Дата документа"
        };

        [JsonProperty("markings_document_number")]
        public SettingsValue<string> MarkingsDocumentNumber { get; set; } = new()
        {
            Value = "174",
            SettingsValueType = EnSettingsValueType.String,
            Note = $"Номер документа"
        };

        [JsonProperty("markings_last_cdn_update")]
        public SettingsValue<DateTime> MarkingsLastCDNUpdateTime { get; set; } = new()
        {
            Value = DateTime.Now.AddDays(-1),
            SettingsValueType = EnSettingsValueType.DateTime,
            Note = $"Время последнего обновления списка CDN"
        };

        [JsonProperty("markings_cdn_list")]
        public SettingsValue<string> MarkingsCDNList { get; set; } = new()
        {
            Value = string.Empty,
            SettingsValueType = EnSettingsValueType.String,
            Note = $"Список CDN"
        };

        [JsonProperty("markings_allow_offline")]
        public SettingsValue<bool> MarkingsAllowOffline { get; set; } = new()
        {
            Value = false,
            SettingsValueType = EnSettingsValueType.Boolean,
            Note = $"Разрешение продажи товара без онлайн-проверки"
        };

        [JsonProperty("markings_local_url")]
        public SettingsValue<string> MarkingsLocalUrl { get; set; } = new()
        {
            Value = "",
            SettingsValueType = EnSettingsValueType.String,
            Note = $"URL локального модуля Честный знак"
        };

        [JsonProperty("markings_local_login")]
        public SettingsValue<string> MarkingsLocalLogin { get; set; } = new()
        {
            Value = "",
            SettingsValueType = EnSettingsValueType.String,
            Note = $"Логин локального модуля Честный знак"
        };

        [JsonProperty("markings_local_password")]
        public SettingsValue<string> MarkingsLocalPassword { get; set; } = new()
        {
            Value = "",
            SettingsValueType = EnSettingsValueType.String,
            Note = $"Пароль локального модуля Честный знак"
        };

        [JsonProperty("markings_online_timeout")]
        public SettingsValue<int> MarkingsOnlineTimeout { get; set; } = new()
        {
            Value = 1500,
            SettingsValueType = EnSettingsValueType.Int,
            Note = $"Таймаут онлайн-проверки, мс"
        };

        [JsonProperty("markings_deny_if_72")]
        public SettingsValue<bool> MarkingsnDenyIf72 { get; set; } = new()
        {
            Value = true,
            SettingsValueType = EnSettingsValueType.Boolean,
            Note = $"Запрет продажи, если с момента последнего обновления данных прошло > 72ч"
        };

        [JsonProperty("driver_settings")]
        public SettingsValue<string> DriverSettings { get; set; } = new()
        {
            Value = string.Empty,
            SettingsValueType = EnSettingsValueType.String,
            Note = $"Строка настроек драйвера"
        };
    }
}
