class Solution {
private:
    int rob_linear(int start, int end, const vector<int>& nums){
        int prev1 = 0;
        int prev2 = 0;

        for (int i = start; i <= end; ++i){
            int rob = nums[i] + prev2;
            int skip = prev1;

            int current = max(rob, skip);

            prev2 = prev1;
            prev1 = current;
        }

        return prev1;
    }
public:
    int rob(vector<int>& nums) {
        int n = nums.size();
        if (n == 1) return nums[0];

        return max(
            rob_linear(0, n-2, nums),
            rob_linear(1, n-1, nums)
        );

    }
};
