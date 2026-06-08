using System;

namespace AbsBlobStore;

public class CatastrophicBugException : Exception
{
	public CatastrophicBugException()
	{
	}

	public CatastrophicBugException(string message)
		: base(message)
	{
	}
}
