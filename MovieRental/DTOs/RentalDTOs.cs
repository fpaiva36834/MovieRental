namespace MovieRental.DTOs
{
    /// <summary>
    /// Dados para criar um novo aluguer.
    /// </summary>
    public record RentalRequest(
        int MovieId,
        int CustomerId,
        int DaysRented,
        string PaymentMethod
    );

    /// <summary>
    /// Dados de um aluguer (sem informação sensível do cliente).
    /// </summary>
    public record RentalResponse(
        int Id,
        int DaysRented,
        string PaymentMethod,
        double TotalPrice,
        RentalMovieInfo Movie,
        RentalCustomerInfo Customer
    );

    /// <summary>
    /// Dados básicos do filme num aluguer.
    /// </summary>
    public record RentalMovieInfo(
        int Id,
        string Title,
        double PricePerDay
    );

    /// <summary>
    /// Dados básicos do cliente num aluguer (sem email/telefone).
    /// </summary>
    public record RentalCustomerInfo(
        int Id,
        string Name
    );
}
