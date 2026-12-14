using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace Back_Tests.Dtos
{
    public class DescriptionDto
    {
        [JsonPropertyName("appid")]
        public int AppId { get; set; }

        [JsonPropertyName("classid")]
        public string? ClassId { get; set; }

        [JsonPropertyName("instanceid")]
        public string? InstanceId { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("market_hash_name")]
        public string? MarketHashName { get; set; }

        [JsonPropertyName("type")]
        public string? Type { get; set; }

        [JsonPropertyName("icon_url")]
        public string? IconUrl { get; set; }

        [JsonPropertyName("tradable")]
        public int Tradable { get; set; }

        [JsonPropertyName("marketable")]
        public int Marketable { get; set; }
    }
}