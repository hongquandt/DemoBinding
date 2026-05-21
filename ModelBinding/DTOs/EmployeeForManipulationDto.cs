using System.ComponentModel.DataAnnotations;

namespace ModelBinding.DTOs
{
    public abstract class EmployeeForManipulationDto
    {
        [Required(ErrorMessage = "Tên nhân viên là bắt buộc.")]
        [MaxLength(30, ErrorMessage = "Tên nhân viên tối đa 30 ký tự.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tuổi là bắt buộc.")]
        [Range(18, 65, ErrorMessage = "Tuổi phải từ 18 đến 65.")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Vị trí là bắt buộc.")]
        [MaxLength(20, ErrorMessage = "Vị trí không được vượt quá 20 ký tự.")]
        public string Position { get; set; } = string.Empty;
    }
}
