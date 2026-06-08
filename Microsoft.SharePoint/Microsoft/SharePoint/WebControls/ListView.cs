using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022E5 RID: 8933
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ListView : WebControl
	{
		// Token: 0x1700684C RID: 26700
		// (get) Token: 0x06015E40 RID: 89664 RVA: 0x00861BAC File Offset: 0x0085FDAC
		// (set) Token: 0x06015E41 RID: 89665 RVA: 0x00861BD9 File Offset: 0x0085FDD9
		public string ViewId
		{
			get
			{
				string text = this.ViewState["ViewId"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ViewId"] = value;
			}
		}

		// Token: 0x1700684D RID: 26701
		// (get) Token: 0x06015E42 RID: 89666 RVA: 0x00861BEC File Offset: 0x0085FDEC
		// (set) Token: 0x06015E43 RID: 89667 RVA: 0x00861C19 File Offset: 0x0085FE19
		public string ListId
		{
			get
			{
				string text = this.ViewState["ListId"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ListId"] = value;
			}
		}

		// Token: 0x1700684E RID: 26702
		// (get) Token: 0x06015E44 RID: 89668 RVA: 0x00861C2C File Offset: 0x0085FE2C
		public SPList List
		{
			get
			{
				if (this.m_list == null)
				{
					SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
					if (this.ListId == "UserInfo")
					{
						this.m_list = contextWeb.SiteUserInfoList;
					}
					else
					{
						this.m_list = contextWeb.Lists.GetList(new Guid(this.ListId), true);
					}
				}
				return this.m_list;
			}
		}

		// Token: 0x06015E45 RID: 89669 RVA: 0x00861C90 File Offset: 0x0085FE90
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (!string.IsNullOrEmpty(this.ViewId))
			{
				try
				{
					Guid guid = new Guid(this.ViewId);
					this.m_view = this.List.Views[guid];
				}
				catch (ArgumentOutOfRangeException)
				{
				}
				catch (FormatException)
				{
				}
			}
			if (this.m_view == null)
			{
				this.m_view = this.List.DefaultView;
			}
		}

		// Token: 0x06015E46 RID: 89670 RVA: 0x00861D14 File Offset: 0x0085FF14
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (this.Visible)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
				if (contextWeb != null && contextWeb.Request != null)
				{
					contextWeb.Request.SetVar(contextWeb.Url, "MasterVersion", contextWeb.UIVersion.ToString(CultureInfo.InvariantCulture));
				}
				this.m_viewHtml = this.List.RenderAsHtml(null, this.m_view);
			}
		}

		// Token: 0x06015E47 RID: 89671 RVA: 0x00861D81 File Offset: 0x0085FF81
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			writer.Write(this.m_viewHtml);
		}

		// Token: 0x0400E0B6 RID: 57526
		private SPView m_view;

		// Token: 0x0400E0B7 RID: 57527
		private SPList m_list;

		// Token: 0x0400E0B8 RID: 57528
		private string m_viewHtml = string.Empty;
	}
}
