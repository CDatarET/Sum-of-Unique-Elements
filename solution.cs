public class Solution {
    public int SumOfUnique(int[] nums) {
        Dictionary<int, int> d = new Dictionary<int, int>();
        foreach(int n in nums){
            if(d.ContainsKey(n)) d[n]++;
            else d[n] = 1;
        }

        int sum = 0;
        foreach(int n in d.Keys){
            if(d[n] == 1) sum += n;
        }

        return sum;
    }
}
