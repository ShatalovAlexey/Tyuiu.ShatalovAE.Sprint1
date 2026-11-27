using System;
using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.ShatalovAE.Sprint1.Task6.V12.Lib
{
    public class DataService : ISprint1Task6V12
    {
        public bool CheckLastWordRepetiton(string value)
        {
            string[] words = value.Split(new char[] { ' ', ',', '.', '!', '?', ':', ';', '-', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length < 2)
            {
                return false;
            }

            string lastWord = words[words.Length - 1];
            for (int i = 0; i < words.Length - 1; i++)
            {
                if (string.Equals(words[i], lastWord, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}