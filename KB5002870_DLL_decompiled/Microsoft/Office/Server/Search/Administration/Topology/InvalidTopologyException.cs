using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration.Topology;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InvalidTopologyException : Exception
{
	public InvalidTopologyException()
	{
	}

	public InvalidTopologyException(string message)
		: base(message)
	{
	}

	public InvalidTopologyException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected InvalidTopologyException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
