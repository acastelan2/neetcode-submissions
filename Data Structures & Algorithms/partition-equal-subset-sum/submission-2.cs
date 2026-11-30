public class Solution{
    private bool DFS(int i, int total, int target, int[] nums, int[,] cache){
        if (total == target) return true;
        if (i == nums.Length || total > target) 
            return false;

        if (cache[i, total] != -1)
            return cache[i, total] == 1;

        cache[i, total] = (
            DFS(i + 1, total + nums[i], target, nums, cache) ||
            DFS(i + 1, total, target, nums, cache)
        ) ? 1 : 0;

        return cache[i, total] == 1;
    }

    public bool CanPartition(int[] nums){
        int sum = nums.Sum();
        if (sum % 2 != 0) return false;

        int target = sum / 2;
        int[,] cache = new int[nums.Length, target + 1];

        for (int i = 0; i < nums.Length; i++){
            for (int j = 0; j <= target; j++){
                cache[i, j] = -1;
            }
        }

        return DFS(0, 0, target, nums, cache);
    }
}