using System;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.EmailIntegration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ADException : ApplicationException
{
	public ADException(string msg)
		: this(msg, null)
	{
	}

	public ADException(string msg, Exception ex)
		: base(msg, ex)
	{
		base.Source = Assembly.GetAssembly(GetType()).GetName().Name;
	}

	public ADException(SerializationInfo Info, StreamingContext Context)
		: base(Info, Context)
	{
	}
}
