using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002632 RID: 9778
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileFormDigest : FormDigest
	{
		// Token: 0x170072A2 RID: 29346
		// (get) Token: 0x06017C45 RID: 97349 RVA: 0x00904936 File Offset: 0x00902B36
		internal string FormDigestName
		{
			get
			{
				return "__REQUESTDIGEST";
			}
		}

		// Token: 0x170072A3 RID: 29347
		// (get) Token: 0x06017C46 RID: 97350 RVA: 0x00904940 File Offset: 0x00902B40
		// (set) Token: 0x06017C47 RID: 97351 RVA: 0x00904974 File Offset: 0x00902B74
		internal string FormDigest
		{
			get
			{
				object obj = ((MobilePage)this.Page).HiddenVariables[this.FormDigestName];
				return Convert.ToString(obj, CultureInfo.InvariantCulture);
			}
			set
			{
				((MobilePage)this.Page).HiddenVariables[this.FormDigestName] = value;
			}
		}

		// Token: 0x06017C48 RID: 97352 RVA: 0x00904992 File Offset: 0x00902B92
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			Microsoft.SharePoint.WebControls.FormDigest.DisableOutputCachingForRequest(this.Context);
			this.FormDigest = base.DigestValue;
		}

		// Token: 0x06017C49 RID: 97353 RVA: 0x009049AB File Offset: 0x00902BAB
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
		}
	}
}
