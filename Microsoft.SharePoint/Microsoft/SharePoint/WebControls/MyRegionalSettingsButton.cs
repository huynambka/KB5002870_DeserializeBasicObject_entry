using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200234A RID: 9034
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MyRegionalSettingsButton : FormButton
	{
		// Token: 0x0601625B RID: 90715 RVA: 0x0087A1C4 File Offset: 0x008783C4
		private bool GetMyRegionalSettingsPageUri(out string userSettingsUri)
		{
			Uri uri;
			if (!SPUtility.TryGetLanguageAndRegionSettingsEditorUrl(base.Web.CurrentUser, base.Web, this.RedirectUrl, out uri))
			{
				userSettingsUri = string.Empty;
				return false;
			}
			userSettingsUri = uri.ToString();
			return true;
		}

		// Token: 0x170069A4 RID: 27044
		// (get) Token: 0x0601625C RID: 90716 RVA: 0x0087A203 File Offset: 0x00878403
		public override string ButtonID
		{
			get
			{
				if (base.ButtonID == null)
				{
					return "diidIOMyRegionalSettings";
				}
				return base.ButtonID;
			}
		}

		// Token: 0x0601625D RID: 90717 RVA: 0x0087A21C File Offset: 0x0087841C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			if (base.Web.CurrentUser == null || base.Web.CurrentUser.ID != base.ItemId || !base.Web.DoesUserHavePermissions(SPBasePermissions.EditMyUserInfo))
			{
				this.Visible = false;
			}
			if (base.Web.IsRootWeb && base.Web.Site.WebApplication.Sites["/"] != null && base.Web.Site.WebApplication.Sites["/"].SiteId == base.Web.Site.SiteId && base.Web.Site.WebApplication is SPAdministrationWebApplication)
			{
				this.Visible = false;
			}
			base.OnLoad(e);
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					if (SPUtility.ContextCompatibilityLevel >= 15)
					{
						base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextMyRegionalSettings_15", new object[0]));
					}
					else
					{
						base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextMyRegionalSettings", new object[0]));
					}
				}
				if (string.IsNullOrEmpty(this.AccessKey))
				{
					this.AccessKey = SPResource.GetString("ButtonTextMyRegionalSettingsAK", new object[0]);
				}
				if (string.IsNullOrEmpty(base.OnClientClick) && base.List != null)
				{
					string text;
					if (!this.GetMyRegionalSettingsPageUri(out text))
					{
						this.Visible = false;
						return;
					}
					base.NavigateUrl = text;
				}
			}
		}
	}
}
