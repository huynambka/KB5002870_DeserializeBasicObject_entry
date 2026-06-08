using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class QueryConfigurationImportException : Exception
{
	public QueryConfigurationImportException()
	{
	}

	public QueryConfigurationImportException(string message)
		: base(message)
	{
	}

	public QueryConfigurationImportException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected QueryConfigurationImportException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
