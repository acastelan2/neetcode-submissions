public class Solution {
    private int RobLinear(int start, int end, int[] nums){
        int prev1 = 0;
        int prev2 = 0;

        for (int i = start; i <= end; i++){
            int rob = nums[i] + prev2;
            int skip = prev1;

            int current = Math.Max(rob, skip);

            prev2 = prev1;
            prev1 = current;
        }

        return prev1;
    }
    public int Rob(int[] nums) {
        int n = nums.Length;
        if (n == 1) return nums[0];

        return Math.Max(
            RobLinear(0, n-2, nums),
            RobLinear(1, n-1, nums)
        );
    }
}
