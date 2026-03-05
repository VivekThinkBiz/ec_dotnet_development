using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECWebApi.Controllers;

[ApiController]
public class RootController : ControllerBase
{
  [AllowAnonymous]
  [HttpGet("/")]
  public IActionResult Index()
    {
        var html = @"<!doctype html>
<html>
  <head>
    <meta charset='utf-8' />
    <title>ECWebApi</title>
  </head>
  <body>
    <h1>ECWebApi</h1>
    <p>Available endpoints:</p>
    <ul>
      <li><a href='/swagger'>Swagger UI</a></li>
      <li><a href='/api/v1/categories'>GET /api/v1/categories</a> (lightweight list)</li>
      <li><a href='/api/v1/products'>GET /api/v1/products</a> (categories with products)</li>
    </ul>
  </body>
</html>";

        return Content(html, "text/html");
    }
}
