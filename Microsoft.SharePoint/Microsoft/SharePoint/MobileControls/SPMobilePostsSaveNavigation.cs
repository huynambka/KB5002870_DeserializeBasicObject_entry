using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002677 RID: 9847
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobilePostsSaveNavigation : SPMobileSaveNavigation
	{
		// Token: 0x1700730A RID: 29450
		// (get) Token: 0x06017D5E RID: 97630 RVA: 0x00908028 File Offset: 0x00906228
		public override string RedirectUrl
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				string text = "bloghome.aspx";
				return SPMobileUtility.GetPageUrl(text, this.Web);
			}
		}

		// Token: 0x06017D5F RID: 97631 RVA: 0x00908048 File Offset: 0x00906248
		public override bool TrySaveItem()
		{
			bool flag = false;
			SPFile spfile = null;
			SPMobileFileUploadBrowser spmobileFileUploadBrowser = SPMobileUtility.FindControl("__Mobile_FileUpload", base.Form) as SPMobileFileUploadBrowser;
			if (spmobileFileUploadBrowser != null && !string.IsNullOrEmpty(spmobileFileUploadBrowser.InputFileControl.Value))
			{
				HtmlInputFile inputFileControl = spmobileFileUploadBrowser.InputFileControl;
				spfile = SPMobileUtility.UploadFile(this.Web, this.PictureFolderServerRelativeUrl, inputFileControl);
				if (spfile != null)
				{
					flag = true;
				}
			}
			uint num = 0U;
			foreach (object obj in this.FieldControlCollection)
			{
				SPMobileBaseFieldControl spmobileBaseFieldControl = (SPMobileBaseFieldControl)obj;
				num += 1U;
				if (this.ListItem != null && !spmobileBaseFieldControl.ReadOnly)
				{
					object obj2 = spmobileBaseFieldControl.PostValue;
					if (SPUtilityInternal.StsCompareStrings(spmobileBaseFieldControl.ID, "Body") && flag)
					{
						string text = SPMobileUtility.GenerateInternalUrl(spfile.ServerRelativeUrl);
						string text2 = Convert.ToString(spmobileBaseFieldControl.Value, CultureInfo.InvariantCulture);
						text2 += "<br />";
						text2 += SPResource.GetString("MoblogPhotoLabel", new object[0]);
						string text3 = text2;
						text2 = string.Concat(new string[] { text3, "<a href=\"", text, "\">", spfile.Name, "</a>" });
						obj2 = text2;
					}
					this.ListItem[spmobileBaseFieldControl.ID] = obj2;
				}
			}
			this.ListItem.Update();
			return true;
		}

		// Token: 0x1700730B RID: 29451
		// (get) Token: 0x06017D60 RID: 97632 RVA: 0x009081F8 File Offset: 0x009063F8
		private string PictureFolderServerRelativeUrl
		{
			get
			{
				if (this.m_folderUrl == null)
				{
					string text = null;
					foreach (object obj in SPContext.Current.Web.Lists)
					{
						SPList splist = (SPList)obj;
						if (splist.BaseTemplate == SPListTemplateType.PictureLibrary)
						{
							text = splist.RootFolderUrl;
							break;
						}
					}
					if (!string.IsNullOrEmpty(text))
					{
						this.m_folderUrl = text;
					}
				}
				return this.m_folderUrl;
			}
		}

		// Token: 0x0400F321 RID: 62241
		private string m_folderUrl;
	}
}
