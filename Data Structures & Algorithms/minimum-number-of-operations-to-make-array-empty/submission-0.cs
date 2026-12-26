public class Solution {
    public int MinOperations(int[] nums) {
        Dictionary<int, int> freq = new Dictionary<int, int>();

    // Count frequency
    foreach (int num in nums)
    {
        if (freq.ContainsKey(num))
        {
            freq[num]++;
        }
        else
        {
            freq[num] = 1;
        }
    }

    int operations = 0;

    // Calculate minimum operations
    foreach (var item in freq)
    {
        int count = item.Value;

        if (count == 1)
            return -1;

        operations += (count + 2) / 3;
    }

    return operations;

    }
}