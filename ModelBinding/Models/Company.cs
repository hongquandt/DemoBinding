using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ModelBinding.Models
{
    public class Company
    {
        [Column("CompanyId")] 
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Tên công ty là bắt buộc.")]
        [MaxLength(60, ErrorMessage = "Tên công ty không được vượt quá 60 ký tự.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Địa chỉ là bắt buộc.")]
        [MaxLength(60, ErrorMessage = "Địa chỉ không được vượt quá 60 ký tự.")] 
        public string Address { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public ICollection<Employee>? Employees { get; set; }
    }
}