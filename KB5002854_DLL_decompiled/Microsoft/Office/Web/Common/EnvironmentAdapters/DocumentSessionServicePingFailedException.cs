using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class DocumentSessionServicePingFailedException : IStorageException
{
	public DocumentSessionServicePingFailedException(string s)
		: base(s)
	{
	}

	public DocumentSessionServicePingFailedException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
