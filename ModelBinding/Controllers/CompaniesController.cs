using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ModelBinding.Contracts;
using ModelBinding.DTOs;
using ModelBinding.Models;

namespace ModelBinding.Controllers
{
    [Route("api/companies")]
    [ApiController] // Tự động bắt lỗi Validation (trả về 400 Bad Request)
    public class CompaniesController : ControllerBase
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<CompaniesController> _logger;

        // Tiêm phụ thuộc (Dependency Injection) các service vào Controller
        public CompaniesController(IRepositoryManager repository, IMapper mapper, ILogger<CompaniesController> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }

        // Lấy danh sách toàn bộ công ty
        [HttpGet]
        public IActionResult GetCompanies()
        {
            // Lấy từ DB (trackChanges: false để tăng tốc độ truy vấn đọc)
            var companies = _repository.Company.GetAllCompanies(trackChanges: false);

            // Map sang DTO để giấu cấu trúc DB
            var companiesDto = _mapper.Map<IEnumerable<CompanyDto>>(companies);

            return Ok(companiesDto); // HTTP 200
        }

        // Lấy thông tin 1 công ty theo ID
        [HttpGet("{id}", Name = "CompanyById")]
        public IActionResult GetCompany(Guid id)
        {
            var company = _repository.Company.GetCompany(id, trackChanges: false);
            if (company == null)
            {
                _logger.LogInformation($"Company with id: {id} doesn't exist in the database.");
                return NotFound(); // HTTP 404
            }

            var companyDto = _mapper.Map<CompanyDto>(company);
            return Ok(companyDto);
        }

        // Tạo mới công ty
        [HttpPost]
        public IActionResult CreateCompany([FromBody] CompanyForCreationDto company)
        {
            if (company == null)
            {
                _logger.LogError("CompanyForCreationDto object sent from client is null.");
                return BadRequest("CompanyForCreationDto object is null");
            }

            // Đoạn này trong API thực tế có thể bắt Validation thủ công để trả về 422
            if (!ModelState.IsValid)
            {
                _logger.LogError("Invalid model state for the CompanyForCreationDto object");
                return UnprocessableEntity(ModelState); // HTTP 422
            }

            // Map từ DTO -> Entity để lưu xuống DB
            var companyEntity = _mapper.Map<Company>(company);

            _repository.Company.CreateCompany(companyEntity);
            _repository.Save(); // Lưu vào SQL Server

            // Trả về DTO của công ty vừa tạo
            var companyToReturn = _mapper.Map<CompanyDto>(companyEntity);

            // Gọi lại Route "CompanyById" để sinh ra đường dẫn URL trỏ tới công ty vừa tạo
            return CreatedAtRoute("CompanyById", new { id = companyToReturn.Id }, companyToReturn); // HTTP 201
        }

        // Xóa công ty
        [HttpDelete("{id}")]
        public IActionResult DeleteCompany(Guid id)
        {
            var company = _repository.Company.GetCompany(id, trackChanges: false);
            if (company == null)
            {
                _logger.LogInformation($"Company with id: {id} doesn't exist in the database.");
                return NotFound();
            }

            _repository.Company.DeleteCompany(company);
            _repository.Save();

            return NoContent(); // HTTP 204
        }

        // Cập nhật công ty
        [HttpPut("{id}")]
        public IActionResult UpdateCompany(Guid id, [FromBody] CompanyForUpdateDto company)
        {
            if (company == null)
            {
                _logger.LogError("CompanyForUpdateDto object sent from client is null.");
                return BadRequest("CompanyForUpdateDto object is null");
            }

            if (!ModelState.IsValid)
            {
                _logger.LogError("Invalid model state for the CompanyForUpdateDto object");
                return UnprocessableEntity(ModelState);
            }

            // Cập nhật thì trackChanges phải bằng true để EF Core theo dõi sự thay đổi
            var companyEntity = _repository.Company.GetCompany(id, trackChanges: true);
            if (companyEntity == null)
            {
                _logger.LogInformation($"Company with id: {id} doesn't exist in the database.");
                return NotFound();
            }

            // AutoMapper sẽ tự chép đè dữ liệu từ DTO lên Entity đang được theo dõi
            _mapper.Map(company, companyEntity);

            // Chỉ cần gọi Save(), EF Core tự sinh câu lệnh UPDATE
            _repository.Save();

            return NoContent(); // HTTP 204
        }
    }
}
