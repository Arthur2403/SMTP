using System.Text;

public static class CryptoHelper
{
    public static string Encrypt(string text, int key)
    {
        return Caesar(text, key);
    }

    public static string Decrypt(string text, int key)
    {
        return Caesar(text, 26 - key);
    }

    private static string Caesar(string text, int shift)
    {
        var sb = new StringBuilder();

        foreach (char c in text)
        {
            if (!char.IsLetter(c))
            {
                sb.Append(c);
                continue;
            }

            char offset = char.IsUpper(c) ? 'A' : 'a';
            sb.Append((char)((c - offset + shift) % 26 + offset));
        }

        return sb.ToString();
    }
}
