using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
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
public class SPMobileGroupBoardDateTimeInput : SPMobileComponent
{
	private SPMobileTextBox m_textBox;

	private SPMobileDateTimeInputValidator m_validatorControl;

	private object m_parsedDateTime;

	public SPMobileTextBox TextBoxControl
	{
		get
		{
			if (m_textBox == null)
			{
				int num = 8;
				m_textBox = new SPMobileTextBox
				{
					Numeric = true,
					Size = num,
					MaxLength = num,
					ID = ID + "__TextBox",
					BreakAfter = BreakAfter
				};
			}
			return m_textBox;
		}
	}

	protected SPMobileDateTimeInputValidator ValidatorControl
	{
		get
		{
			if (m_validatorControl == null)
			{
				m_validatorControl = new SPMobileDateTimeInputValidator
				{
					ControlToValidate = TextBoxControl.ID,
					InputControl = this,
					BreakAfter = BreakAfter
				};
			}
			return m_validatorControl;
		}
	}

	internal object ParsedDateTime
	{
		get
		{
			if (m_parsedDateTime == null && !string.IsNullOrEmpty(TextBoxControl.Text))
			{
				m_parsedDateTime = SPMobileDateTimeCommon.ParseNumbers(TextBoxControl.Text, (int)RegionalSettings.LocaleId, CurrentCalendarType);
			}
			return m_parsedDateTime;
		}
	}

	internal SPCalendarType CurrentCalendarType => (SPCalendarType)RegionalSettings.CalendarType;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		DateTime currentDate = GroupBoardMobileUtility.GetCurrentDate();
		TextBoxControl.Text = SPMobileDateTimeCommon.FormatDateForEdit(currentDate, RegionalSettings, CurrentCalendarType);
		Controls.Add(TextBoxControl);
		Controls.Add(ValidatorControl);
	}
}
