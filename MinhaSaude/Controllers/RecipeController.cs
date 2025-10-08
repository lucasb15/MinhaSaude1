using Microsoft.AspNetCore.Mvc;
using MinhaSaude.DTOs;
using System.Diagnostics.CodeAnalysis;

namespace MinhaSaude.Controllers;

[ApiController] // Indica que esta classe é um controlador de API
[Route("api/V1/[controller]")] // Define a rota base do controlador
[Produces("application/json")] // Define que o controlador produz respostas em JSON
[ExcludeFromCodeCoverage] // Exclui a classe da cobertura de código
[ApiExplorerSettings(GroupName = "V1")] // Define o grupo de versão da API
public class RecipeController : ControllerBase
{/*
    public List<RecipeDTO> Recipes = new List<RecipeDTO>
    {
        new RecipeDTO
        {
            Id = 1,
            Name = "Fruit Salad",
            Ingredients = new List<IngredientDTO>
            {
                new IngredientDTO { IdFood = 1, IdRecipe = 1 }, // Apple
                new IngredientDTO { IdFood = 2, IdRecipe = 1 }  // Banana
            }
        },
        new RecipeDTO
        {
            Id = 2,
            Name = "Carrot Soup",
            Ingredients = new List<IngredientDTO>
            {
                new IngredientDTO { IdFood = 3, IdRecipe = 2 } // Carrot
            }
        },
        new RecipeDTO
        {
            Id = 3,
            Name = "Grilled Chicken with Rice and Beans",
            Ingredients = new List<IngredientDTO>
            {
                new IngredientDTO { IdFood = 4, IdRecipe = 3 }, // Arroz Cozido
                new IngredientDTO { IdFood = 5, IdRecipe = 3 }, // Feijão Preto Cozido
                new IngredientDTO { IdFood = 6, IdRecipe = 3 }  // Peito de Frango Grelhado
            }
        }
    };

    #region Get Recipes
    [HttpGet("recipes")]
    public ActionResult<List<RecipeDTO>> GetAll()
    {
        return Ok(Recipes);
    }

    [HttpGet("recipes/{id}")]
    public ActionResult<RecipeDTO> GetById(int id)
    {
        var recipe = Recipes.Find(r => r.Id == id);
        if (recipe == null)
        {
            return NotFound("ID não encontrado.");
        }
        return Ok(recipe);
    }
    #endregion

    #region Create Recipe
    [HttpPost("recipes")]
    public ActionResult<RecipeDTO> Create([FromBody] RecipeDTO newRecipe)
    {
        if (newRecipe == null || string.IsNullOrWhiteSpace(newRecipe.Name))
        {
            return BadRequest("Nome da receita é obrigatório.");
        }
        else if (Recipes.Find(r => r.Name == newRecipe.Name) != null)
        {
            return Conflict("Receita já existe.");
        }
        newRecipe.Id = Recipes.Count + 1; // Simula a geração de um novo ID
        Recipes.Add(newRecipe);
        return CreatedAtAction(nameof(GetById), new { id = newRecipe.Id }, newRecipe);
    }
    #endregion

    #region Update Recipe
    [HttpPut("recipes/{id}")]
    public ActionResult<RecipeDTO> Update(int id, [FromBody] RecipeDTO updatedRecipe)
    {
        var existingRecipe = Recipes.Find(r => r.Id == id);
        if (existingRecipe == null)
        {
            return NotFound("ID não encontrado.");
        }
        if (updatedRecipe == null || string.IsNullOrWhiteSpace(updatedRecipe.Name))
        {
            return BadRequest("Nome da receita é obrigatório.");
        }
        existingRecipe.Name = updatedRecipe.Name;
        existingRecipe.Ingredients = updatedRecipe.Ingredients;
        return Ok(existingRecipe);
    }
    #endregion

    #region Delete Recipe
    [HttpDelete("recipes/{id}")]
    public ActionResult Delete(int id)
    {
        var recipe = Recipes.Find(r => r.Id == id);
        if (recipe == null)
        {
            return NotFound("ID não encontrado.");
        }
        Recipes.Remove(recipe);
        return NoContent();
    }
    #endregion*/
}

public class RecipeDTO
{
    public int Id { get; set; }
    public string Name { get; set; }
    public ICollection<IngredientDTO> Ingredients { get; set; }
}

public class IngredientDTO
{
    public int IdFood { get; set; }
    public int IdRecipe { get; set; }
}

// Ainda não implementado no controller
public class NutritionFactsRecipes : NutritionFactsDTO
{
    public int IdRecipe { get; set; }
}