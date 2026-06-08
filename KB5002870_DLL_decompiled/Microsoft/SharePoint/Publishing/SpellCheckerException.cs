using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SpellCheckerException : Exception
{
	public SpellCheckerException()
	{
	}

	public SpellCheckerException(string message)
		: base(message)
	{
	}

	public SpellCheckerException(string message, Exception exception)
		: base(message, exception)
	{
	}

	protected SpellCheckerException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
