using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration.Topology;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SearchTopologyMainJobCreatingException : Exception
{
	public SearchTopologyMainJobCreatingException()
	{
	}

	public SearchTopologyMainJobCreatingException(string message)
		: base(message)
	{
	}

	public SearchTopologyMainJobCreatingException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected SearchTopologyMainJobCreatingException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
