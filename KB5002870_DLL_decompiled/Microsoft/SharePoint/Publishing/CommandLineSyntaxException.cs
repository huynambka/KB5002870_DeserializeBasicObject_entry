using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CommandLineSyntaxException : Exception
{
	public CommandLineSyntaxException()
	{
	}

	public CommandLineSyntaxException(string message)
		: base(message)
	{
	}

	public CommandLineSyntaxException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private CommandLineSyntaxException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
