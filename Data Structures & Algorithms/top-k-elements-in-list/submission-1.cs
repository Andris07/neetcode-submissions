public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> hashmap = new();

        foreach(var num in nums)
        {
            if (!hashmap.ContainsKey(num)) hashmap[num] = 1;
            else hashmap[num]++;
        }

        List<int>[] buckets = new List<int>[nums.Length + 1];

        for (int i = 0; i < buckets.Length; i++)
        {
            buckets[i] = new List<int>();
        }

        foreach(var pair in hashmap)
        {
            buckets[pair.Value].Add(pair.Key);
        }

        List<int> result = new();

        for (int freq = nums.Length; freq > 0 && result.Count < k; freq--)
        {
            if (buckets[freq] != null && buckets[freq].Count > 0)
            {
                result.AddRange(buckets[freq]);
            }
        }

        return result.ToArray();
    }
}
