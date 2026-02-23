namespace assessment1.cs
{
    class Grades
    {
        private int[] arr = new int[5];


            public int this[int index] { 
        get => arr[index];
            set => arr[index]=value;
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
        Grades g = new Grades();
                g[0] = 80;
                g[1] = 50;
                g[2] = 60;
                g[3] = 20;
                g[4] = 10;

                for (int i = 0; i < 5; i++)
                {
                    Console.WriteLine(g[i]);

                }
            }
        }
}
