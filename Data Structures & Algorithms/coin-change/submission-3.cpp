class Solution {
private:
    int dfs(int remaining, const vector<int>& coins, vector<int>& cache){
        if (remaining == 0) return 0;
        if (remaining < 0) return INT_MAX;

        if (cache[remaining] != -1) return cache[remaining];

        int minCoins = INT_MAX;

        for (int coin : coins){
            int numCoins = dfs(remaining-coin, coins, cache);
            if (numCoins != INT_MAX)
                minCoins = min(minCoins, numCoins+1);
        }

        cache[remaining] = minCoins;
        return minCoins;
    }
public:
    int coinChange(vector<int>& coins, int amount) {
        vector<int> cache(amount+1, -1);

        int res = dfs(amount, coins, cache);
        return res == INT_MAX ? -1 : res;
    }
};
