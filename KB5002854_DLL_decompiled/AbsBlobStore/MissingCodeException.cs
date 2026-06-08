namespace AbsBlobStore;

public class MissingCodeException : CatastrophicBugException
{
	public MissingCodeException()
	{
	}

	public MissingCodeException(string message)
		: base(message)
	{
	}
}
