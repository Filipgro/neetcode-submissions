public class Solution {
    public int PivotIndex(int[] nums) {
        int total = 0;
        List<int> prefix = new List<int>();
        foreach(int n in nums)
        {
            total += n; 
            prefix.Add(total);
        }

        for(int i = 0; i < nums.Length; i++)
        {
            int left = i == 0 ? 0: prefix[i-1];
            int right = total - prefix[i];
            if(left == right) return i;
        }
        return -1;
    }
}