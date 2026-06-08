using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026A3 RID: 9891
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileSelectPeoplePickerFormButton : SPMobileButtonNavigation
	{
		// Token: 0x1700736D RID: 29549
		// (get) Token: 0x06017E31 RID: 97841 RVA: 0x0090A96B File Offset: 0x00908B6B
		// (set) Token: 0x06017E32 RID: 97842 RVA: 0x0090A973 File Offset: 0x00908B73
		public string TargetControlId { get; set; }

		// Token: 0x1700736E RID: 29550
		// (get) Token: 0x06017E33 RID: 97843 RVA: 0x0090A97C File Offset: 0x00908B7C
		// (set) Token: 0x06017E34 RID: 97844 RVA: 0x0090A984 File Offset: 0x00908B84
		public bool IsPeopleOnly { get; set; }

		// Token: 0x1700736F RID: 29551
		// (get) Token: 0x06017E35 RID: 97845 RVA: 0x0090A98D File Offset: 0x00908B8D
		// (set) Token: 0x06017E36 RID: 97846 RVA: 0x0090A995 File Offset: 0x00908B95
		public int SelectionGroup { get; set; }

		// Token: 0x17007370 RID: 29552
		// (get) Token: 0x06017E37 RID: 97847 RVA: 0x0090A9A0 File Offset: 0x00908BA0
		protected override bool DisplayNavigation
		{
			get
			{
				if (this.Web == null)
				{
					ULS.SendTraceTag(926430058U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobilePeoplePickerFormButton: {0} is null.", new object[] { this.Web });
					throw new SPException(SPResource.GetString("NoWebException", new object[0]));
				}
				SPIisSettings iisSettings = SPMobileUtility.GetIisSettings(this.Context);
				return this.Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo) && iisSettings != null && !iisSettings.UseClaimsAuthentication;
			}
		}

		// Token: 0x06017E38 RID: 97848 RVA: 0x0090AA1F File Offset: 0x00908C1F
		protected override void OnClick(object sender, EventArgs e)
		{
			this.RemovePickedUpUserFromHiddenVariable();
			this.SavePickerParametersToHiddenVariable();
			if (this.PeoplePickerForm != null)
			{
				base.MobilePage.ActiveForm = this.PeoplePickerForm;
			}
		}

		// Token: 0x06017E39 RID: 97849 RVA: 0x0090AA46 File Offset: 0x00908C46
		private void RemovePickedUpUserFromHiddenVariable()
		{
			base.MobilePage.HiddenVariables.Remove("PickedUpUserValue");
		}

		// Token: 0x06017E3A RID: 97850 RVA: 0x0090AA60 File Offset: 0x00908C60
		private void SavePickerParametersToHiddenVariable()
		{
			string text = "IsPeopleOnlyField";
			string text2 = (this.IsPeopleOnly ? "1" : "0");
			base.MobilePage.HiddenVariables[text] = text2;
			string text3 = "TargetControlId";
			base.MobilePage.HiddenVariables[text3] = this.TargetControlId;
			string text4 = "SelectionGroup";
			string text5 = this.SelectionGroup.ToString(CultureInfo.InvariantCulture);
			base.MobilePage.HiddenVariables[text4] = text5;
		}

		// Token: 0x17007371 RID: 29553
		// (get) Token: 0x06017E3B RID: 97851 RVA: 0x0090AAE8 File Offset: 0x00908CE8
		private SPMobilePeoplePickerForm PeoplePickerForm
		{
			get
			{
				if (base.MobilePage.Forms != null && base.MobilePage.Forms.Count > 0)
				{
					foreach (object obj in base.MobilePage.Forms)
					{
						Form form = (Form)obj;
						if (form != null)
						{
							SPMobilePeoplePickerForm spmobilePeoplePickerForm = form as SPMobilePeoplePickerForm;
							if (spmobilePeoplePickerForm != null && spmobilePeoplePickerForm.ID == "__Mobile_PeoplePickerForm")
							{
								return spmobilePeoplePickerForm;
							}
						}
					}
				}
				return null;
			}
		}
	}
}
