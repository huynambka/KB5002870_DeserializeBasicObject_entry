using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002376 RID: 9078
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class WikiEditItemButton : EditItemButton
	{
		// Token: 0x0601632C RID: 90924 RVA: 0x008821DC File Offset: 0x008803DC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (!(this.Page is WikiEditPage))
			{
				SPContext spcontext = SPContext.Current;
				if (spcontext.ContextPageInfo != null && !spcontext.ContextPageInfo.GhostedPage && base.ListItem.ParentList.BaseType == SPBaseType.DocumentLibrary)
				{
					string text = null;
					SPListItem listItem = base.ListItem;
					if (listItem.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems))
					{
						text = Utility.MakeLayoutsServerRelative("reghost.aspx");
						text = text + "?Url=" + SPHttpUtility.UrlKeyValueEncode(SPResourcePath.GetDecodedUrlOrDefault(listItem.File.ServerRelativePath));
						text = text + "&Source=" + SPHttpUtility.UrlPathEncode(listItem.File.ServerRelativeUrl, false);
						text = SPHttpUtility.UrlPathEncode(text, false);
					}
					string text2 = WikiEditPage.BuildRevertContentStreamStatusScript(text);
					SPPageContentManager.RegisterStartupScript(this, typeof(WikiEditItemButton), "customizedPageWarning", text2);
				}
			}
		}

		// Token: 0x170069F0 RID: 27120
		// (get) Token: 0x0601632D RID: 90925 RVA: 0x008822B8 File Offset: 0x008804B8
		// (set) Token: 0x0601632E RID: 90926 RVA: 0x008822E4 File Offset: 0x008804E4
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.List != null && base.ListItem != null && !base.ItemContext.FormContext.IsFolder && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x170069F1 RID: 27121
		// (get) Token: 0x0601632F RID: 90927 RVA: 0x008822ED File Offset: 0x008804ED
		public override string RedirectUrl
		{
			get
			{
				return string.Empty;
			}
		}
	}
}
