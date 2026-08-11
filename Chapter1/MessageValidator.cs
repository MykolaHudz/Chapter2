public class MessageValidator
{
    public bool IsValid(string someMessage)
    {
        if(string.IsNullOrWhiteSpace(someMessage))
        {
            return false;
        }
        else if (someMessage.Length > 500)
        {
            return false;
        }

        return true;
    }


}