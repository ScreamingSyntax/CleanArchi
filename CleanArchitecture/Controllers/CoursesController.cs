using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CoursesController(ICourseService courseService) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Instructor},{Roles.Student}")]
    public async Task<IActionResult> GetAll()
    {
        var courses = await courseService.GetAllAsync();
        return Ok(courses);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Instructor},{Roles.Student}")]
    public async Task<IActionResult> GetById(int id)
    {
        var course = await courseService.GetByIdAsync(id);
        return Ok(course);
    }

    [HttpGet("mine")]
    [Authorize(Roles = Roles.Instructor)]
    public async Task<IActionResult> GetMine()
    {
        var courses = await courseService.GetMyCoursesAsync();
        return Ok(courses);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Instructor)]
    public async Task<IActionResult> Create(CreateCourseDto dto)
    {
        var course = await courseService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = course.CourseId }, course);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Instructor}")]
    public async Task<IActionResult> Update(int id, UpdateCourseDto dto)
    {
        var course = await courseService.UpdateAsync(id, dto);
        return Ok(course);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Instructor}")]
    public async Task<IActionResult> Delete(int id)
    {
        await courseService.DeleteAsync(id);
        return NoContent();
    }
}
