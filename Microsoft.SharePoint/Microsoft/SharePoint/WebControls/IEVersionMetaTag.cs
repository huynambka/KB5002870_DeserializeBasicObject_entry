using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002252 RID: 8786
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class IEVersionMetaTag : SPControl
	{
		// Token: 0x1700662E RID: 26158
		// (get) Token: 0x06015845 RID: 88133 RVA: 0x00843652 File Offset: 0x00841852
		// (set) Token: 0x06015846 RID: 88134 RVA: 0x0084365A File Offset: 0x0084185A
		public string VersionName { get; set; }

		// Token: 0x06015847 RID: 88135 RVA: 0x00843663 File Offset: 0x00841863
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			if (string.IsNullOrEmpty(this.VersionName))
			{
				this.VersionName = "IE=8";
			}
			base.OnInit(e);
			this.Page.Items[typeof(IEVersionMetaTag)] = this;
		}

		// Token: 0x06015848 RID: 88136 RVA: 0x008436A0 File Offset: 0x008418A0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			using (SPControl.NewSPMonitoredScope("IEVersionMetaTag Control Render"))
			{
				string text = string.Format(CultureInfo.InvariantCulture, "<meta http-equiv=\"X-UA-Compatible\" content=\"{0}\"/>", new object[] { SPHttpUtility.HtmlEncode(this.VersionName) });
				writer.Write(text);
			}
		}

		// Token: 0x06015849 RID: 88137 RVA: 0x00843704 File Offset: 0x00841904
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public static IEVersionMetaTag GetCurrent(Page page)
		{
			if (page == null)
			{
				return null;
			}
			return page.Items[typeof(IEVersionMetaTag)] as IEVersionMetaTag;
		}

		// Token: 0x0400DE9E RID: 56990
		private const string IE8 = "IE=8";

		// Token: 0x0400DE9F RID: 56991
		private const string TagText = "<meta http-equiv=\"X-UA-Compatible\" content=\"{0}\"/>";
	}
}
