namespace ModelBinding.DTOs
{
    public class CompanyDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string FullAddress { get; set; } = string.Empty;
    }
}
