using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration.Topology;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InvalidTopologyOperationException : Exception
{
	public InvalidTopologyOperationException()
	{
	}

	public InvalidTopologyOperationException(string message)
		: base(message)
	{
	}

	public InvalidTopologyOperationException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected InvalidTopologyOperationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
