using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D47 RID: 3399
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ApplicationPageLink : HyperLink
	{
		// Token: 0x17002BC4 RID: 11204
		// (get) Token: 0x06009202 RID: 37378 RVA: 0x003EF198 File Offset: 0x003ED398
		// (set) Token: 0x06009203 RID: 37379 RVA: 0x003EF1C5 File Offset: 0x003ED3C5
		public string ApplicationPageFileName
		{
			get
			{
				string text = this.ViewState["ApplicationPageFileName"] as string;
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["ApplicationPageFileName"] = value;
			}
		}

		// Token: 0x17002BC5 RID: 11205
		// (get) Token: 0x06009204 RID: 37380 RVA: 0x003EF1D8 File Offset: 0x003ED3D8
		// (set) Token: 0x06009205 RID: 37381 RVA: 0x003EF201 File Offset: 0x003ED401
		public bool AppendCurrentPageUrl
		{
			get
			{
				object obj = this.ViewState["AppendCurrentPageUrl"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["AppendCurrentPageUrl"] = value;
			}
		}

		// Token: 0x06009206 RID: 37382 RVA: 0x003EF21C File Offset: 0x003ED41C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (this.ApplicationPageFileName.Length > 0)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
				string text = string.Concat(new string[]
				{
					contextWeb.Url,
					"/",
					SPUtility.ContextLayoutsFolder,
					"/",
					this.ApplicationPageFileName
				});
				if (this.AppendCurrentPageUrl && (base.Site == null || !base.Site.DesignMode))
				{
					text = text + "?" + SPHttpUtility.UrlKeyValueEncode("Source", this.Page.Request.RawUrl);
				}
				base.NavigateUrl = SPHttpUtility.UrlPathEncode(text, false, false);
			}
			base.Render(output);
		}
	}
}
