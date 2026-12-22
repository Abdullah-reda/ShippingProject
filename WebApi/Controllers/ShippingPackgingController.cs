using BL.Contracts;
using BL.Dtos;
using DAL.Exceptions;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShippingPackgingController : ControllerBase
    {
        IPackageType _packageType;

        public ShippingPackgingController(IPackageType packageType)
        {
            _packageType = packageType;
        }

        // GET: api/<ShippingPackgingController>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<PackageTypeDto>>>> Get()
        {
            try
            {
                var data = await _packageType.GetAll();

                return Ok(ApiResponse<IEnumerable<PackageTypeDto>>.SuccessResponse(data));
            }
            catch (DataAccessException daEx)
            {
                return StatusCode(500, ApiResponse<List<PackageTypeDto>>.FailResponse
                    ("data access exception", new List<string>() { daEx.Message }));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<PackageTypeDto>>.FailResponse
                    ("general exception", new List<string>() { ex.Message }));
            }

        }

        // GET api/<packageTypeController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<PackageTypeDto>>> Get(Guid id)
        {
            try
            {
                var data = await _packageType.GetById(id);

                return Ok(ApiResponse<PackageTypeDto>.SuccessResponse(data));
            }
            catch (DataAccessException daEx)
            {
                return StatusCode(500, ApiResponse<PackageTypeDto>.FailResponse
                    ("data access exception", new List<string>() { daEx.Message }));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<PackageTypeDto>.FailResponse
                    ("general exception", new List<string>() { ex.Message }));
            }
        }
    }
}
