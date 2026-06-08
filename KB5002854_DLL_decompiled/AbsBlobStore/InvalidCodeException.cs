namespace AbsBlobStore;

public class InvalidCodeException : CatastrophicBugException
{
	public InvalidCodeException()
	{
	}

	public InvalidCodeException(string message)
		: base(message)
	{
	}
}
