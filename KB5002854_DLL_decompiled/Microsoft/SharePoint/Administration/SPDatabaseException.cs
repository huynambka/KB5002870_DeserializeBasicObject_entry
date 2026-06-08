using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPDatabaseException : Exception
{
	internal int ErrorCode => base.HResult;

	public SPDatabaseException(string message)
		: base(message)
	{
	}

	public SPDatabaseException()
	{
	}

	public SPDatabaseException(string error, Exception e)
		: base(error, e)
	{
	}

	internal SPDatabaseException(string message, int hr)
		: base(message)
	{
		base.HResult = hr;
	}
}
