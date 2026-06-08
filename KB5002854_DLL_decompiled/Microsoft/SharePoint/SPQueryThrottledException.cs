using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPQueryThrottledException : SPException
{
	private SPQueryThrottledException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	public SPQueryThrottledException()
		: base(SPResource.GetString("ListThrottleText"), -2147024860)
	{
	}

	public SPQueryThrottledException(COMException comEx)
		: base(comEx)
	{
	}

	public SPQueryThrottledException(string strMessage, int errorCode)
		: base(strMessage, errorCode)
	{
	}

	public SPQueryThrottledException(string message)
		: base(message, -2147024860)
	{
	}

	public SPQueryThrottledException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
