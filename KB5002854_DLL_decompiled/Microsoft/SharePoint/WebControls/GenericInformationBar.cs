using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class GenericInformationBar : RepeatedControls
{
	public GenericInformationBar()
	{
		base.RenderIfEmpty = false;
		base.HeaderHtml = "";
		base.FooterHtml = "";
		base.BeforeControlHtml = "<table cellpadding='2' cellspacing='0' width='100%' class='ms-informationbar' style='margin-bottom: 5px;' border='0'><tr><td width='10' valign='center' style='padding: 4px'>" + ((SPUtility.ContextCompatibilityLevel >= 15) ? "<span style=\"height:16px;width:16px;position:relative;display:inline-block;overflow:hidden;\" class=\"s4-clust\"><img src=\"/_layouts/15/images/fgimg.png?rev=43\" alt=\"\" style=\"left:-0px !important;top:-270px !important;position:absolute;\"  /></span>" : "<span style=\"height:16px;width:16px;position:relative;display:inline-block;overflow:hidden;\" class=\"s4-clust\"><img src=\"/_layouts/images/fgimg.png\" alt=\"\" style=\"left:-0px !important;top:-334px !important;position:absolute;\"  /></span>") + "</td><td>";
		base.AfterControlHtml = "</td></tr></table>";
	}
}
