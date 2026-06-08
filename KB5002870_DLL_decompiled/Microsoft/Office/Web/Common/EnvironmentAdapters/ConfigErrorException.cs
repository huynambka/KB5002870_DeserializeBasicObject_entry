using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class ConfigErrorException : IStorageException
{
	public ConfigErrorException(string s)
		: base(s)
	{
	}

	public ConfigErrorException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
