class Transform
{
    delegate string Transform(string input);

static void Main()
{
    Transform transform = (s) => s.ToUpper();

    Console.WriteLine(transform("hello"));
}
}