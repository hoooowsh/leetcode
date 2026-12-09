using System.IO.Pipelines;

public class Program
{
    static void Main(string[] args)
    {

    }
    public class Solution
    {

        public string Encode(IList<string> strs)
        {
            var result = "";
            for (int i = 0; i < strs.Count; i++)
            {
                var temp = strs[i].Length + "|" + strs[i];
                result += temp;
            }
            return result;
        }

        public List<string> Decode(string s)
        {
            int index = 0;
            List<string> result = new List<string>();
            while (index < s.Length)
            {
                int start = index;
                while (s[index] != '|')
                {
                    index++;
                }
                int len = int.Parse(s.Substring(start, index - start));
                result.Add(s.Substring(index + 1, len));
                index = index + len + 1;
            }
            return result;
        }
    }

}