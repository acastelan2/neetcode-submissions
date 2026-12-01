public class Solution {
    public int MaxProduct(int[] nums) {
        int currMax = nums[0];
        int currMin = nums[0];
        int res = nums[0];

        for (int i = 1; i < nums.Length; i++){
            int n = nums[i];

            if (n < 0){
                int temp = currMax;
                currMax = currMin;
                currMin = temp;
            }

            currMax = Math.Max(n, currMax * n);
            currMin = Math.Min(n, currMin * n);

            res = Math.Max(res, currMax);
        }

        return res;
    }
}
