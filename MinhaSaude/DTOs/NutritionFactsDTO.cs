namespace MinhaSaude.DTOs;

public class NutritionFactsDTO
{
    public int Id { get; set; }
    public required float Calorias { get; set; }
    public float? Proteinas { get; set; } = 0;
    public float? Carboidratos { get; set; } = 0;
    public float? GordurasTotais { get; set; } = 0;
    public float? GordurasSaturadas { get; set; } = 0;
    public float? GordurasTrans { get; set; } = 0;
    public float? FibraAlimentar { get; set; } = 0;
    public float? Sodio { get; set; } = 0;
}