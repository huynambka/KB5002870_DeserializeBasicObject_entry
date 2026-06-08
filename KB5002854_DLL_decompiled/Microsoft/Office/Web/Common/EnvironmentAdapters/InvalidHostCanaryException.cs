using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class InvalidHostCanaryException : IStorageException
{
	public InvalidHostCanaryException()
	{
	}

	public InvalidHostCanaryException(string s)
		: base(s)
	{
	}

	public InvalidHostCanaryException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
