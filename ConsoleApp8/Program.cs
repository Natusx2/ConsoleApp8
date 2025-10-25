namespace ConsoleApp8
{
    
    
    class Point
    {
        private int xCords;
        private int yCords;

        public Point(): this(0, 0) { }

        public Point(int x, int y)
        {
            setX(x);
            setY(y); 
        }

        public void setX(int newX) 
        {
            if(newX > 0)
                xCords = newX;
            else
                xCords = 0;
        }
        public void setY(int newY) 
        {
            if (newY > 0)
                yCords = newY;
            else
                yCords = 0;
        }
        public int getX() { return xCords; }
        public int getY() { return yCords; }

        public void Print()
        {
            Console.WriteLine($"X: {xCords}; Y: {yCords}");
        }
        public int XCords;
    }
    
    
    internal class Program
    {

        static void Main(string[] args)
        {
            Point p = new Point(5, 9);
            p.Print();
            p.setX(8);
            p.getX();
            p.Print();
            







        }
    }
}