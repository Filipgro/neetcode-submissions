public class NumArray {
    List<int> prefix;
    public NumArray(int[] nums) {
        prefix = new List<int>();
        int total = 0;
        foreach(int n in nums)
        {
            total += n;
            prefix.Add(total);
        }
    }
    
    public int SumRange(int left, int right) {
        int preRight = prefix[right];
        int preLeft = left > 0 ? prefix[left - 1] : 0;
        return (preRight - preLeft); 
    }
}

/**
 * Your NumArray object will be instantiated and called as such:
 * NumArray obj = new NumArray(nums);
 * int param_1 = obj.SumRange(left,right);
 */