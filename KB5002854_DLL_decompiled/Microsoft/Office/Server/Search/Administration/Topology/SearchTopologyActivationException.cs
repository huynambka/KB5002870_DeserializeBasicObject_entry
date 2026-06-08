using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration.Topology;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SearchTopologyActivationException : Exception
{
	public SearchTopologyActivationException()
	{
	}

	public SearchTopologyActivationException(string message)
		: base(message)
	{
	}

	public SearchTopologyActivationException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected SearchTopologyActivationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
