public class Solution {
    public int PartitionString(string s) {
        int count = 0;
        if(s.Length > 0)
            count =1;
        HashSet<char> res = new HashSet<char>();
        for(int i = 0 ; i < s.Length; i++)
        {
            if(res.Contains(s[i]))
            {
                count++;
                res.Clear();

            }
            res.Add(s[i]);
        }
        return count;

    }
}
