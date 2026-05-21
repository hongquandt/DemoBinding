using System.ComponentModel.DataAnnotations;

namespace ModelBinding.DTOs
{
    public abstract class CompanyForManipulationDto
    {
        [Required(ErrorMessage = "Tên công ty là bắt buộc.")]
        [MaxLength(60, ErrorMessage = "Tên công ty không được vượt quá 60 ký tự.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Địa chỉ là bắt buộc.")]
        [MaxLength(60, ErrorMessage = "Địa chỉ không được vượt quá 60 ký tự.")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Quốc gia là bắt buộc.")]
        [MaxLength(50, ErrorMessage = "Quốc gia không được vượt quá 50 ký tự.")]
        public string Country { get; set; } = string.Empty;
    }
}
