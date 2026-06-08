using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MyTimeCardRow : TimeCardInputContainer
{
	private int m_dayOfMonth;

	private string m_shortDayName;

	public string DayName => m_shortDayName;

	public int DayOfMonth => m_dayOfMonth;

	public string CssDayRowClassName
	{
		get
		{
			if (base.IsHoliday)
			{
				return "ms-gb-tc-holiday-tr";
			}
			return "ms-gb-tc-day-tr";
		}
	}

	public override string UpdateJSFuncExpression
	{
		get
		{
			if (base.IsHoliday)
			{
				return "updateUserInputHoliday(this)";
			}
			return "updateUserInput(this)";
		}
	}

	internal MyTimeCardRow(int dayOfMonth, string shortDayName, DateTime date, ITimeCard timeCard)
		: this(dayOfMonth, shortDayName, date, timeCard, null)
	{
	}

	internal MyTimeCardRow(int dayOfMonth, string shortDayName, DateTime date, ITimeCard timeCard, SPItem item)
		: base(date, timeCard, item)
	{
		m_shortDayName = shortDayName;
		m_dayOfMonth = dayOfMonth;
	}
}
