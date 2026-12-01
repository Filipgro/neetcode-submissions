public class Solution {
    public string ReverseWords(string s) {
        string[] list = s.Split(' ');
        for (int i = 0; i < list.Length; i++)
        {
            list[i] = swap(list[i]);
        }
        string res = string.Join(" ", list);
        return res;
    }
    string swap(string str)
    {
        char[] arr = str.ToCharArray();
        int l = 0;
        int r = arr.Length - 1;
        while (l < r)
        {
            char temp = arr[l];
            arr[l] = arr[r];
            arr[r] = temp;
            l++;
            r--;
        }
        return new string(arr);
    }
}