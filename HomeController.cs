using Microsoft.AspNetCore.Mvc;

public class HomeController : Controller
{
    public IActionResult Index() => View();
    public IActionResult Error() => Problem("Не вдалося виконати запит. Спробуйте ще раз.");
}
