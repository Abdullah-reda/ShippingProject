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
    public class CarriersController : ControllerBase
    {
        ICarrier _carrier;

        public CarriersController(ICarrier carrier)
        {
            _carrier = carrier;
        }

        // GET: api/<ShippingPackgingController>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<CarrierDto>>>> Get()
        {
            try
            {
                var data = await _carrier.GetAll();

                return Ok(ApiResponse<IEnumerable<CarrierDto>>.SuccessResponse(data));
            }
            catch (DataAccessException daEx)
            {
                return StatusCode(500, ApiResponse<List<CarrierDto>>.FailResponse
                    ("data access exception", new List<string>() { daEx.Message }));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<CarrierDto>>.FailResponse
                    ("general exception", new List<string>() { ex.Message }));
            }

        }

        // GET api/<packageTypeController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<CarrierDto>>> Get(Guid id)
        {
            try
            {
                var data = await _carrier.GetById(id);

                return Ok(ApiResponse<CarrierDto>.SuccessResponse(data));
            }
            catch (DataAccessException daEx)
            {
                return StatusCode(500, ApiResponse<CarrierDto>.FailResponse
                    ("data access exception", new List<string>() { daEx.Message }));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<CarrierDto>.FailResponse
                    ("general exception", new List<string>() { ex.Message }));
            }
        }
    }
}
