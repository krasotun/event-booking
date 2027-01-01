using EventBooking.Application.Interfaces;
using EventBooking.Presentation.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace EventBooking.Presentation.Controllers;

[ApiController]
[Route("events")]
public class EventsController(IEventService eventService) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyCollection<EventResponseDto>> GetAll() =>
        eventService.GetAll().Select(EventResponseDto.From).ToArray();

    [HttpGet]
    [Route("{id:guid}")]
    public ActionResult<EventResponseDto> GetById(Guid id)
    {
        try
        {
            var foundEvent = eventService.GetById(id);

            return Ok(EventResponseDto.From(foundEvent));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpPost]
    public ActionResult<EventResponseDto> Create(EventRequestDto request)
    {
        try
        {
            var newEvent = eventService.Create(
                request.Title,
                request.Description,
                request.StartAt,
                request.EndAt
            );

            var response = EventResponseDto.From(newEvent);

            return CreatedAtAction(nameof(GetById), new { id = newEvent.Id }, response);
        }
        catch (ArgumentException exception) when (exception.ParamName == "endAt")
        {
            ModelState.AddModelError(nameof(request.EndAt), exception.Message);
            return ValidationProblem(ModelState);
        }
    }

    [HttpPut]
    [Route("{id:guid}")]
    public IActionResult Update(Guid id, EventRequestDto request)
    {
        try
        {
            eventService.Update(
                id,
                request.Title,
                request.Description,
                request.StartAt,
                request.EndAt
            );

            return Ok();
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(exception.Message);
        }
        catch (ArgumentException exception) when (exception.ParamName == "endAt")
        {
            ModelState.AddModelError(nameof(request.EndAt), exception.Message);
            return ValidationProblem(ModelState);
        }
    }

    [HttpDelete]
    [Route("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        try
        {
            eventService.Delete(id);
            return NoContent();
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }
}
