class MessageStore
{
    List<string> messages = new List<string>(){};
    public bool TryAdd(string message)
    {
        
        bool isValid = MessageValidator.IsValid(message);

        if (isValid)
        {
            messages.Add(message);
            return true;
        }
        return false;
    }

    public IReadOnlyList<string> GetAll()
    {
            return messages;        
    }

    public int Count()
    {
        return messages.Count;
    }

}