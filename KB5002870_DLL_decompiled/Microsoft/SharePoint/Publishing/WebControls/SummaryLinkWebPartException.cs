using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SummaryLinkWebPartException : Exception
{
	public SummaryLinkWebPartException()
	{
	}

	public SummaryLinkWebPartException(string message)
		: base(message)
	{
	}

	public SummaryLinkWebPartException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private SummaryLinkWebPartException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
