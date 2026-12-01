using Aufgabe3_RestfulApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Aufgabe4_RestfulApi.Controllers;


// Todo: Only for demonstration, should be replaced with actual controller!
[Route("api/[controller]")]
[ApiController]
public class DemosController(IDemoService service) : ControllerBase {
    [HttpGet]
    public ActionResult<List<string>> GetAllValues()
    {
        return Ok(service.GetAll());
    }
}

