using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPDistributionGroupException : SPException
{
	public SPDistributionGroupException()
	{
	}

	public SPDistributionGroupException(string message)
		: base(message)
	{
	}

	public SPDistributionGroupException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected SPDistributionGroupException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}
}
