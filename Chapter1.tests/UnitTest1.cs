
namespace Chapter1.tests;

public class UnitTest1
{
    [Fact]
    public void ValidMessage_ShouldReturnTrue()
    {
        // Arrange
        var message = "Hello, World!";
        var validator = new MessageValidator();
        
        // Act
        var result = validator.IsValid(message);
        
        // Assert
        Assert.True(result);
    }
    
    [Fact]
    public void EmptyMessage_ShouldReturnFalse()
    {
        // Arrange
        var message = "";
        var validator = new MessageValidator();
        
        // Act
        var result = validator.IsValid(message);
        
        // Assert
        Assert.False(result);
    }

    [Fact]
    public void NullMessage_ShouldReturnFalse()
    {
        // Arrange
        string message = null!;
        var validator = new MessageValidator();
        
        // Act
        var result = validator.IsValid(message);
        
        // Assert
        Assert.False(result);
    }

    [Fact]
    public void WhitespaceOnlyMessage_ShouldReturnFalse()
    {
        // Arrange
        var message = "   \t\n   ";
        var validator = new MessageValidator();
        
        // Act
        var result = validator.IsValid(message);
        
        // Assert
        Assert.False(result);
    }

    [Fact]
    public void MessageLongerThan500Chars_ShouldReturnFalse()
    {
        // Arrange
        var message = new string('a', 501);
        var validator = new MessageValidator();
        
        // Act
        var result = validator.IsValid(message);
        
        // Assert
        Assert.False(result);
    }

    [Fact]
    public void MessageExactly500Chars_ShouldReturnTrue()
    {
        // Arrange
        var message = new string('a', 500);
        var validator = new MessageValidator();
        
        // Act
        var result = validator.IsValid(message);
        
        // Assert
        Assert.True(result);
    }
}
