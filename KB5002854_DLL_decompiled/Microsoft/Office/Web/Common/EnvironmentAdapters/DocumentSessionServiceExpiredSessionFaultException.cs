using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class DocumentSessionServiceExpiredSessionFaultException : DocumentSessionServiceFaultException
{
	public DocumentSessionServiceExpiredSessionFaultException(string s)
		: base(s)
	{
	}

	public DocumentSessionServiceExpiredSessionFaultException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
