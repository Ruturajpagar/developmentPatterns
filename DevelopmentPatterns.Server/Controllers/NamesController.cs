using DevelopmentPatterns.Server.Models;
using Microsoft.AspNetCore.Mvc;
using DevelopmentPatterns.Server.UnitOfWork;
using DevelopmentPatterns.Server.UnitOfWork.Interface;
using DevelopmentPatterns.Server.DTOs;

namespace DevelopmentPatterns.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class NamesController : ControllerBase
    {
        public readonly IUnitOfWork _unitOfWork;

        public NamesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet (Name = "GetNamesList")]
        public async Task<IActionResult> GetAllNames()
        {
            var names = await _unitOfWork.NamesRepository.GetNamesList();

            IEnumerable<NameDto> nameDtos = names.Select(name => new NameDto
            {
                Id = name.Id,
                Username = name.Username
            });

            return Ok(nameDtos);
        }

        [HttpPost (Name = "AddName")]
        public async Task<IActionResult> AddName([FromBody] string userName)
        {
            var name = new Name { Username = userName };

            await _unitOfWork.NamesRepository.AddName (name);
            var changedRows = await _unitOfWork.Save();

            return Ok(changedRows > 0);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var name = await _unitOfWork.NamesRepository.GetNameById (id);

            _unitOfWork.NamesRepository.DeleteName(name);

            var changedRows = await _unitOfWork.Save();

            return Ok(changedRows > 0);
        }
    }
}
