public class Solution {
    private int DFS(int remaining, int[] coins, int[] cache){
        if (remaining == 0) return 0;
        if (remaining < 0) return int.MaxValue;

        if (cache[remaining] != -1) return cache[remaining];

        int minCoins = int.MaxValue;

        foreach (int coin in coins){
            int numCoins = DFS(remaining-coin, coins, cache);
            if (numCoins != int.MaxValue){
                minCoins = Math.Min(minCoins, numCoins+1);
            }
        }

        cache[remaining] = minCoins;
        return minCoins;
    }
    public int CoinChange(int[] coins, int amount) {
        var cache = new int[amount+1];
        Array.Fill(cache, -1);

        int res = DFS(amount, coins, cache);
        return res == int.MaxValue ? -1 : res;
    }
}
