public class Solution {
    public void MoveZeroes(int[] nums) {
        int j = 0;
        int  len = nums.Length;
        for(int i = 0; i < len; i++)
        {
            if(nums[i]!=0)
            {
                int temp = nums[i];
                nums[i] = nums[j];
                nums[j] = temp;
                j++;
            }
        }
        

    }
}