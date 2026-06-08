using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPUserCodeTimeoutException : SPException
{
	internal SPUserCodeTimeoutException()
	{
	}

	internal SPUserCodeTimeoutException(string message)
		: base(message)
	{
	}

	internal SPUserCodeTimeoutException(string message, Exception innerException)
		: base(message, (innerException == null) ? null : new Exception(innerException.ToString()))
	{
	}

	private SPUserCodeTimeoutException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
