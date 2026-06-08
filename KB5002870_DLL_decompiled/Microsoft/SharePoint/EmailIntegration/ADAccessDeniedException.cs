using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.EmailIntegration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ADAccessDeniedException : ADException
{
	public ADAccessDeniedException(string msg)
		: this(msg, null)
	{
	}

	public ADAccessDeniedException(string msg, Exception e)
		: base(msg, e)
	{
	}

	public ADAccessDeniedException(SerializationInfo Info, StreamingContext Context)
		: base(Info, Context)
	{
	}
}
