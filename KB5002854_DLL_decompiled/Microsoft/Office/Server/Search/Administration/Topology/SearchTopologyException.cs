using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration.Topology;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SearchTopologyException : Exception
{
	public SearchTopologyException()
	{
	}

	public SearchTopologyException(string message)
		: base(message)
	{
	}

	public SearchTopologyException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected SearchTopologyException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
