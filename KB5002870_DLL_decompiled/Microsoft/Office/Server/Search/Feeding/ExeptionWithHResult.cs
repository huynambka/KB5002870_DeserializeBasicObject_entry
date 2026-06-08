using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Feeding;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ExeptionWithHResult : Exception
{
	public ExeptionWithHResult(long hr)
	{
		base.HResult = (int)hr;
	}
}
