namespace ModelBinding.Contracts
{
    public interface IRepositoryManager
    {
        ICompanyRepository Company { get; }
        // Sau này sẽ có thêm IEmployeeRepository Employee { get; }

        IEmployeeRepository Employee { get; }
        void Save();
    }
}
