public class Solution {
    public bool IsPalindrome(int x) {
        int rev = 0;
        for(int i=x;i>0;i/=10){
            rev=rev*10+i%10;
        }
        if(x==rev){
            return true;
        }else{
            return false;
        }
    }
}
