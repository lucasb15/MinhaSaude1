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
    public List<DietDTO> Diets = new List<DietDTO>
    {
        new DietDTO { Id = 1, Name = "Weight Loss" },
    };

    public List<DietItemDTO> DietItems = new List<DietItemDTO>
    {
        new DietItemDTO
        {
            Id = 1,
            IdDiet = 1,
            IdFood = 1, // Apple
            MealTypes = new List<MealType> { MealType.Breakfast, MealType.Snack }
        },
        new DietItemDTO
        {
            Id = 2,
            IdDiet = 1,
            IdFood = 2, // Banana
            MealTypes = new List<MealType> { MealType.Breakfast, MealType.Snack }
        },
        new DietItemDTO
        {
            Id = 3,
            IdDiet = 1,
            IdFood = 3, // Carrot
            MealTypes = new List<MealType> { MealType.Lunch, MealType.Dinner }
        },
        new DietItemDTO
        {
            Id = 4,
            IdDiet = 1,
            IdRecipe = 3, // Grilled Chicken with Rice and Beans
            MealTypes = new List<MealType> { MealType.Lunch, MealType.Dinner }
        }
    };

    #region Diet
    #region Get Diet
    [HttpGet]
    public ActionResult<List<DietDTO>> GetAll()
    {
        return Ok(Diets);
    }

    [HttpGet("{id}")]
    public ActionResult<DietDTO> GetById(int id)
    {
        var diet = Diets.Find(d => d.Id == id);
        if (diet == null)
        {
            return NotFound("ID não encontrado.");
        }
        return Ok(diet);
    }
    #endregion

    #region Create Diet
    [HttpPost]
    public ActionResult<DietDTO> Create([FromBody] DietDTO newDiet)
    {
        if (newDiet == null || string.IsNullOrWhiteSpace(newDiet.Name))
        {
            return BadRequest("Dados inválidos.");
        }
        newDiet.Id = Diets.Count + 1; // Simula a geração de ID
        Diets.Add(newDiet);
        return CreatedAtAction(nameof(GetById), new { id = newDiet.Id }, newDiet);
    }
    #endregion

    #region Update Diet
    [HttpPut("{id}")]
    public ActionResult<DietDTO> Update(int id, [FromBody] DietDTO updatedDiet)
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
    #endregion

    #region DietItem
    #region Get DietItem
    [HttpGet("{idDiet}/items")]
    public ActionResult<List<DietItemDTO>> GetAllItems(int idDiet)
    {
        var items = DietItems.FindAll(di => di.IdDiet == idDiet);
        return Ok(items);
    }
    #endregion

    #region Create DietItem
    [HttpPost("{idDiet}/items")]
    public ActionResult<DietItemDTO> CreateItem(int IdDiet, [FromBody] DietItemDTO newDietItem)
    {
        var existingDietItem = DietItems.Find(di => di.IdDiet == IdDiet && di.IdFood == newDietItem.IdFood && di.IdRecipe == newDietItem.IdRecipe);
        if (newDietItem == null || (newDietItem.IdFood == null && newDietItem.IdRecipe == null) || newDietItem.MealTypes == null || newDietItem.MealTypes.Count == 0)
        {
            return BadRequest("Dados inválidos.");
        } else if (newDietItem.IdFood != null && newDietItem.IdRecipe != null)
        {
            return BadRequest("Um DietItem deve referenciar um Food ou uma Recipe, não ambos.");
        } else if(existingDietItem != null)
        {
            return Conflict("DietItem já existe.");
        }

        newDietItem.Id = DietItems.Count + 1; // Simula a geração de ID
        newDietItem.IdDiet = IdDiet;
        DietItems.Add(newDietItem);
        return CreatedAtAction(nameof(GetAllItems), new { idDiet = IdDiet }, newDietItem);
    }
    #endregion

    #region Update DietItem
    [HttpPut("{idDiet}/items/{idItem}")]
    public ActionResult<DietItemDTO> UpdateItem(int idDiet, int idItem, [FromBody] DietItemDTO updatedDietItem)
    {
        var dietItem = DietItems.Find(di => di.IdDiet == idDiet && di.Id == idItem);
        if (dietItem == null)
        {
            return NotFound("ID não encontrado.");
        }
        if (updatedDietItem == null || (updatedDietItem.IdFood == null && updatedDietItem.IdRecipe == null) || updatedDietItem.MealTypes == null || updatedDietItem.MealTypes.Count == 0)
        {
            return BadRequest("Dados inválidos.");
        }
        dietItem.IdFood = updatedDietItem.IdFood;
        dietItem.IdRecipe = updatedDietItem.IdRecipe;
        dietItem.MealTypes = updatedDietItem.MealTypes;
        return Ok(dietItem);
    }
    #endregion

    #region Delete DietItem
    [HttpDelete("{idDiet}/items/{idItem}")]
    public ActionResult DeleteItem(int idDiet, int idItem)
    {
        var dietItem = DietItems.Find(di => di.IdDiet == idDiet && di.Id == idItem);
        if (dietItem == null)
        {
            return NotFound("ID não encontrado.");
        }
        DietItems.Remove(dietItem);
        return NoContent();
    }
    #endregion
    #endregion


}

public class DietDTO
{
    public int Id { get; set; }
    public string Name { get; set; }
}

public class DietItemDTO
{
    public int Id { get; set; }
    public int IdDiet { get; set; }
    public int? IdFood { get; set; }
    public int? IdRecipe { get; set; }
    public ICollection<MealType> MealTypes { get; set; }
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