using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace Back_Tests.Dtos
{
    public class AssetDto
    {
        [JsonPropertyName("appid")]
        public int AppId { get; set; }

        [JsonPropertyName("contextid")]
        public string? ContextId { get; set; }

        [JsonPropertyName("assetid")]
        public string? AssetId { get; set; }

        [JsonPropertyName("classid")]
        public string? ClassId { get; set; }

        [JsonPropertyName("instanceid")]
        public string? InstanceId { get; set; }

        [JsonPropertyName("amount")]
        public string? Amount { get; set; }
    }
}