using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ContentByQueryWebPartException : Exception
{
	public ContentByQueryWebPartException()
	{
	}

	public ContentByQueryWebPartException(string message)
		: base(message)
	{
	}

	public ContentByQueryWebPartException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private ContentByQueryWebPartException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
