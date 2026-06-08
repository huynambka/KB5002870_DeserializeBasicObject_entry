using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002255 RID: 8789
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPLocalizedImage : Image
	{
		// Token: 0x17006631 RID: 26161
		// (get) Token: 0x06015853 RID: 88147 RVA: 0x0084393C File Offset: 0x00841B3C
		// (set) Token: 0x06015854 RID: 88148 RVA: 0x00843953 File Offset: 0x00841B53
		public string ImageFileName
		{
			get
			{
				return this.ViewState["ImageFileName"] as string;
			}
			set
			{
				this.ViewState["ImageFileName"] = value;
			}
		}

		// Token: 0x06015855 RID: 88149 RVA: 0x00843968 File Offset: 0x00841B68
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.ImageFileName != null)
			{
				this.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(string.Format(CultureInfo.InvariantCulture, "/" + SPUtility.ContextLayoutsFolder + "/{0}/images/{1}", new object[]
				{
					Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture),
					this.ImageFileName
				}), false));
			}
		}
	}
}
