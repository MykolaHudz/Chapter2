class Program
{
    public static  void Main()
    {
        string MyPersonalMessage = "this";
        
        bool result = MessageValidator.IsValid(MyPersonalMessage);
        System.Console.WriteLine(result);

    }

}