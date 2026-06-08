using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration.Topology;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SearchTopologyAdminSyncException : Exception
{
	public SearchTopologyAdminSyncException()
	{
	}

	public SearchTopologyAdminSyncException(string message)
		: base(message)
	{
	}

	public SearchTopologyAdminSyncException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected SearchTopologyAdminSyncException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
