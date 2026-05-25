namespace Model.Dtos;

public sealed record CustomerResponse(Guid Id, string Name, string Email, DateTime CreatedAtUtc);
