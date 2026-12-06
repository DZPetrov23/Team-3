using Microsoft.AspNetCore.Mvc;
using SchoolLibrary.service;

namespace SchoolLibrary.UI.Controllers;

public abstract class AppController : Controller
{
    protected void Notify(OperationResult result)
    {
        TempData["Message"] = result.Message;
        TempData["MessageType"] = result.Success ? "success" : "error";
    }
}
