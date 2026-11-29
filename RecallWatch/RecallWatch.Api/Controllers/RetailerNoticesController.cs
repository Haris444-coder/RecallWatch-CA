using AutoMapper;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecallWatch.Api.DTOs.RetailerNotices;
using RecallWatch.Api.Models;
using RecallWatch.Api.Repositories.RetailerNotices;
using RecallWatch.Api.Services.RetailerNotices;

namespace RecallWatch.Api.Controllers
{
    // Handles REST API operations for retailer notices.
    [ApiController]
    [Route("api/v1/retailernotices")]
    public class RetailerNoticesController : ControllerBase
    {
        private readonly IRetailerNoticeRepository _repository;
        private readonly IMapper _mapper;
        private readonly IRetailerNoticeService _service;

        public RetailerNoticesController(
            IRetailerNoticeRepository repository,
            IMapper mapper,
            IRetailerNoticeService service)
        {
            _repository = repository;
            _mapper = mapper;
            _service = service;
        }

        // ==============================================
        // 1. GET ALL RETAILER NOTICES
        // ==============================================

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RetailerNoticeReadDto>>>
            GetAll(int page = 1, int pageSize = 50)
        {
            if (page < 1 || pageSize < 1 || pageSize > 100 ||
                (long)(page - 1) * pageSize > int.MaxValue)
            {
                return BadRequest(
                    "Invalid pagination parameters. " +
                    "Page size must be between 1 and 100.");
            }

            var notices = await _repository
                .GetAllAsync(page, pageSize);

            // Supplies the total count for frontend pagination.
            int totalCount = await _repository.CountAsync();

            Response.Headers["X-Total-Count"] =
                totalCount.ToString();

            return Ok(
                _mapper.Map<IEnumerable<RetailerNoticeReadDto>>(
                    notices));
        }

        // ==============================================
        // 2. GET RETAILER NOTICE BY ID
        // ==============================================

        [HttpGet("{id:int}")]
        public async Task<ActionResult<RetailerNoticeReadDto>>
            GetById(int id)
        {
            var notice = await _repository.GetByIdAsync(id);

            if (notice == null)
            {
                return NotFound(
                    $"Retailer notice with ID {id} was not found.");
            }

            return Ok(
                _mapper.Map<RetailerNoticeReadDto>(notice));
        }

        // ==============================================
        // 3. POST - CREATE RETAILER NOTICE
        // ==============================================

        [HttpPost]
        public async Task<ActionResult<RetailerNoticeReadDto>>
            Create([FromBody] RetailerNoticeCreateDto noticeDto)
        {
            // Validates the recall foreign key.
            if (!await _service.IsValidRecallAsync(
                noticeDto.RecallId))
            {
                return BadRequest(
                    "The specified recall does not exist.");
            }

            if (!_service.IsValidStatus(noticeDto.Status))
            {
                return BadRequest("Invalid retailer notice status.");
            }

            // All new notices must begin at Received.
            if (!_service.CanCreateWithStatus(noticeDto.Status))
            {
                return Conflict(
                    "New retailer notices must start with " +
                    "the Received status.");
            }

            var notice =
                _mapper.Map<RetailerNotice>(noticeDto);

            // The API controls the timestamp.
            notice.UpdatedAt = DateTime.UtcNow;

            await _repository.AddAsync(notice);

            try
            {
                await _repository.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "The retailer notice could not be saved.");
            }

            var response =
                _mapper.Map<RetailerNoticeReadDto>(notice);

            return CreatedAtAction(
                nameof(GetById),
                new { id = notice.NoticeId },
                response);
        }

        // ==============================================
        // 4. PUT - REPLACE RETAILER NOTICE
        // ==============================================

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] RetailerNoticeUpdateDto noticeDto)
        {
            var notice = await _repository.GetByIdAsync(id);

            if (notice == null)
            {
                return NotFound(
                    $"Retailer notice with ID {id} was not found.");
            }

            if (!await _service.IsValidRecallAsync(
                noticeDto.RecallId))
            {
                return BadRequest(
                    "The specified recall does not exist.");
            }

            if (!_service.IsValidStatus(noticeDto.Status))
            {
                return BadRequest("Invalid retailer notice status.");
            }

            // Prevents invalid status transitions.
            if (!_service.CanTransition(
                notice.Status, noticeDto.Status))
            {
                return Conflict(
                    $"Cannot change status from '{notice.Status}' " +
                    $"to '{noticeDto.Status}'.");
            }

            _mapper.Map(noticeDto, notice);

            notice.UpdatedAt = DateTime.UtcNow;

            try
            {
                await _repository.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "The retailer notice could not be updated.");
            }

            return NoContent();
        }

        // ==============================================
        // 5. PATCH - PARTIAL UPDATE
        // ==============================================

        [HttpPatch("{id:int}")]
        [Consumes("application/json-patch+json")]
        public async Task<IActionResult> Patch(
            int id,
            [FromBody]
            JsonPatchDocument<RetailerNoticeUpdateDto> patch)
        {
            if (patch == null)
            {
                return BadRequest(
                    "A JSON Patch document is required.");
            }

            var notice = await _repository.GetByIdAsync(id);

            if (notice == null)
            {
                return NotFound(
                    $"Retailer notice with ID {id} was not found.");
            }

            var noticeToPatch =
                _mapper.Map<RetailerNoticeUpdateDto>(notice);

            patch.ApplyTo(noticeToPatch, ModelState);

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            if (!TryValidateModel(noticeToPatch))
            {
                return ValidationProblem(ModelState);
            }

            if (!await _service.IsValidRecallAsync(
                noticeToPatch.RecallId))
            {
                return BadRequest(
                    "The specified recall does not exist.");
            }

            if (!_service.IsValidStatus(noticeToPatch.Status))
            {
                return BadRequest("Invalid retailer notice status.");
            }

            // Enforces the workflow for partial updates.
            if (!_service.CanTransition(
                notice.Status, noticeToPatch.Status))
            {
                return Conflict(
                    $"Cannot change status from '{notice.Status}' " +
                    $"to '{noticeToPatch.Status}'.");
            }

            _mapper.Map(noticeToPatch, notice);

            notice.UpdatedAt = DateTime.UtcNow;

            try
            {
                await _repository.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "The retailer notice could not be updated.");
            }

            return NoContent();
        }

        // ==============================================
        // 6. DELETE RETAILER NOTICE
        // ==============================================

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var notice = await _repository.GetByIdAsync(id);

            if (notice == null)
            {
                return NotFound(
                    $"Retailer notice with ID {id} was not found.");
            }

            _repository.Delete(notice);

            try
            {
                await _repository.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "The retailer notice could not be deleted.");
            }

            return NoContent();
        }
    }
}