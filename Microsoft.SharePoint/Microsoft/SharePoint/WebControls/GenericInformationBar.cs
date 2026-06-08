using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002247 RID: 8775
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class GenericInformationBar : RepeatedControls
	{
		// Token: 0x0601581B RID: 88091 RVA: 0x00842E10 File Offset: 0x00841010
		public GenericInformationBar()
		{
			base.RenderIfEmpty = false;
			base.HeaderHtml = "";
			base.FooterHtml = "";
			base.BeforeControlHtml = "<table cellpadding='2' cellspacing='0' width='100%' class='ms-informationbar' style='margin-bottom: 5px;' border='0'><tr><td width='10' valign='center' style='padding: 4px'>" + ((SPUtility.ContextCompatibilityLevel >= 15) ? "<span style=\"height:16px;width:16px;position:relative;display:inline-block;overflow:hidden;\" class=\"s4-clust\"><img src=\"/_layouts/15/images/fgimg.png?rev=43\" alt=\"\" style=\"left:-0px !important;top:-270px !important;position:absolute;\"  /></span>" : "<span style=\"height:16px;width:16px;position:relative;display:inline-block;overflow:hidden;\" class=\"s4-clust\"><img src=\"/_layouts/images/fgimg.png\" alt=\"\" style=\"left:-0px !important;top:-334px !important;position:absolute;\"  /></span>") + "</td><td>";
			base.AfterControlHtml = "</td></tr></table>";
		}
	}
}
