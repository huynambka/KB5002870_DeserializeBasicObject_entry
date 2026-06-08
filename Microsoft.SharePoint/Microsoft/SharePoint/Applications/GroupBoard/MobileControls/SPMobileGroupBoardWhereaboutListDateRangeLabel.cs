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

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x02003503 RID: 13571
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileGroupBoardWhereaboutListDateRangeLabel : SPMobileComponent
	{
		// Token: 0x1700A2C0 RID: 41664
		// (get) Token: 0x0601F9E1 RID: 129505 RVA: 0x00AF8514 File Offset: 0x00AF6714
		protected virtual DateTime StartDate
		{
			get
			{
				string text = "From";
				return GroupBoardMobileUtility.GetDateTimeFieldValue(this.Item, text);
			}
		}

		// Token: 0x1700A2C1 RID: 41665
		// (get) Token: 0x0601F9E2 RID: 129506 RVA: 0x00AF8534 File Offset: 0x00AF6734
		protected virtual DateTime EndDate
		{
			get
			{
				string text = "Until";
				return GroupBoardMobileUtility.GetDateTimeFieldValue(this.Item, text);
			}
		}

		// Token: 0x0601F9E3 RID: 129507 RVA: 0x00AF8554 File Offset: 0x00AF6754
		internal string GetDateTimeString(DateTime dt)
		{
			string text = string.Empty;
			if (dt != DateTime.MinValue && this.RegionalSettings != null)
			{
				if (dt.Date == DateTime.Today)
				{
					bool time = this.RegionalSettings.Time24;
					DateOptions dateOptions = GroupBoardUtility.CreateDateOptions(this.RegionalSettings);
					text = dateOptions.GetTimeStringFromPattern(dt, time);
				}
				else
				{
					int localeId = (int)this.RegionalSettings.LocaleId;
					CultureInfo cultureInfo = new CultureInfo(localeId);
					string shortDateFormatString = GroupBoardUtility.GetShortDateFormatString(this.RegionalSettings);
					text = dt.ToString(shortDateFormatString, cultureInfo);
				}
			}
			return text;
		}

		// Token: 0x0601F9E4 RID: 129508 RVA: 0x00AF85E0 File Offset: 0x00AF67E0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			string dateTimeString = this.GetDateTimeString(this.StartDate);
			string dateTimeString2 = this.GetDateTimeString(this.EndDate);
			if (string.IsNullOrEmpty(dateTimeString) && string.IsNullOrEmpty(dateTimeString2))
			{
				return;
			}
			this.Controls.Clear();
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string @string = SPResource.GetString("MobileSRSameDayScheduleFormat", new object[0]);
			this.LabelControl.Text = string.Format(invariantCulture, @string, new object[] { dateTimeString, dateTimeString2 });
			this.Controls.Add(this.LabelControl);
		}

		// Token: 0x1700A2C2 RID: 41666
		// (get) Token: 0x0601F9E5 RID: 129509 RVA: 0x00AF8671 File Offset: 0x00AF6871
		protected virtual Label LabelControl
		{
			get
			{
				if (this.m_Label == null)
				{
					this.m_Label = new Label();
					this.m_Label.BreakAfter = this.BreakAfter;
				}
				return this.m_Label;
			}
		}

		// Token: 0x04019E23 RID: 106019
		private Label m_Label;
	}
}
