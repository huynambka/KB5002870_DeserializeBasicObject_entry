using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileGroupBoardWhereaboutListDateRangeLabel : SPMobileComponent
{
	private Label m_Label;

	protected virtual DateTime StartDate
	{
		get
		{
			string internalName = "From";
			return GroupBoardMobileUtility.GetDateTimeFieldValue(Item, internalName);
		}
	}

	protected virtual DateTime EndDate
	{
		get
		{
			string internalName = "Until";
			return GroupBoardMobileUtility.GetDateTimeFieldValue(Item, internalName);
		}
	}

	protected virtual Label LabelControl
	{
		get
		{
			if (m_Label == null)
			{
				m_Label = new Label();
				m_Label.BreakAfter = BreakAfter;
			}
			return m_Label;
		}
	}

	internal string GetDateTimeString(DateTime dt)
	{
		string result = string.Empty;
		if (dt != DateTime.MinValue && RegionalSettings != null)
		{
			if (dt.Date == DateTime.Today)
			{
				bool time = RegionalSettings.Time24;
				DateOptions dateOptions = GroupBoardUtility.CreateDateOptions(RegionalSettings);
				result = dateOptions.GetTimeStringFromPattern(dt, time);
			}
			else
			{
				int localeId = (int)RegionalSettings.LocaleId;
				CultureInfo cultureInfo = new CultureInfo(localeId);
				string shortDateFormatString = GroupBoardUtility.GetShortDateFormatString(RegionalSettings);
				result = dt.ToString(shortDateFormatString, cultureInfo);
			}
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		string dateTimeString = GetDateTimeString(StartDate);
		string dateTimeString2 = GetDateTimeString(EndDate);
		if (!string.IsNullOrEmpty(dateTimeString) || !string.IsNullOrEmpty(dateTimeString2))
		{
			Controls.Clear();
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string format = SPResource.GetString("MobileSRSameDayScheduleFormat");
			LabelControl.Text = string.Format(invariantCulture, format, new object[2] { dateTimeString, dateTimeString2 });
			Controls.Add(LabelControl);
		}
	}
}
