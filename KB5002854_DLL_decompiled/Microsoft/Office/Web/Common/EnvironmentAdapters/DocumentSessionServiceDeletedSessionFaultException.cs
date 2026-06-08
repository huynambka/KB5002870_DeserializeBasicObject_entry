using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class DocumentSessionServiceDeletedSessionFaultException : DocumentSessionServiceFaultException
{
	public DocumentSessionServiceDeletedSessionFaultException(string s)
		: base(s)
	{
	}

	public DocumentSessionServiceDeletedSessionFaultException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
