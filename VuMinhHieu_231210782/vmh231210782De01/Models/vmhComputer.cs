using System.ComponentModel.DataAnnotations;

namespace vmhMsvDe01.Models
{
    public class vmhComputer
    {
        [Key]
        public int vmhComId { get; set; }

        [Required]
        [StringLength(200)]
        public string vmhComName { get; set; } = string.Empty;

        [Required]
        [Range(1, 10000000, ErrorMessage = "Giá phải nằm trong khoảng {1} đến {2}")]
        public decimal vmhComPrice { get; set; }

        [StringLength(500)]
        public string? vmhComImage { get; set; }

        public bool vmhComStatus { get; set; } = true;
    }
}
