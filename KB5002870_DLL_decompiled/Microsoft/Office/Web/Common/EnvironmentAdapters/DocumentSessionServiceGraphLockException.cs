using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class DocumentSessionServiceGraphLockException : IStorageException
{
	public DocumentSessionServiceGraphLockException(string s)
		: base(s)
	{
	}

	public DocumentSessionServiceGraphLockException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
