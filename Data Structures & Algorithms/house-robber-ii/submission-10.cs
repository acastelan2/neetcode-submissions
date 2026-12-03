public class Solution {
    private int DFS(int start, int end, int[] nums, int[] cache){
        if (start >= end) return 0;
        if (cache[start] != -1) return cache[start];

        return cache[start] = Math.Max
        (
            DFS(start+2, end, nums, cache) + nums[start],
            DFS(start+1, end, nums, cache)
        );
    }

    private int Slice(int start, int end, int[] nums){
        var cache = new int[nums.Length];
        Array.Fill(cache, -1);

        return DFS(start, end, nums, cache);
    }

    public int Rob(int[] nums) {
        if (nums.Length == 1) return nums[0];

        return Math.Max
        (
            Slice(0, nums.Length-1, nums),
            Slice(1, nums.Length, nums)
        );
    }
}

