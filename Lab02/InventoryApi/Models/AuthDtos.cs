namespace InventoryApi.Models;

public sealed record LoginRequest(string Username, string Password);

public sealed record AuthResponse(string Token, string Username, string Role, DateTime ExpiresAtUtc);

public sealed record UserInfoResponse(int Id, string Username, string Role);
