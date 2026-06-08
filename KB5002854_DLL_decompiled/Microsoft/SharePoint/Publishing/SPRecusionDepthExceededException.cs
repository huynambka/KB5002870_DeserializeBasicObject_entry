using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPRecusionDepthExceededException : Exception
{
	public SPRecusionDepthExceededException()
	{
	}

	public SPRecusionDepthExceededException(string msg)
		: base(msg, null)
	{
	}

	public SPRecusionDepthExceededException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected SPRecusionDepthExceededException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
