using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TimeCardWebPartTodayContainer : TimeCardInputContainer
{
	public override string UpdateJSFuncExpression
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.IsHoliday)
			{
				return "wpUpdateUserInputHoliday(this)";
			}
			return "wpUpdateUserInput(this)";
		}
	}

	internal TimeCardWebPartTodayContainer(DateTime date, ITimeCard timeCard)
		: base(date, timeCard, null)
	{
	}

	internal TimeCardWebPartTodayContainer(DateTime date, ITimeCard timeCard, SPItem item)
		: base(date, timeCard, item)
	{
	}
}
