using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Applications.GroupBoard.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileDateTimeInputValidator : System.Web.UI.MobileControls.CustomValidator
{
	internal SPMobileGroupBoardDateTimeInput InputControl { get; set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SPCalendarType calendarType = SPMobileDateTimeCommon.GetCalendarType(SPContext.Current);
		base.ErrorMessage = SPMobileDateTimeCommon.GetDateTimeOutOfRangeErrorMessage(calendarType);
		base.ServerValidate += ValidateDateTime;
	}

	private void ValidateDateTime(object sender, ServerValidateEventArgs e)
	{
		bool isValid = false;
		if (InputControl != null)
		{
			if (InputControl.ParsedDateTime is DateTime)
			{
				SPContext context = SPContext.GetContext(Context);
				SPCalendarType calendarType = SPMobileDateTimeCommon.GetCalendarType(context);
				DateTime target = Convert.ToDateTime(InputControl.ParsedDateTime, CultureInfo.InvariantCulture);
				isValid = SPMobileDateTimeCommon.IsValidDate(target, calendarType);
			}
			else if (InputControl.ParsedDateTime is string text)
			{
				isValid = !text.Equals("#VALUE!");
			}
		}
		e.IsValid = isValid;
	}
}
