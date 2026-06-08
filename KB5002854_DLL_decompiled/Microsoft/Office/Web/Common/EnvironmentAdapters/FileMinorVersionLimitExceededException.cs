using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class FileMinorVersionLimitExceededException : IStorageException
{
	public FileMinorVersionLimitExceededException(string s)
		: base(s)
	{
	}

	public FileMinorVersionLimitExceededException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
