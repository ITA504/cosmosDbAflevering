using System;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace BlazorCosmosApp.Models
{
    [JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
    public class SupportMessage
    {
        [JsonProperty("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        // Partition‑key
        [Required(ErrorMessage = "Kategori er påkrævet")]
        [JsonProperty("category")]
        public string Category { get; set; } = "Netværksfest";

        [Required(ErrorMessage = "Navn er påkrævet")]
        [JsonProperty("name")]
        public string Name { get; set; }

        [EmailAddress(ErrorMessage = "Ugyldig e‑mailadresse")]
        [JsonProperty("email")]
        public string Email { get; set; } = String.Empty;

        [JsonProperty("telefon")]
        public string Phone { get; set; } = String.Empty;

        [Required(ErrorMessage = "Beskrivelse er påkrævet")]
        [JsonProperty("beskrivelse")]
        public string Description { get; set; } = String.Empty;
        
        [JsonProperty("dato")]
        public DateTime Date { get; set; } = DateTime.UtcNow;
    }
}