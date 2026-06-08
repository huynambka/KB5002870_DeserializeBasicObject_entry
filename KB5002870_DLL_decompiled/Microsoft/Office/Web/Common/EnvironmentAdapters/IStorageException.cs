using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class IStorageException : Exception
{
	public IStorageException()
	{
	}

	public IStorageException(string s)
		: base(s)
	{
	}

	public IStorageException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
