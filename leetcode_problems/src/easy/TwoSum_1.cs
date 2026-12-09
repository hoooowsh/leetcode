class Program
{
    static void Main(string[] args)
    {
        var sol = new Solution();
        int[] nums = { 3,2,4 };
        int[] result = sol.TwoSum(nums, 6);
        Console.WriteLine(string.Join(", ", result));
    }

    public class Solution
    {
        public int[] TwoSum(int[] nums, int target)
        {
            int[] result = new int[2];
            var map = new Dictionary<int, int>();
            for (int i = 0; i < nums.Length; i++)
            {
                if (map.ContainsKey(nums[i]))
                {
                    map[nums[i]] += 1;
                }
                else
                {
                    map.Add(nums[i], 1);
                }
            }
            for (int i = 0; i < nums.Length; i++)
            {
                int num = target - nums[i];
                if (map.ContainsKey(num))
                {
                    if (num == nums[i])
                    {
                        if (map[num] <= 1)
                        {
                            continue;
                        }
                    }
                    result[0] = i;
                    for (int j = i + 1; j < nums.Length; j++)
                    {
                        if (nums[j] == num)
                        {
                            result[1] = j;
                            return result;
                        }
                    }
                }
            }
            return result;
        }
    }
}
