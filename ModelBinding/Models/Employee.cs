using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ModelBinding.Models
{
    public class Employee
    {
        [Column("EmployeeId")] 
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Tên nhân viên là bắt buộc.")]
        [MaxLength(30, ErrorMessage = "Tên nhân viên tối đa 30 ký tự.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tuổi là bắt buộc.")]
        [Range(18, 65, ErrorMessage = "Tuổi phải từ 18 đến 65.")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Vị trí là bắt buộc.")]
        [MaxLength(20)]
        public string Position { get; set; } = string.Empty;

        
        [ForeignKey(nameof(Company))]
        public Guid CompanyId { get; set; }
        public Company? Company { get; set; }
    }
}