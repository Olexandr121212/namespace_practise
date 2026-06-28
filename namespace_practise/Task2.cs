namespace namespace_practise
{
    namespace ShapePrinter
    {
        static internal class Triangle
        {
            static public void PrintTriangle(int height)
            {
                for (int i = 1; i <= height; i++)
                    Console.WriteLine(new string('*', i));
            }
        }

        static internal class Rectangle
        {
            static public void PrintRectangle(int width, int height)
            {
                for (int i = 1; i <= height; i++)
                    Console.WriteLine(new string('*', width));
            }
        }

        static internal class Square
        {
            static public void PrintSquare(int size)
            {
                for (int i = 1; i <= size; i++)
                    Console.WriteLine(new string('*', size));
            }
        }
    }
}