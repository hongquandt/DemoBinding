namespace ModelBinding.DTOs
{
    public class CompanyForCreationDto : CompanyForManipulationDto
    {
       
        public IEnumerable<EmployeeForCreationDto>? Employees { get; set; }
    }
}
