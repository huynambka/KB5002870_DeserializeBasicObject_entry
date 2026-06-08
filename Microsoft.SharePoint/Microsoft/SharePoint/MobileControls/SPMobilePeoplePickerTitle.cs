using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200269E RID: 9886
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePeoplePickerTitle : MobileControl
	{
		// Token: 0x1700735A RID: 29530
		// (get) Token: 0x06017E11 RID: 97809 RVA: 0x0090A187 File Offset: 0x00908387
		internal Label PickerTitleLabel
		{
			get
			{
				if (this.m_pickerTitleLabel == null)
				{
					this.m_pickerTitleLabel = new Label();
					this.m_pickerTitleLabel.BreakAfter = this.BreakAfter;
				}
				return this.m_pickerTitleLabel;
			}
		}

		// Token: 0x06017E12 RID: 97810 RVA: 0x0090A1B4 File Offset: 0x009083B4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			SPMobilePeoplePickerForm spmobilePeoplePickerForm = base.Form as SPMobilePeoplePickerForm;
			if (spmobilePeoplePickerForm == null)
			{
				return;
			}
			string text = (spmobilePeoplePickerForm.PeopleOnly ? SPResource.GetString("MobilePeopleOnlyPickerTitle", new object[0]) : SPResource.GetString("MobilePeopleAndGroupPickerTitle", new object[0]));
			this.PickerTitleLabel.Text = text;
			this.Controls.Add(this.PickerTitleLabel);
		}

		// Token: 0x0400F33A RID: 62266
		private Label m_pickerTitleLabel;
	}
}
