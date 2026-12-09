using System.Runtime.CompilerServices;

class Program
{
    static void Main(string[] args)
    {
        var sol = new Solution();

    }
    public class Solution
    {
        public IList<IList<string>> GroupAnagrams(string[] strs)
        {
            var dic = new Dictionary<string, IList<string>>();
            for (int i = 0; i < strs.Length; i++)
            {
                char[] chars = new char[26];
                foreach (char c in strs[i])
                {
                    chars[c - 'a']++;
                }
                string key = new string(chars);
                if (dic.ContainsKey(key))
                {
                    dic[key].Add(strs[i]);
                }
                else
                {
                    List<string> list = [strs[i]];
                    dic.Add(key, list);
                }
            }
            return dic.Values.ToList();
        }
    }
}