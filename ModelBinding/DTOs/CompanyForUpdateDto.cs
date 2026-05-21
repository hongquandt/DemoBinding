namespace ModelBinding.DTOs
{
    public class CompanyForUpdateDto : CompanyForManipulationDto
    {
      
        public IEnumerable<EmployeeForCreationDto>? Employees { get; set; }
    }
}
