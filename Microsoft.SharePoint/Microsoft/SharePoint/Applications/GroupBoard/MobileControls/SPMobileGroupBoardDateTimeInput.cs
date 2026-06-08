using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x020034EC RID: 13548
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileGroupBoardDateTimeInput : SPMobileComponent
	{
		// Token: 0x0601F976 RID: 129398 RVA: 0x00AF725C File Offset: 0x00AF545C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			DateTime currentDate = GroupBoardMobileUtility.GetCurrentDate();
			this.TextBoxControl.Text = SPMobileDateTimeCommon.FormatDateForEdit(currentDate, this.RegionalSettings, this.CurrentCalendarType);
			this.Controls.Add(this.TextBoxControl);
			this.Controls.Add(this.ValidatorControl);
		}

		// Token: 0x1700A28B RID: 41611
		// (get) Token: 0x0601F977 RID: 129399 RVA: 0x00AF72BC File Offset: 0x00AF54BC
		public SPMobileTextBox TextBoxControl
		{
			get
			{
				if (this.m_textBox == null)
				{
					int num = 8;
					this.m_textBox = new SPMobileTextBox
					{
						Numeric = true,
						Size = num,
						MaxLength = num,
						ID = this.ID + "__TextBox",
						BreakAfter = this.BreakAfter
					};
				}
				return this.m_textBox;
			}
		}

		// Token: 0x1700A28C RID: 41612
		// (get) Token: 0x0601F978 RID: 129400 RVA: 0x00AF7320 File Offset: 0x00AF5520
		protected SPMobileDateTimeInputValidator ValidatorControl
		{
			get
			{
				if (this.m_validatorControl == null)
				{
					this.m_validatorControl = new SPMobileDateTimeInputValidator
					{
						ControlToValidate = this.TextBoxControl.ID,
						InputControl = this,
						BreakAfter = this.BreakAfter
					};
				}
				return this.m_validatorControl;
			}
		}

		// Token: 0x1700A28D RID: 41613
		// (get) Token: 0x0601F979 RID: 129401 RVA: 0x00AF736C File Offset: 0x00AF556C
		internal object ParsedDateTime
		{
			get
			{
				if (this.m_parsedDateTime == null && !string.IsNullOrEmpty(this.TextBoxControl.Text))
				{
					this.m_parsedDateTime = SPMobileDateTimeCommon.ParseNumbers(this.TextBoxControl.Text, (int)this.RegionalSettings.LocaleId, this.CurrentCalendarType);
				}
				return this.m_parsedDateTime;
			}
		}

		// Token: 0x1700A28E RID: 41614
		// (get) Token: 0x0601F97A RID: 129402 RVA: 0x00AF73C0 File Offset: 0x00AF55C0
		internal SPCalendarType CurrentCalendarType
		{
			get
			{
				return (SPCalendarType)this.RegionalSettings.CalendarType;
			}
		}

		// Token: 0x04019E0B RID: 105995
		private SPMobileTextBox m_textBox;

		// Token: 0x04019E0C RID: 105996
		private SPMobileDateTimeInputValidator m_validatorControl;

		// Token: 0x04019E0D RID: 105997
		private object m_parsedDateTime;
	}
}
