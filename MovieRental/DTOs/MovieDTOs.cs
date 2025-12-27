namespace MovieRental.DTOs
{
    /// <summary>
    /// Dados para criar um novo filme.
    /// </summary>
    public record MovieRequest(
        string Title,
        double PricePerDay
    );

    /// <summary>
    /// Dados de um filme.
    /// </summary>
    public record MovieResponse(
        int Id,
        string Title,
        double PricePerDay
    );
}
