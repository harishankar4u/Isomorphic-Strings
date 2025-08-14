class program
{
    public static void Main(string[] args)
    {
        Console.WriteLine(IsIsomorphic("egg", "add")); //true
        Console.WriteLine(IsIsomorphic("foo", "bar"));  // false
        Console.WriteLine(IsIsomorphic("paper", "title")); //true
        Console.WriteLine(IsIsomorphic("123", "12345")); //false
    }
    public static bool IsIsomorphic(string s, string t)
    {
        Dictionary<char, char> mapST = new Dictionary<char, char>();
        Dictionary<char, char> mapTS = new Dictionary<char, char>();
        if (s.Length != t.Length)
        {
            return false;
        }
        for (int i = 0; i < s.Length; i++)
        {
            char c1 = s[i];
            char c2 = t[i];
            if (mapST.ContainsKey(c1))
            {
                if (mapST[c1]!=c2)
                {
                    return false;
                }
            }
            mapST[c1] = c2;
            if (mapTS.ContainsKey(c2))
            {
                if (mapTS[c2] != c1)
                {
                    return false;
                }
            }
            mapTS[c2] = c1;
        }
        return true;
    }
}