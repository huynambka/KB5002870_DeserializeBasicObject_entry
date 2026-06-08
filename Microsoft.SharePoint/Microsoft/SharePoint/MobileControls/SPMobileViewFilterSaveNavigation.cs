using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200267F RID: 9855
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileViewFilterSaveNavigation : SPMobileButtonNavigation
	{
		// Token: 0x17007317 RID: 29463
		// (get) Token: 0x06017D7C RID: 97660 RVA: 0x00908674 File Offset: 0x00906874
		private string FilterFieldName
		{
			get
			{
				SPMobileFilterFieldSelectionControl spmobileFilterFieldSelectionControl = SPMobileUtility.FindControl(this.ViewFieldSelectorId, base.Form) as SPMobileFilterFieldSelectionControl;
				if (spmobileFilterFieldSelectionControl == null)
				{
					return string.Empty;
				}
				return spmobileFilterFieldSelectionControl.SelectedViewFieldName;
			}
		}

		// Token: 0x17007318 RID: 29464
		// (get) Token: 0x06017D7D RID: 97661 RVA: 0x009086A8 File Offset: 0x009068A8
		private string FilterFieldValue
		{
			get
			{
				TextBox textBox = SPMobileUtility.FindControl(this.ViewFilterValueInputId, base.Form) as TextBox;
				if (textBox == null)
				{
					return string.Empty;
				}
				return textBox.Text;
			}
		}

		// Token: 0x17007319 RID: 29465
		// (get) Token: 0x06017D7E RID: 97662 RVA: 0x009086DB File Offset: 0x009068DB
		// (set) Token: 0x06017D7F RID: 97663 RVA: 0x009086E3 File Offset: 0x009068E3
		public string ViewFieldSelectorId { get; set; }

		// Token: 0x1700731A RID: 29466
		// (get) Token: 0x06017D80 RID: 97664 RVA: 0x009086EC File Offset: 0x009068EC
		// (set) Token: 0x06017D81 RID: 97665 RVA: 0x009086F4 File Offset: 0x009068F4
		public string ViewFilterValueInputId { get; set; }

		// Token: 0x1700731B RID: 29467
		// (get) Token: 0x06017D82 RID: 97666 RVA: 0x00908700 File Offset: 0x00906900
		public override string RedirectUrl
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (string.IsNullOrEmpty(base.RedirectUrl) && this.View != null)
				{
					string text = SPMobileUtility.GetViewUrl(this.List, this.View, this.SharePointContext, this.MobileContext.CurrentFolder);
					if (!string.IsNullOrEmpty(this.FilterFieldName))
					{
						text = SPMobileUtility.AppendFilterFieldQueryString(text, this.FilterFieldName);
						text = SPMobileUtility.AppendFilterValueQueryString(text, this.FilterFieldValue);
					}
					SPMobilePageViewMode viewMode = SPMobileUtility.GetViewMode();
					if (viewMode != SPMobilePageViewMode.Simple)
					{
						text = SPMobileUtility.AppendViewModeQueryString(text, viewMode);
					}
					base.RedirectUrl = text;
				}
				return base.RedirectUrl;
			}
		}
	}
}
