using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EnrollmentsController(IEnrollmentService enrollmentService) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> GetAll()
    {
        var enrollments = await enrollmentService.GetAllAsync();
        return Ok(enrollments);
    }

    [HttpGet("mine")]
    [Authorize(Roles = Roles.Student)]
    public async Task<IActionResult> GetMine()
    {
        var enrollments = await enrollmentService.GetMyEnrollmentsAsync();
        return Ok(enrollments);
    }

    [HttpGet("course/{courseId}")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Instructor}")]
    public async Task<IActionResult> GetByCourse(int courseId)
    {
        var enrollments = await enrollmentService.GetByCourseIdAsync(courseId);
        return Ok(enrollments);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Student)]
    public async Task<IActionResult> Enroll(CreateEnrollmentDto dto)
    {
        var enrollment = await enrollmentService.EnrollAsync(dto);
        return Created(string.Empty, enrollment);
    }

    [HttpPut("{courseId}/status")]
    [Authorize(Roles = Roles.Student)]
    public async Task<IActionResult> UpdateStatus(int courseId, UpdateEnrollmentStatusDto dto)
    {
        var enrollment = await enrollmentService.UpdateStatusAsync(courseId, dto);
        return Ok(enrollment);
    }

    [HttpDelete("{courseId}")]
    [Authorize(Roles = Roles.Student)]
    public async Task<IActionResult> Unenroll(int courseId)
    {
        await enrollmentService.UnenrollAsync(courseId);
        return NoContent();
    }
}
