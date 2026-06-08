using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Applications.GroupBoard.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002696 RID: 9878
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileDateTimeInputValidator : global::System.Web.UI.MobileControls.CustomValidator
	{
		// Token: 0x06017DE9 RID: 97769 RVA: 0x00909950 File Offset: 0x00907B50
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			SPCalendarType calendarType = SPMobileDateTimeCommon.GetCalendarType(SPContext.Current);
			base.ErrorMessage = SPMobileDateTimeCommon.GetDateTimeOutOfRangeErrorMessage(calendarType);
			base.ServerValidate += this.ValidateDateTime;
		}

		// Token: 0x17007346 RID: 29510
		// (get) Token: 0x06017DEA RID: 97770 RVA: 0x0090998D File Offset: 0x00907B8D
		// (set) Token: 0x06017DEB RID: 97771 RVA: 0x00909995 File Offset: 0x00907B95
		internal SPMobileGroupBoardDateTimeInput InputControl { get; set; }

		// Token: 0x06017DEC RID: 97772 RVA: 0x009099A0 File Offset: 0x00907BA0
		private void ValidateDateTime(object sender, ServerValidateEventArgs e)
		{
			bool flag = false;
			if (this.InputControl != null)
			{
				if (this.InputControl.ParsedDateTime is DateTime)
				{
					SPContext context = SPContext.GetContext(this.Context);
					SPCalendarType calendarType = SPMobileDateTimeCommon.GetCalendarType(context);
					DateTime dateTime = Convert.ToDateTime(this.InputControl.ParsedDateTime, CultureInfo.InvariantCulture);
					flag = SPMobileDateTimeCommon.IsValidDate(dateTime, calendarType);
				}
				else
				{
					string text = this.InputControl.ParsedDateTime as string;
					if (text != null)
					{
						flag = !text.Equals("#VALUE!");
					}
				}
			}
			e.IsValid = flag;
		}
	}
}
