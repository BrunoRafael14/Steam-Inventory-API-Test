using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace Back_Tests.Dtos
{
    public class InventarioDto
    {
        [JsonPropertyName("assets")]
        public List<AssetDto>? Assets { get; set; }

        [JsonPropertyName("descriptions")]
        public List<DescriptionDto>? Descriptions { get; set; }

        [JsonPropertyName("total_inventory_count")]
        public int TotalInventoryCount { get; set; }

        [JsonPropertyName("success")]
        public int Success { get; set; }

        [JsonPropertyName("more_items")]
        public int? MoreItems { get; set; }

        [JsonPropertyName("last_assetid")]
        public string? LastAssetId { get; set; }
    }
}