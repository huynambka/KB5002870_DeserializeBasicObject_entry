using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SchedulerInputException : SchedulerException
{
	public SchedulerInputException(string msg, Exception e)
		: base(msg, e)
	{
	}

	public SchedulerInputException(string msg)
		: base(msg)
	{
	}
}
