public class Solution {
    public int FirstUniqChar(string s) {
        char[] arr = new char[26];
        int len = s.Length;

        foreach(var ele in s)
        {
            arr[ele - 'a']++;
            Console.WriteLine(arr[ele-'a']);
        }

        for(int i = 0; i < s.Length;i++)
        {
            if(arr[s[i] - 'a'] == 1)
            {
                return i;
            }
        }
        return -1;
    }
}