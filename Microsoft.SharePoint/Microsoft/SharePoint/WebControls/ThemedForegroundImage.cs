using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200242C RID: 9260
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ThemedForegroundImage : Image
	{
		// Token: 0x17006D48 RID: 27976
		// (get) Token: 0x06016C43 RID: 93251 RVA: 0x008B1058 File Offset: 0x008AF258
		// (set) Token: 0x06016C44 RID: 93252 RVA: 0x008B107C File Offset: 0x008AF27C
		public string ThemeKey
		{
			get
			{
				object obj = this.ViewState["ThemeKey"];
				return obj as string;
			}
			set
			{
				this.ViewState["ThemeKey"] = value;
			}
		}

		// Token: 0x17006D49 RID: 27977
		// (get) Token: 0x06016C45 RID: 93253 RVA: 0x008B108F File Offset: 0x008AF28F
		// (set) Token: 0x06016C46 RID: 93254 RVA: 0x008B1097 File Offset: 0x008AF297
		public override string ImageUrl
		{
			get
			{
				return base.ImageUrl;
			}
			set
			{
				this.m_imageUrlIsThemed = false;
				base.ImageUrl = value;
			}
		}

		// Token: 0x06016C47 RID: 93255 RVA: 0x008B10A7 File Offset: 0x008AF2A7
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (!this.m_imageUrlIsThemed)
			{
				base.ImageUrl = SPUtility.GetThemedImageUrl(base.ImageUrl, this.ThemeKey);
				this.m_imageUrlIsThemed = true;
			}
			base.Render(output);
		}

		// Token: 0x0400E8A6 RID: 59558
		private bool m_imageUrlIsThemed;
	}
}
