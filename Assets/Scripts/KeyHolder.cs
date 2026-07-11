
using System.Linq;
using System.Security.Cryptography;
using System.Text;

public static class KeyHolder
{
     public const byte MAX_PLAYERS = 6;
    public static string DataHasher(string baseData)
    {
        return string.Join("", MD5.Create().ComputeHash(Encoding.ASCII.GetBytes(baseData)).Select(s => s.ToString("x2")));
    }
}
