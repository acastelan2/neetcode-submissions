public class Solution {
    private int DFS(int i, int[] nums, int[] cache){
        if (cache[i] != 0) return cache[i];

        int length = 1;
        for (int j = i+1; j < nums.Length; j++){
            if (nums[j] > nums[i]){
                length = Math.Max(length, 1 + DFS(j, nums, cache));
            }
        }

        cache[i] = length;
        return length;
    }
    public int LengthOfLIS(int[] nums) {
        int res = 0;
        var cache = new int[nums.Length];

        for (int i = 0; i < nums.Length; i++){
            res = Math.Max(res, DFS(i, nums, cache));
        }

        return res;
    }
}
