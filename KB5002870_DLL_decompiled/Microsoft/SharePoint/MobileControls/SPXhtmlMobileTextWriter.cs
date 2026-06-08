using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.Mobile;
using System.Web.UI.MobileControls.Adapters.XhtmlAdapters;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPXhtmlMobileTextWriter : XhtmlMobileTextWriter
{
	private const string htmlTagText = "html xmlns=\"http://www.w3.org/1999/xhtml\"";

	private const string dirAttribute = " dir=\"rtl\"";

	public SPXhtmlMobileTextWriter(TextWriter writer, MobileCapabilities device)
		: base(writer, device)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void WriteFullBeginTag(string tag)
	{
		if ("html xmlns=\"http://www.w3.org/1999/xhtml\"".Equals(tag, StringComparison.Ordinal))
		{
			tag += " dir=\"rtl\"";
		}
		base.WriteFullBeginTag(tag);
	}
}
