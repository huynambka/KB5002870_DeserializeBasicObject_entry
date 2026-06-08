using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class NoCobaltGraphException : IStorageException
{
	public NoCobaltGraphException(string s)
		: base(s)
	{
	}

	public NoCobaltGraphException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
