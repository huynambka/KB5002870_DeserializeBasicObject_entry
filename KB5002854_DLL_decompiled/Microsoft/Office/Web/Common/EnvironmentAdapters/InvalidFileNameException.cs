using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class InvalidFileNameException : IStorageException
{
	public InvalidFileNameException(string s)
		: base(s)
	{
	}

	public InvalidFileNameException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
