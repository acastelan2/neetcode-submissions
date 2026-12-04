public class Solution {
    private int DFS(int i, string s, int[] cache){
        if (i >= s.Length) return 1;
        if (cache[i] != -1) return cache[i];
        if (s[i] == '0') return 0;

        int groupings = DFS(i+1, s, cache);
        if (i+1 < s.Length && (s[i] == '1' || (s[i] == '2' && s[i+1] <= '6'))){
            groupings += DFS(i+2, s, cache);
        }

        cache[i] = groupings;
        return groupings;
    }
    public int NumDecodings(string s) {
        var cache = new int[s.Length];
        Array.Fill(cache, -1);

        return DFS(0, s, cache);
    }
}
