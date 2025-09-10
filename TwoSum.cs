public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        int[] solution=new int[2];
        foreach(int i in nums){
            for(int j = Array.IndexOf(nums,i)+1;j<nums.Length;j++){
                if(i+nums[j]==target){
                    solution[0]=Array.IndexOf(nums,i);
                    solution[1]=j;
                    return solution;
                    break;
                }else{
                    continue;
                }
            }
        }
        return solution;
    }
}
