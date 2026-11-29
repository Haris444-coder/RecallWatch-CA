using AutoMapper;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecallWatch.Api.DTOs.Recalls;
using RecallWatch.Api.Models;
using RecallWatch.Api.Repositories.Recalls;
using RecallWatch.Api.Services.Recalls;

namespace RecallWatch.Api.Controllers
{
    // Handles all REST API operations related to recalls.
    [ApiController]
    [Route("api/v1/recalls")]
    public class RecallsController : ControllerBase
    {
        private readonly IRecallRepository _repository;
        private readonly IMapper _mapper;
        private readonly IRecallService _service;

        // Injects the repository, AutoMapper and business-rule service.
        public RecallsController(
            IRecallRepository repository,
            IMapper mapper,
            IRecallService service)
        {
            _repository = repository;
            _mapper = mapper;
            _service = service;
        }

        // ==================================================
        // 1. GET ALL RECALLS
        // GET: /api/v1/recalls
        // ==================================================

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RecallReadDto>>>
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

            // Retrieves recall entities from the repository.
            var recalls = await _repository
                .GetAllAsync(page, pageSize);

            // Converts entities into response DTOs.
            var recallDtos =
                _mapper.Map<IEnumerable<RecallReadDto>>(recalls);

            var total = await _service.GetCountAsync();
            Response.Headers.Append("X-Total-Count", total.ToString());

            return Ok(recallDtos);
        }

        // ==================================================
        // 2. GET RECALL BY ID
        // GET: /api/v1/recalls/1
        // ==================================================

        [HttpGet("{id:int}")]
        public async Task<ActionResult<RecallReadDto>>
            GetById(int id)
        {
            var recall = await _repository.GetByIdAsync(id);

            // Returns 404 when the recall does not exist.
            if (recall == null)
            {
                return NotFound(
                    $"Recall with ID {id} was not found.");
            }

            return Ok(_mapper.Map<RecallReadDto>(recall));
        }

        // ==================================================
        // 3. CREATE A RECALL
        // POST: /api/v1/recalls
        // ==================================================

        [HttpPost]
        public async Task<ActionResult<RecallReadDto>>
            Create([FromBody] RecallCreateDto recallDto)
        {
            // Ensures the related product exists.
            if (!await _service.IsValidProductAsync(
                recallDto.ProductId))
            {
                return BadRequest(
                    "The specified product does not exist.");
            }

            // Converts the incoming DTO into a database entity.
            var recall = _mapper.Map<Recall>(recallDto);

            await _repository.AddAsync(recall);

            try
            {
                await _repository.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "The recall could not be saved.");
            }

            // Retrieves the new recall with its product details.
            var createdRecall = await _repository
                .GetByIdAsync(recall.RecallId);

            var response = _mapper.Map<RecallReadDto>(
                createdRecall ?? recall);

            // Returns HTTP 201 and the location of the new recall.
            return CreatedAtAction(
                nameof(GetById),
                new { id = recall.RecallId },
                response);
        }

        // ==================================================
        // 4. REPLACE AN EXISTING RECALL
        // PUT: /api/v1/recalls/1
        // ==================================================

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] RecallUpdateDto recallDto)
        {
            var recall = await _repository.GetByIdAsync(id);

            if (recall == null)
            {
                return NotFound(
                    $"Recall with ID {id} was not found.");
            }

            // Validates the product foreign key.
            if (!await _service.IsValidProductAsync(
                recallDto.ProductId))
            {
                return BadRequest(
                    "The specified product does not exist.");
            }

            // Replaces the editable properties of the recall.
            _mapper.Map(recallDto, recall);

            try
            {
                await _repository.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "The recall could not be updated.");
            }

            // Returns HTTP 204 after a successful update.
            return NoContent();
        }

        // ==================================================
        // 5. PARTIALLY UPDATE A RECALL
        // PATCH: /api/v1/recalls/1
        // ==================================================

        [HttpPatch("{id:int}")]
        [Consumes("application/json-patch+json")]
        public async Task<IActionResult> Patch(
            int id,
            [FromBody] JsonPatchDocument<RecallUpdateDto> patch)
        {
            if (patch == null)
            {
                return BadRequest(
                    "A JSON Patch document is required.");
            }

            var recall = await _repository.GetByIdAsync(id);

            if (recall == null)
            {
                return NotFound(
                    $"Recall with ID {id} was not found.");
            }

            // Converts the existing entity into an editable DTO.
            var recallToPatch =
                _mapper.Map<RecallUpdateDto>(recall);

            // Applies only the requested property changes.
            patch.ApplyTo(recallToPatch, ModelState);

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            // Validates the DTO after applying the patch.
            if (!TryValidateModel(recallToPatch))
            {
                return ValidationProblem(ModelState);
            }

            // Ensures the updated product ID is valid.
            if (!await _service.IsValidProductAsync(
                recallToPatch.ProductId))
            {
                return BadRequest(
                    "The specified product does not exist.");
            }

            // Maps the validated changes back to the entity.
            _mapper.Map(recallToPatch, recall);

            try
            {
                await _repository.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "The recall could not be updated.");
            }

            return NoContent();
        }

        // ==================================================
        // 6. DELETE A RECALL
        // DELETE: /api/v1/recalls/1
        // ==================================================

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var recall = await _repository.GetByIdAsync(id);

            if (recall == null)
            {
                return NotFound(
                    $"Recall with ID {id} was not found.");
            }

            // Protects existing retailer compliance records.
            if (!await _service.CanDeleteRecallAsync(id))
            {
                return Conflict(
                    "This recall cannot be deleted because " +
                    "it has associated retailer notices.");
            }

            _repository.Delete(recall);

            try
            {
                await _repository.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "The recall could not be deleted.");
            }

            return NoContent();
        }
    }
}