public class Solution {
    public string AddSpaces(string s, int[] spaces) {

        StringBuilder str = new StringBuilder();
        int startindex = 0;

        foreach (var ele in spaces)
        {
            str.Append(s.Substring(startindex, ele - startindex));
            str.Append(" ");

            startindex = ele;
        }

        str.Append(s.Substring(startindex));

        return str.ToString();
    }
}
