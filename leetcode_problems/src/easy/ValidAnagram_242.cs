class Program
{
    static void Main(string[] args)
    {
        var sol = new Solution();
        string test1 = "ggii";
        string test2 = "eekk";
        Console.WriteLine(sol.IsAnagram(test1, test2));
    }
    public class Solution
    {
        public bool IsAnagram(string s, string t)
        {
            if (s.Length != t.Length)
            {
                return false;
            }
            int[] s_arr = new int[26];
            int[] t_arr = new int[26];
            for (int i = 0; i < s.Length; i++)
            {
                s_arr[s[i] - 'a'] += 1;
                t_arr[t[i] - 'a'] += 1;
            }
            for (int i = 0; i < s_arr.Length; i++)
            {
                if (s_arr[i] != t_arr[i])
                {
                    return false;
                }
            }
            return true;
        }
    }
}