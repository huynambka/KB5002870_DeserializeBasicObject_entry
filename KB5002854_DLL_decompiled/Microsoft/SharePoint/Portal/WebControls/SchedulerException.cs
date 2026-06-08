using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SchedulerException : ApplicationException
{
	public SchedulerException(string msg, Exception e)
		: base(msg, e)
	{
	}

	public SchedulerException(string msg)
		: base(msg)
	{
	}
}
