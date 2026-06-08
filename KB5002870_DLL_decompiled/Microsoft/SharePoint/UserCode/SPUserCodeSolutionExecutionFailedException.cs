using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserCodeSolutionExecutionFailedException : SPException
{
	private SPUserCodeSolutionExecutionFailedException()
	{
	}

	public SPUserCodeSolutionExecutionFailedException(string message, SPUserCodeSolutionProxiedException innerException)
		: base(message, innerException)
	{
	}

	private SPUserCodeSolutionExecutionFailedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
