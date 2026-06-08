using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserCodeExecutionPipelineTerminallyFailedException : SPException
{
	private SPUserCodeExecutionPipelineTerminallyFailedException()
	{
	}

	public SPUserCodeExecutionPipelineTerminallyFailedException(string message)
		: base(message)
	{
	}

	public SPUserCodeExecutionPipelineTerminallyFailedException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private SPUserCodeExecutionPipelineTerminallyFailedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
