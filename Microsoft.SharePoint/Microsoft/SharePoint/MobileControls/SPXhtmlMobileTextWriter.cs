using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.Mobile;
using System.Web.UI.MobileControls.Adapters.XhtmlAdapters;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002654 RID: 9812
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPXhtmlMobileTextWriter : XhtmlMobileTextWriter
	{
		// Token: 0x06017CC1 RID: 97473 RVA: 0x009063BC File Offset: 0x009045BC
		public SPXhtmlMobileTextWriter(TextWriter writer, MobileCapabilities device)
			: base(writer, device)
		{
		}

		// Token: 0x06017CC2 RID: 97474 RVA: 0x009063C6 File Offset: 0x009045C6
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void WriteFullBeginTag(string tag)
		{
			if ("html xmlns=\"http://www.w3.org/1999/xhtml\"".Equals(tag, StringComparison.Ordinal))
			{
				tag += " dir=\"rtl\"";
			}
			base.WriteFullBeginTag(tag);
		}

		// Token: 0x0400F30A RID: 62218
		private const string htmlTagText = "html xmlns=\"http://www.w3.org/1999/xhtml\"";

		// Token: 0x0400F30B RID: 62219
		private const string dirAttribute = " dir=\"rtl\"";
	}
}
