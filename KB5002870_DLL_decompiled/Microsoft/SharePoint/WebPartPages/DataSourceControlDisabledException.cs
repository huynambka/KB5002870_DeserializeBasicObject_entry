using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DataSourceControlDisabledException : SPException
{
	public DataSourceControlDisabledException()
	{
	}

	public DataSourceControlDisabledException(string s)
		: base(s)
	{
	}

	public DataSourceControlDisabledException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public DataSourceControlDisabledException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
