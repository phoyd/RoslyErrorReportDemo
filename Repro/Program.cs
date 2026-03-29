public static class Program
{
    public static void Main()
    {
        var x = new V<float>(1f);
        checked
        {
            x = x / x;
        }
    }
}