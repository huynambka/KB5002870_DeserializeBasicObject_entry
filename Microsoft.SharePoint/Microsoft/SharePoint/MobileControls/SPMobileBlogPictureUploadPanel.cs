using System;
using System.Security.Permissions;
using System.Web;
using System.Web.Mobile;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002695 RID: 9877
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileBlogPictureUploadPanel : SPMobileComponent
	{
		// Token: 0x17007344 RID: 29508
		// (get) Token: 0x06017DE4 RID: 97764 RVA: 0x00909891 File Offset: 0x00907A91
		// (set) Token: 0x06017DE5 RID: 97765 RVA: 0x00909899 File Offset: 0x00907A99
		public string ErrorMessage { get; set; }

		// Token: 0x06017DE6 RID: 97766 RVA: 0x009098A4 File Offset: 0x00907AA4
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			SPMobileLabel spmobileLabel = new SPMobileLabel();
			spmobileLabel.Text = SPResource.GetString("MoblogPhotoLabel", new object[0]);
			spmobileLabel.Font.Bold = BooleanOption.True;
			SPMobileFileUploadBrowser spmobileFileUploadBrowser = new SPMobileFileUploadBrowser();
			spmobileFileUploadBrowser.UploadFileValidator.AllowEmptyFilePath = true;
			spmobileFileUploadBrowser.UploadFileValidator.ErrorMessage = this.ErrorMessage;
			this.Controls.Add(spmobileLabel);
			this.Controls.Add(spmobileFileUploadBrowser);
		}

		// Token: 0x17007345 RID: 29509
		// (get) Token: 0x06017DE7 RID: 97767 RVA: 0x00909914 File Offset: 0x00907B14
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				MobileCapabilities mobileCapabilities = this.Context.Request.Browser as MobileCapabilities;
				if (mobileCapabilities != null)
				{
					return SPMobileUtility.IsFileUploadSupported(mobileCapabilities);
				}
				return base.Visible;
			}
		}
	}
}
