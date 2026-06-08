using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class LockMismatchException : IStorageException
{
	public string CurrentLock { get; set; }

	public LockMismatchException()
	{
	}

	public LockMismatchException(string s)
		: base(s)
	{
	}

	public LockMismatchException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
