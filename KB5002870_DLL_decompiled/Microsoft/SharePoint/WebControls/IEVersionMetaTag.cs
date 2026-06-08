using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class IEVersionMetaTag : SPControl
{
	private const string IE8 = "IE=8";

	private const string TagText = "<meta http-equiv=\"X-UA-Compatible\" content=\"{0}\"/>";

	public string VersionName { get; set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		if (string.IsNullOrEmpty(VersionName))
		{
			VersionName = "IE=8";
		}
		base.OnInit(e);
		Page.Items[typeof(IEVersionMetaTag)] = this;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		using (SPControl.NewSPMonitoredScope("IEVersionMetaTag Control Render"))
		{
			string value = string.Format(CultureInfo.InvariantCulture, "<meta http-equiv=\"X-UA-Compatible\" content=\"{0}\"/>", new object[1] { SPHttpUtility.HtmlEncode(VersionName) });
			writer.Write(value);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public static IEVersionMetaTag GetCurrent(Page page)
	{
		if (page == null)
		{
			return null;
		}
		return page.Items[typeof(IEVersionMetaTag)] as IEVersionMetaTag;
	}
}
