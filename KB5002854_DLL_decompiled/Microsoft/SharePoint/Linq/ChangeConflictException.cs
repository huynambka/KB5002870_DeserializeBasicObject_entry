using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Linq;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ChangeConflictException : Exception
{
	public ChangeConflictException()
	{
	}

	protected ChangeConflictException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public ChangeConflictException(string message)
		: base(message)
	{
	}

	public ChangeConflictException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
