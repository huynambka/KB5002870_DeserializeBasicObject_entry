using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Design;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DesignException : Exception
{
	public DesignException()
	{
	}

	public DesignException(string message)
		: base(message)
	{
	}

	public DesignException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected DesignException(SerializationInfo si, StreamingContext sc)
		: base(si, sc)
	{
	}
}
