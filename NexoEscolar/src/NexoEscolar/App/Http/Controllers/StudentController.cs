using Microsoft.AspNetCore.Mvc;

namespace NexoEscolar.App.Http.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class StudentController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        return null!;
    }
}
