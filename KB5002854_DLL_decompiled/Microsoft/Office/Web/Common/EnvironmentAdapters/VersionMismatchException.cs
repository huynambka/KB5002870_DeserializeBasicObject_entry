using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class VersionMismatchException : IStorageException
{
	public string CurrentVersion { get; set; }

	public VersionMismatchException(string s)
		: base(s)
	{
	}

	public VersionMismatchException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
