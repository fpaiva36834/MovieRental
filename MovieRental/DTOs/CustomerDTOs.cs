namespace MovieRental.DTOs
{
    /// <summary>
    /// Dados para criar um novo cliente.
    /// </summary>
    public record CustomerRequest(
        string Name,
        string? Email,
        string? Phone
    );

    /// <summary>
    /// Dados básicos de um cliente (para listagens).
    /// </summary>
    public record CustomerResponse(
        int Id,
        string Name
    );

    /// <summary>
    /// Dados completos de um cliente com os seus alugueres.
    /// </summary>
    public record CustomerDetailResponse(
        int Id,
        string Name,
        string? Email,
        string? Phone,
        IEnumerable<CustomerRentalInfo> Rentals
    );

    /// <summary>
    /// Dados de um aluguer no contexto do cliente.
    /// </summary>
    public record CustomerRentalInfo(
        int Id,
        string MovieTitle,
        int DaysRented,
        double TotalPrice
    );
}
