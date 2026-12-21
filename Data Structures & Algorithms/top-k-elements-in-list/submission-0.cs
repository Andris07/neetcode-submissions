public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> hashmap = new();

        foreach(var num in nums)
        {
            if (!hashmap.ContainsKey(num)) hashmap[num] = 1;
            else hashmap[num]++;
        }

        int[] result = hashmap.OrderByDescending(x => x.Value).Select(x => x.Key).Take(k).ToArray();

        return result;
    }
}
