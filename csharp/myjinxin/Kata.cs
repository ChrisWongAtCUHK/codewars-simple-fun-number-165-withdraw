namespace myjinxin
{
  using System;

  public class Kata
  {
    public int[] Withdraw(int n)
    {
      int[] notes = [100, 50, 20];
      int[] result = new int[3];
      for (int i = 0; i < notes.Length; i++)
      {
        // handle x60 and x80
        if (i == 1 && n % notes[2] == 0)
        {
          result[i] = 0;
          continue;
        }

        // handle x10 and x30
        if (i == 1 && (n % notes[i] == 10 || n % notes[i] == 30))
        {
          result[i] = 1;
          n -= notes[i];
          continue;
        }

        result[i] = n / notes[i];
        n %= notes[i];

        // handle x10 and x30
        if (i == 0 && (n % notes[i + 1] == 10 || n % notes[i + 1] == 30) && n % notes[i] != 60 && n % notes[i] != 80)
        {
          result[i]--;
          n += notes[i];
        }
      }
      return result;
    }
  }
}