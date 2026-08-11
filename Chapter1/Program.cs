class Program
{
    public static  void Main()
    {
        MessageValidator mv = new MessageValidator();
        string MyPersonalMessage = "this";
        
        bool result = mv.IsValid(MyPersonalMessage);
        System.Console.WriteLine(result);

    }

}