public interface ICipher
{
    string encode(string input);
    string decode(string input);
}

public class ACipher : ICipher
{
    public string encode(string input)
    {
        
        char[] chars = input.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            if ((chars[i] >= 'a' && chars[i] < 'z') || (chars[i] >= 'A' && chars[i] < 'Z'))
            {
                chars[i] = (char)(chars[i] + 1);
            }
            else if (chars[i] == 'z' || chars[i] == 'Z')
            {
                chars[i] = (char)(chars[i] - 25);
            }
        }
        return new string(chars);
    }

    public string decode(string input)
    {
        char[] chars = input.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            if ((chars[i] > 'a' && chars[i] <= 'z') || (chars[i] >'A' && chars[i] <= 'Z'))
            {
                chars[i] = (char)(chars[i] - 1);
            }
            else if (chars[i] == 'a' || chars[i] == 'A')
            {
                chars[i] = (char)(chars[i] + 25);
            }
        }
        return new string(chars);
       
    }
}

public class BCipher : ICipher
{
    public string encode(string input)
    {
        char[] chars = input.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            if ((chars[i] >= 'a' && chars[i] <= 'z'))
            {
                chars[i] = (char)((int)('z') - (int)chars[i]  + (int)('a'));
            }
            else if((chars[i] >= 'A' && chars[i] <= 'Z'))
            {
                chars[i] = (char)((int)('Z') - (int)chars[i]  + (int)('A'));
            }
        }
        return new string(chars);
    }
    public string decode(string input)
    {
        char[] chars = input.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            if ((chars[i] >= 'a' && chars[i] <= 'z'))
            {
                chars[i] = (char)((int)('z') - (int)chars[i]  + (int)('a'));
            }
            else if((chars[i] >= 'A' && chars[i] <= 'Z'))
            {
                chars[i] = (char)((int)('Z') - (int)chars[i]  + (int)('A'));
            }
           
            

        }
        return new string(chars);
    }
}