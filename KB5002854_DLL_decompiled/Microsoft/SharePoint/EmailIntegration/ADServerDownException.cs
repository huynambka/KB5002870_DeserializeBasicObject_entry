using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.EmailIntegration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ADServerDownException : ADException
{
	public ADServerDownException(string msg)
		: this(msg, null)
	{
	}

	public ADServerDownException(string msg, Exception e)
		: base(msg, e)
	{
	}

	public ADServerDownException(SerializationInfo Info, StreamingContext Context)
		: base(Info, Context)
	{
	}
}
