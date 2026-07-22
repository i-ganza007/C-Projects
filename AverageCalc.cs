class AverageSolution
{
    public static double FindAverage(double[] array)
    {
    if(array.Length == 0){
      return 0;
    }
        double sum = 0;
        foreach(var num in array){
          sum += num;
        }
      return sum/array.Length;
    }
} 