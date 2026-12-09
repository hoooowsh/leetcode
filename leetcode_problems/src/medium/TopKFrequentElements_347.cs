class Program
{
    static void Main(string[] args)
    {

    }
    public class Solution
    {
        public int[] TopKFrequent(int[] nums, int k)
        {
            var dic = new Dictionary<int, int>();
            for (int i = 0; i < nums.Length; i++)
            {
                if (dic.ContainsKey(nums[i]))
                {
                    dic[nums[i]]++;
                }
                else
                {
                    dic.Add(nums[i], 1);
                }
            }
            return dic.OrderByDescending(kv => kv.Value).Take(k).Select(kv => kv.Key).ToArray();
        }

        public int[] TopKFrequent2(int[] nums, int k)
        {
            var dic = new Dictionary<int, int>();
            for (int i = 0; i < nums.Length; i++)
            {
                if (dic.ContainsKey(nums[i]))
                {
                    dic[nums[i]]++;
                }
                else
                {
                    dic.Add(nums[i], 1);
                }
            }

            // bucket sort
            List<int>[] bucket = new List<int>[nums.Length + 1];
            foreach (var (key, count) in dic)
            {
                if (bucket[dic[key]] != null)
                {
                    bucket[dic[key]].Add(key);
                }
                else
                {
                    bucket[dic[key]] = [key];
                }
            }
            int[] result = new int[k];
            var index = 0;
            for (int i = bucket.Length - 1; i >= 0; i--)
            {
                if (bucket[i] != null)
                {
                    for (int j = 0; j < bucket[i].Count; j++)
                    {
                        if (index >= k)
                        {
                            break;
                        }
                        result[index] = bucket[i][j];
                        index++;
                    }
                }
            }
            return result;
        }
    }
}