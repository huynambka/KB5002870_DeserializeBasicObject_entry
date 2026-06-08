using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DuplicateChannelNameException : Exception
{
	public DuplicateChannelNameException()
	{
	}

	public DuplicateChannelNameException(string message)
		: base(message)
	{
	}

	public DuplicateChannelNameException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private DuplicateChannelNameException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
