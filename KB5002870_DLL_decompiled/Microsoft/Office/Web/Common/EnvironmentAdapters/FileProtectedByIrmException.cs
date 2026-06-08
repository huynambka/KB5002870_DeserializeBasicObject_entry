using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class FileProtectedByIrmException : IStorageException
{
	public FileProtectedByIrmException()
	{
	}

	public FileProtectedByIrmException(string s)
		: base(s)
	{
	}

	public FileProtectedByIrmException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
