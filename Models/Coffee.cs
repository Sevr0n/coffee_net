using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using System.Diagnostics.CodeAnalysis;

namespace coffee_net.Models
{
    [RequiresUnreferencedCode("1")]
    [JsonSerializable(typeof(Coffee))]
    [Table("coffee_type", Schema = "coffee")]
    public class Coffee
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("name")]
        public string Name { get; set; }
    }
}
