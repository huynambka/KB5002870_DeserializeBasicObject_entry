using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002675 RID: 9845
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePostsDispFormNavigation : SPMobileDispFormNavigation
	{
		// Token: 0x17007304 RID: 29444
		// (get) Token: 0x06017D54 RID: 97620 RVA: 0x00907E28 File Offset: 0x00906028
		public override SPList List
		{
			get
			{
				if (this.PostId != -1)
				{
					return MoblogUtility.GetPostsList(this.MobileContext);
				}
				return base.List;
			}
		}

		// Token: 0x17007305 RID: 29445
		// (get) Token: 0x06017D55 RID: 97621 RVA: 0x00907E45 File Offset: 0x00906045
		protected override string PageFileName
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "disppost.aspx";
			}
		}

		// Token: 0x06017D56 RID: 97622 RVA: 0x00907E4C File Offset: 0x0090604C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string urlWithListId = SPMobileUtility.GetUrlWithListId(this.PageFileName, this.List);
			if (!string.IsNullOrEmpty(urlWithListId))
			{
				string urlKeyValue = SPMobileUtility.GetUrlKeyValue(this.Context, "PID");
				if (!string.IsNullOrEmpty(urlKeyValue))
				{
					return SPMobileUtility.AppendItemQueryString(urlWithListId, urlKeyValue);
				}
				if (this.ListItem != null)
				{
					return SPMobileUtility.AppendListItemId(urlWithListId, this.ListItem, this.SharePointContext);
				}
			}
			return base.GenerateUrl();
		}

		// Token: 0x17007306 RID: 29446
		// (get) Token: 0x06017D57 RID: 97623 RVA: 0x00907EB8 File Offset: 0x009060B8
		// (set) Token: 0x06017D58 RID: 97624 RVA: 0x00907F14 File Offset: 0x00906114
		public override string Text
		{
			get
			{
				if (this.PostId != -1)
				{
					return base.Text;
				}
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string text = "Title";
				bool flag = SPMobileUtility.IsValidField(this.Item, text);
				if (flag)
				{
					return Convert.ToString(this.Item[text], invariantCulture);
				}
				return SPResource.GetString("NoTitle", new object[0]);
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x17007307 RID: 29447
		// (get) Token: 0x06017D59 RID: 97625 RVA: 0x00907F20 File Offset: 0x00906120
		protected override bool DisplayNavigation
		{
			get
			{
				if (this.PostId == -1)
				{
					return base.DisplayNavigation;
				}
				SPListItem itemByIdSelectedFields = this.List.GetItemByIdSelectedFields(this.PostId, new string[] { "PermMask" });
				return this.AllowView(itemByIdSelectedFields);
			}
		}

		// Token: 0x17007308 RID: 29448
		// (get) Token: 0x06017D5A RID: 97626 RVA: 0x00907F66 File Offset: 0x00906166
		private int PostId
		{
			get
			{
				if (this.m_postId == null)
				{
					this.m_postId = new int?(MoblogUtility.GetPostId());
				}
				return this.m_postId.Value;
			}
		}

		// Token: 0x0400F320 RID: 62240
		private int? m_postId;
	}
}
