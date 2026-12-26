public class Solution {
    public int BestClosingTime(string customers) {
        int penalty = 0;

    // Initial penalty: shop closes at hour 0
    foreach (char ch in customers)
    {
        if (ch == 'Y')
            penalty++;
    }

    int minPenalty = penalty;
    int bestHour = 0;

    for (int i = 0; i < customers.Length; i++)
    {
        if (customers[i] == 'Y')
        {
            penalty--;
        }
        else
        {
            penalty++;
        }

        if (penalty < minPenalty)
        {
            minPenalty = penalty;
            bestHour = i + 1;
        }
    }

    return bestHour;
    }
}