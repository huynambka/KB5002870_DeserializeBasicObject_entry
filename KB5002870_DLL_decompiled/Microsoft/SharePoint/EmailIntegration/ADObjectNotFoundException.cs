using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.EmailIntegration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ADObjectNotFoundException : ADException
{
	public ADObjectNotFoundException(string msg)
		: this(msg, null)
	{
	}

	public ADObjectNotFoundException(string msg, Exception ex)
		: base(msg, ex)
	{
	}

	public ADObjectNotFoundException(SerializationInfo Info, StreamingContext Context)
		: base(Info, Context)
	{
	}
}
