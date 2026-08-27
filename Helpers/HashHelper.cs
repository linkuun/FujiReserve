namespace FujiReserve.Web.Helpers;

public static class HashHelper
{
    public static string GenerateHash(string password)
        => BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
}