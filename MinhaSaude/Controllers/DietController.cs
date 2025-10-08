using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace MinhaSaude.Controllers;

[ApiController] // Indica que esta classe é um controlador de API
[Route("api/V1/[controller]")] // Define a rota base do controlador
[Produces("application/json")] // Define que o controlador produz respostas em JSON
[ExcludeFromCodeCoverage] // Exclui a classe da cobertura de código
[ApiExplorerSettings(GroupName = "V1")] // Define o grupo de versão da API
public class DietController : ControllerBase
{
    public List<DietCreateDTO> Diets = new List<DietCreateDTO>
    {
        new DietCreateDTO {
            Id = 1,
            Name = "Weight Loss",
            Status = DietStatus.Active,
            DataCriacao = DateTime.Now.AddDays(-10),
            DataInicio = DateTime.Now.AddDays(-7),
            DataFim = DateTime.Now.AddDays(23),
            Items = new List<DietItemDTO>
            {
                new DietItemDTO { Id = 1, IdDiet = 1, IdFood = 1, MealTypes = new List<MealType> { MealType.Breakfast } }, // Apple
                new DietItemDTO { Id = 2, IdDiet = 1, IdFood = 2, MealTypes = new List<MealType> { MealType.MorningSnack } }, // Banana
                new DietItemDTO { Id = 3, IdDiet = 1, IdRecipe = 3, MealTypes = new List<MealType> { MealType.Lunch } }  // Grilled Chicken with Rice and Beans
            }
        }
    };

    #region Diet
    //#region Get Diet
    //[HttpGet]
    ///*public ActionResult<List<DietReturnDTO>> GetAll()
    //{
    //    return Ok(Diets);
    //}
    //*/
    //[HttpGet("{id}")]
    //public ActionResult<DietReturnDTO> GetById(int id)
    //{
    //    var diet = Diets.Find(d => d.Id == id);
    //    var returnDiet = new DietReturnDTO
    //    {
    //        Id = diet.Id,
    //        Status = diet.Status
    //    };
    //    if (diet == null)
    //    {
    //        return NotFound("ID não encontrado.");
    //    }
    //    return Ok(returnDiet);
    //}
    //#endregion

    #region Create Diet

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult Create([FromBody] DietCreateDTO newDiet)
    {
        if (newDiet == null || string.IsNullOrWhiteSpace(newDiet.Name))
        {
            return BadRequest("Dados inválidos.");
        }
        newDiet.Id = Diets.Count + 1; // Simula a geração de ID
        Diets.Add(newDiet);
        return Ok();
    }
    #endregion
    /*
    #region Update Diet
    [HttpPut("{id}")]
    public ActionResult Update(int id, [FromBody] DietCreateDTO updatedDiet)
    {
        var diet = Diets.Find(d => d.Id == id);
        if (diet == null)
        {
            return NotFound("ID não encontrado.");
        }
        if (updatedDiet == null || string.IsNullOrWhiteSpace(updatedDiet.Name))
        {
            return BadRequest("Dados inválidos.");
        }
        diet.Name = updatedDiet.Name;
        return Ok(diet);
    }
    #endregion
    
    #region Delete Diet
    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        var diet = Diets.Find(d => d.Id == id);
        if (diet == null)
        {
            return NotFound("ID não encontrado.");
        }
        Diets.Remove(diet);
        return NoContent();
    }
    #endregion
    */
    #endregion
    

}

public class DietCreateDTO
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DietStatus Status { get; set; }
    public DateTime DataCriacao { get; set; }
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public List<DietItemDTO> Items { get; set; }
}

public class DietReturnDTO
{
    public int Id { get; set; }
    public DietStatus Status { get; set; }
    //public List<DietItemDTO> Items { get; set; }
}

public class DietItemDTO
{
    public int Id { get; set; }
    public int IdDiet { get; set; }
    public int? IdFood { get; set; }
    public int? IdRecipe { get; set; }
    public ICollection<MealType> MealTypes { get; set; }
}

public enum DietStatus
{
    Inactive,   // Inativa
    Active,     // Ativa
    Completed,  // Concluída
    Cancelled   // Cancelada
}

public enum MealType
{
    Breakfast,         // Café da Manhã
    MorningSnack,      // Lanche da Manhã
    Lunch,             // Almoço
    AfternoonSnack,    // Lanche da Tarde
    Dinner,            // Jantar
    Snack,             // Lanche (geral)
    Supper             // Ceia
}