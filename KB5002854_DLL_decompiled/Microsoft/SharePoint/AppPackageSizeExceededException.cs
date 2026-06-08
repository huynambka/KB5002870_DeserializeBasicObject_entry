using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AppPackageSizeExceededException : SPException
{
	public AppPackageSizeExceededException()
	{
	}

	public AppPackageSizeExceededException(string message)
		: base(message)
	{
	}

	public AppPackageSizeExceededException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private AppPackageSizeExceededException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
