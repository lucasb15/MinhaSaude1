using Microsoft.AspNetCore.Mvc;
using MinhaSaude.DTOs;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using static MinhaSaude.Controllers.RecipeController;

namespace MinhaSaude.Controllers;

[ApiController] // Indica que esta classe é um controlador de API
[Route("api/V1/[controller]")] // Define a rota base do controlador
[Produces("application/json")] // Define que o controlador produz respostas em JSON
[ExcludeFromCodeCoverage] // Exclui a classe da cobertura de código
[ApiExplorerSettings(GroupName = "V1")] // Define o grupo de versão da API
public class FoodController : ControllerBase // Corrigido: Removido parênteses extras na declaração da classe
{/*
    // public static readonly ILogger _ilogger = Log.Logger.ForContext<FoodController>();
    // Logger (comentado para evitar erros como o Serilog não está configurado)

    public static List<FoodDTO> Foods = new List<FoodDTO>
    {
        new FoodDTO { Id = 1, Name = "Apple" },
        new FoodDTO { Id = 2, Name = "Banana" },
        new FoodDTO { Id = 3, Name = "Carrot" },
        new FoodDTO { Id = 4, Name = "Arroz Cozido" },
        new FoodDTO { Id = 5, Name = "Feijão Preto Cozido" },
        new FoodDTO { Id = 6, Name = "Peito de Frango Grelhado" }
    };

    #region Get Foods
    [HttpGet] // Define uma rota para o método HTTP GET
    public ActionResult<List<FoodDTO>> GetAll()
    {
        return Ok(Foods);
    }

    [HttpGet("{id}")] // Define uma rota para o método HTTP GET com parâmetro
    public ActionResult<FoodDTO> GetById(int id)
    {
        var food = Foods.Find(f => f.Id == id);
        if (food == null)
        {
            return NotFound("ID não encontrado."); // Retorna 404 se o alimento não for encontrado
        }
        return Ok(food);
    }
    #endregion

    #region Create Food
    [HttpPost] // Define a rota para o método HTTP POST
    public ActionResult<FoodDTO> Create([FromBody] FoodDTO newFood)
    {
        if (newFood == null || string.IsNullOrWhiteSpace(newFood.Name))
        {
            return BadRequest("Nome do alimento é obrigatório."); // Retorna 400 se o nome do alimento for inválido
        } else if (Foods.Find(Foods => Foods.Name == newFood.Name) != null)
        {
            return Conflict("Alimento já existe."); // Retorna 409 se o alimento já existir
        }
        newFood.Id = Foods.Count + 1; // Simula a geração de um novo ID
        Foods.Add(newFood);
        return CreatedAtAction(nameof(GetById), new { id = newFood.Id }, newFood); // Retorna 201 com o novo alimento criado
    }
    #endregion

    #region Update Food
    [HttpPut("{id}")] // Define a rota para o método HTTP PUT com parâmetro
    public ActionResult<FoodDTO> Update(int id, [FromBody] FoodDTO updateFood)
    {
        var food = Foods.Find(f => f.Id == id);
        if (food == null)
        {
            return NotFound("ID não encontrado."); // Retorna 404 se o alimento não for encontrado
        }

        if (updateFood == null || string.IsNullOrWhiteSpace(updateFood.Name))
        {
            return BadRequest("Nome do alimento é obrigatório."); // Retorna 400 se o nome do alimento for inválido
        }
        food.Name = updateFood.Name;
        return Ok(food); // Retorna 200 com o alimento atualizado
    }
    #endregion

    #region Delete Food
    [HttpDelete("{id}")] // Define a rota para o método HTTP DELETE com parâmetro
    public ActionResult Delete(int id)
    {
        var food = Foods.Find(f => f.Id == id);
        if (food == null)
        {
            return NotFound("ID não encontrado."); // Retorna 404 se o alimento não for encontrado
        }
        Foods.Remove(food);
        return NoContent(); // Retorna 204 indicando que a operação foi bem-sucedida, mas não há conteúdo para retornar
    }
    #endregion*/
}

// DTO (Data Transfer Object) para representar os dados de alimentos
public class FoodDTO
{
    public int Id { get; set; }
    public string Name { get; set; }
    public ICollection<RecipeDTO> Recipes { get; set; }
}

// Ainda não implementado no controlador, mas a estrutura está aqui para futuras funcionalidades
/// <summary>
/// Represents the nutritional facts associated with a specific food item.
/// </summary>
/// <remarks>This class extends <see cref="NutritionFactsDTO"/> to include additional information specific to a
/// food item, such as its unique identifier.</remarks>
public class NutritionFactsFoods : NutritionFactsDTO
{
    public int IdFood { get; set; }
}