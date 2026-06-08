using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class FileUnknownException : IStorageException
{
	public FileUnknownException()
	{
	}

	public FileUnknownException(string s)
		: base(s)
	{
	}

	public FileUnknownException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
