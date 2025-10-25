namespace ConsoleApp1
{
    class Freezer
    {
        public string Firm { get; set; }
        private int minT;
        public int MinT
        {
            get { return minT; }
            set
            {
                if (value < 0)
                    minT = value;
                else
                    minT = 0;
            }
        }
        private int maxT;
        public int MaxT
        {
            get { return maxT; }
            set
            {
                if (value < 0)
                    maxT = value;
                else
                    maxT = 0;
            }
        }
        private int size;
        public int Size
        {
            get { return size; }
            set
            {
                if (value > 0)
                    size = value;
                else
                    size = 0;
            }
        }
        private int height;
        public int Height
        {
            get { return height; }
            set
            {
                if (value > 0)
                    height = value;
                else
                    height = 0;
            }
        }
        static string color;
        static int count;
        static Freezer()
        {
            count = 0;
            color = "White";
        }
        public Freezer(string f, int x, int y, int v, int h)
        {
            Firm = f;
            MinT = x;
            MaxT = y;
            Size = v;
            Height = h;
            count++;
        }
        public override string ToString()
        {
            return $"Freezer has this propeties: firm: {Firm}, min temperature: {minT}," +
                $" max temperature: {maxT}, color: {color}, size: {size} and height: {height}." +
                $" Number of freezers: {count}";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {

            Freezer f = new Freezer("LG", -10, -20, 100, 20);
            Console.WriteLine(f);
            Freezer f1 = new Freezer("SAMSUNG", -8, -30, 90, 25);
            Console.WriteLine(f1);
        }
    }
}