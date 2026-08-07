namespace myjinxin
{
  using System;

  public class Kata
  {
    public int[] Withdraw(int n)
    {
      //coding and coding..
      int[] res = new int[3] { 0, 0, 0 };

      while (n != 0)
      {
        if (n % 100 == 0)
        {
          res[0] = n / 100;
          n = n % 100;
          continue;
        }

        if (n % 50 == 0)
        {
          res[1]++;
          n = n - 50;
          continue;
        }

        res[2]++;
        n = n - 20;
      }

      return res;
    }
  }
}