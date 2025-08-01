using System.Threading.Channels;

class program
{
    static void Main(string[] args)
    {
        #region Question 1
        //int n = 3;
        //int x = 3;
        //int[] arr = { 11, 5, 3 };
        //int[] queries = { 1, 5, 13 };
        //for (int i = 0; i < n; i++)
        //{
        //    int z = queries[i];
        //    int count = 0;

        //    foreach (int num in arr)
        //    {
        //        if (num > z)
        //        {
        //            count++;
        //        }
        //    }
        //    Console.WriteLine(count);
        //}
        #endregion

        #region Question 2
        int x = 2;
        int[] arr = { 1, 3, 2, 3, 1 };
        bool isSorted = true;
        for (int i = 0; i < x - 1; i++)
        {
            if (arr[i] > arr[i + 1])
            {
                isSorted = false;
                break;
            }
        }
        if (isSorted)
        {
            Console.WriteLine("YES");
        }
        else
        {
            Console.WriteLine("NO");
        }
        #endregion









    }
}