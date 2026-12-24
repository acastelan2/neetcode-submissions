public class Solution {
    public int NumDecodings(string s) {
        int n = s.Length;
        if (s[0] == '0') return 0;

        int prev1 = 1;
        int prev2 = 1;

        for (int i = 1; i < n; i++){
            int curr = 0;

            if (s[i] != '0'){
                curr += prev1;
            } 

            int twoDigits = int.Parse(s.Substring(i-1, 2));

            if (twoDigits >= 10 && twoDigits <= 26){
                curr += prev2;
            }

            prev2 = prev1;
            prev1 = curr;
        }

        return prev1;
    }
}
