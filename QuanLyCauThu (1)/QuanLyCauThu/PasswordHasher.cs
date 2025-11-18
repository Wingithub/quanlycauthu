using System;
using System.Security.Cryptography;
using System.Text;

public static class PasswordHasher
{
    private const int SaltSize = 16; 
    private const int HashSize = 20;
    private const int Iterations = 10000; 

    // Mã hóa mật khẩu
    public static string HashPassword(string password)
    {
        // Tạo salt ngẫu nhiên
        byte[] salt;
        new RNGCryptoServiceProvider().GetBytes(salt = new byte[SaltSize]);

        // Tạo hash
        var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations);
        byte[] hash = pbkdf2.GetBytes(HashSize);

        // Kết hợp salt và hash
        byte[] hashBytes = new byte[SaltSize + HashSize];
        Array.Copy(salt, 0, hashBytes, 0, SaltSize);
        Array.Copy(hash, 0, hashBytes, SaltSize, HashSize);

        // Chuyển sang base64
        string hashedPassword = Convert.ToBase64String(hashBytes);
        return hashedPassword;
    }

    // Xác minh mật khẩu
    public static bool VerifyPassword(string password, string hashedPassword)
    {
        try
        {
            
            byte[] hashBytes = Convert.FromBase64String(hashedPassword);

           
            byte[] salt = new byte[SaltSize];
            Array.Copy(hashBytes, 0, salt, 0, SaltSize);

          
            var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations);
            byte[] hash = pbkdf2.GetBytes(HashSize);

            
            for (int i = 0; i < HashSize; i++)
            {
                if (hashBytes[i + SaltSize] != hash[i])
                    return false;
            }
            return true;
        }
        catch
        {
            return false;
        }
    }
}