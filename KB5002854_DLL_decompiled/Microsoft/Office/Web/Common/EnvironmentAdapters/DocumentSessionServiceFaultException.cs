using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class DocumentSessionServiceFaultException : IStorageException
{
	public DocumentSessionServiceFaultException(string s)
		: base(s)
	{
	}

	public DocumentSessionServiceFaultException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
