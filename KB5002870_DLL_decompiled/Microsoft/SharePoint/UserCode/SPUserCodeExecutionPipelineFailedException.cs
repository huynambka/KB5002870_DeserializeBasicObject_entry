using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserCodeExecutionPipelineFailedException : SPException
{
	private SPUserCodeExecutionPipelineFailedException()
	{
	}

	public SPUserCodeExecutionPipelineFailedException(string message)
		: base(message)
	{
	}

	public SPUserCodeExecutionPipelineFailedException(string message, Exception innerException)
		: base(message, (innerException == null) ? null : new Exception(innerException.ToString()))
	{
	}

	private SPUserCodeExecutionPipelineFailedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
