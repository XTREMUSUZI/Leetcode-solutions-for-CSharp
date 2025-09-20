public class Solution {
    public int RomanToInt(string s) {
        Dictionary<char,int> nums = new Dictionary<char,int>();
        
        nums.Add('I',1);
        nums.Add('V',5);
        nums.Add('X',10);
        nums.Add('L',50);
        nums.Add('C',100);
        nums.Add('D',500);
        nums.Add('M',1000);
        int total=0;
        int length=s.Length;
        for(int i=0;i<s.Length-1;i++){
            if(nums[s[i]]<nums[s[i+1]]){
                total-=nums[s[i]];
            }else{
                total+=nums[s[i]];
            }
        }
        total+=nums[s[length-1]];
        return total;
    }
}
