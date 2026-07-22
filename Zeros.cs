using System;

public class NoBoring 
{
    public static int NoBoringZeros(int n) 
    {
        if(n==0){
          return 0;
        }
      else{
        string nString = n.ToString();
        while(nString.EndsWith("0")){
          nString = nString[..nString.LastIndexOf("0")];
        }
        return int.Parse(nString);
      }
    }
}