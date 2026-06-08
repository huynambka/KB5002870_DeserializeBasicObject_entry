using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.InformationPolicy.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ExportPolicy : LayoutsPageBase
{
	protected override bool RequireSiteAdministrator => true;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		SPSite site = contextWeb.Site;
		string id = ((Page)this).Request.QueryString["id"];
		PolicyCatalog policyCatalog = new PolicyCatalog(site);
		Policy policy = policyCatalog.PolicyList[id];
		if (((Page)this).IsPostBack)
		{
			((Page)this).Response.ContentType = "TEXT/XML";
			string value = "Attachment; Filename=\"" + SPHttpUtility.UrlEncodeFilenameForHttpHeader(policy.Name) + ".xml\"";
			((Page)this).Response.AppendHeader("Content-Disposition", value);
			((Page)this).Response.Write(policy.Export().OuterXml);
			((Page)this).Response.End();
		}
	}
}
