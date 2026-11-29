using AutoMapper;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecallWatch.Api.DTOs.Products;
using RecallWatch.Api.Models;
using RecallWatch.Api.Repositories.Products;
using RecallWatch.Api.Services.Products;

namespace RecallWatch.Api.Controllers
{
    // Handles REST API operations related to products.
    [ApiController]
    [Route("api/v1/products")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _repository;
        private readonly IMapper _mapper;
        private readonly IProductService _service;

        // Injects the required dependencies.
        public ProductsController(
            IProductRepository repository,
            IMapper mapper,
            IProductService service)
        {
            _repository = repository;
            _mapper = mapper;
            _service = service;
        }

        // ==============================================
        // 1. GET ALL PRODUCTS
        // ==============================================

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductReadDto>>>
            GetAll(int page = 1, int pageSize = 50)
        {
            // Validates pagination parameters.
            if (page < 1 || pageSize < 1 || pageSize > 100 ||
                (long)(page - 1) * pageSize > int.MaxValue)
            {
                return BadRequest(
                    "Invalid pagination parameters. " +
                    "Page size must be between 1 and 100.");
            }

            var products = await _repository
                .GetAllAsync(page, pageSize);

            // Supplies the total record count for frontend pagination.
            int totalCount = await _repository.CountAsync();

            Response.Headers["X-Total-Count"] =
                totalCount.ToString();

            var productDtos =
                _mapper.Map<IEnumerable<ProductReadDto>>(products);

            return Ok(productDtos);
        }

        // ==============================================
        // 2. GET PRODUCT BY ID
        // ==============================================

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductReadDto>>
            GetById(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound(
                    $"Product with ID {id} was not found.");
            }

            return Ok(_mapper.Map<ProductReadDto>(product));
        }

        // ==============================================
        // 3. POST - CREATE PRODUCT
        // ==============================================

        [HttpPost]
        public async Task<ActionResult<ProductReadDto>>
            Create([FromBody] ProductCreateDto productDto)
        {
            var product = _mapper.Map<Product>(productDto);

            await _repository.AddAsync(product);

            try
            {
                await _repository.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "The product could not be saved.");
            }

            var response =
                _mapper.Map<ProductReadDto>(product);

            return CreatedAtAction(
                nameof(GetById),
                new { id = product.ProductId },
                response);
        }

        // ==============================================
        // 4. PUT - REPLACE PRODUCT
        // ==============================================

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] ProductUpdateDto productDto)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound(
                    $"Product with ID {id} was not found.");
            }

            // Replaces all editable product properties.
            _mapper.Map(productDto, product);

            try
            {
                await _repository.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "The product could not be updated.");
            }

            return NoContent();
        }

        // ==============================================
        // 5. PATCH - PARTIAL PRODUCT UPDATE
        // ==============================================

        [HttpPatch("{id:int}")]
        [Consumes("application/json-patch+json")]
        public async Task<IActionResult> Patch(
            int id,
            [FromBody] JsonPatchDocument<ProductUpdateDto> patch)
        {
            if (patch == null)
            {
                return BadRequest(
                    "A JSON Patch document is required.");
            }

            var product = await _repository.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound(
                    $"Product with ID {id} was not found.");
            }

            // Converts the entity into an editable DTO.
            var productToPatch =
                _mapper.Map<ProductUpdateDto>(product);

            // Applies the requested partial changes.
            patch.ApplyTo(productToPatch, ModelState);

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            // Validates the updated DTO.
            if (!TryValidateModel(productToPatch))
            {
                return ValidationProblem(ModelState);
            }

            _mapper.Map(productToPatch, product);

            try
            {
                await _repository.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "The product could not be updated.");
            }

            return NoContent();
        }

        // ==============================================
        // 6. DELETE PRODUCT
        // ==============================================

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound(
                    $"Product with ID {id} was not found.");
            }

            // Protects products that have associated recalls.
            if (!await _service.CanDeleteProductAsync(id))
            {
                return Conflict(
                    "This product cannot be deleted because " +
                    "it has associated recalls.");
            }

            _repository.Delete(product);

            try
            {
                await _repository.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "The product could not be deleted.");
            }

            return NoContent();
        }
    }
}