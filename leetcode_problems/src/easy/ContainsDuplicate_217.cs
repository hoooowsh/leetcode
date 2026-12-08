class Program
{
    static void Main(string[] args)
    {
        var sol = new Solution();
    }
}

public class Solution
{
    public bool ContainsDuplicate(int[] nums)
    {
        var hash = new HashSet<int>();
        for (int i = 0; i < nums.Length; i++)
        {
            hash.Add(nums[i]);
        }
        if(hash.Count != nums.Length)
        {
            return true;
        }
        return false;
    }
}