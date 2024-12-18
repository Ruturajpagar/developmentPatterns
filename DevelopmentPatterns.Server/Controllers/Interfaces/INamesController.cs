using DevelopmentPatterns.Server.Models;
using Microsoft.AspNetCore.Mvc;

namespace DevelopmentPatterns.Server.Controllers.Interfaces
{
    public interface INamesController
    {
        Task<IActionResult> GetAllNames();
    }
}
