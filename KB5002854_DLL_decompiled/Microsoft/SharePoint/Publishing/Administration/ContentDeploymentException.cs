using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ContentDeploymentException : Exception
{
	public ContentDeploymentException()
	{
	}

	public ContentDeploymentException(string message)
		: base(message)
	{
	}

	public ContentDeploymentException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private ContentDeploymentException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
