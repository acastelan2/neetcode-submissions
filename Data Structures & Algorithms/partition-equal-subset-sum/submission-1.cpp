
class Solution {
private:
    bool dfs(int i, int total, int target, const vector<int>& nums, vector<vector<int>>& cache){
        if (total == target) return true;
        if (i == nums.size() || total > target) return false;

        if (cache[i][total] != -1)
            return cache[i][total];

        cache[i][total] = 
            dfs(i + 1, total + nums[i], target, nums, cache) ||
            dfs(i + 1, total, target, nums, cache);

        return cache[i][total];
    }

public:
    bool canPartition(vector<int>& nums){
        int sum = accumulate(nums.begin(), nums.end(), 0);
        if (sum % 2 != 0) return false;

        int target = sum / 2;
        vector<vector<int>> cache(
            nums.size(), vector<int>(target + 1, -1)
        );

        return dfs(0, 0, target, nums, cache);
    }
};
