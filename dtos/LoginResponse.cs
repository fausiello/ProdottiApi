public record LoginResponse(
    string AccessToken, DateTime ExpiresAt, string newRefreshToken);
