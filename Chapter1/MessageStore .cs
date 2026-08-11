class MessageStore
{
    public bool TryAdd(string message)
    {
        List<string> strings = new List<string>(){};
        bool isValid = MessageValidator.IsValid(message);

        if (isValid)
        {
            strings.Add(message);
            return true;
        }
        return false;
    }


}