using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.Mobile;
using System.Web.UI.MobileControls.Adapters;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002652 RID: 9810
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPHtmlMobileTextWriter : HtmlMobileTextWriter
	{
		// Token: 0x06017CBD RID: 97469 RVA: 0x00906332 File Offset: 0x00904532
		public SPHtmlMobileTextWriter(TextWriter writer, MobileCapabilities device)
			: base(writer, device)
		{
		}

		// Token: 0x06017CBE RID: 97470 RVA: 0x0090633C File Offset: 0x0090453C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void WriteFullBeginTag(string tag)
		{
			if ("html".Equals(tag, StringComparison.Ordinal))
			{
				tag += " dir=\"rtl\"";
			}
			base.WriteFullBeginTag(tag);
		}

		// Token: 0x0400F308 RID: 62216
		private const string htmlTagText = "html";

		// Token: 0x0400F309 RID: 62217
		private const string dirAttribute = " dir=\"rtl\"";
	}
}
