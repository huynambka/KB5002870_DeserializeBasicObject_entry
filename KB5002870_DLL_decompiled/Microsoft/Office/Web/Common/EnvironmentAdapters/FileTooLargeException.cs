using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class FileTooLargeException : IStorageException
{
	public FileTooLargeException(string s)
		: base(s)
	{
	}

	public FileTooLargeException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
