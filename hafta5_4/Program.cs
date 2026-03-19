using System;

class Program
{
    static void Main()
    {
        string metin = "merhaba";
        string ters = TersCevir(metin);

        Console.WriteLine("Ters: " + ters);
    }

    static string TersCevir(string s)
    {
        
        if (string.IsNullOrEmpty(s) || s.Length == 1)
            return s;

        
        return TersCevir(s.Substring(1)) + s[0];
    }
}