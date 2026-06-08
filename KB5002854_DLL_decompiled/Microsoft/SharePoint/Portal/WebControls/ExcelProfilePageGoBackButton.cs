using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ExcelProfilePageGoBackButton : Control
{
	protected override void OnPreRender(EventArgs e)
	{
		//IL_0117: Expected O, but got Unknown
		HyperLink hyperLink = new HyperLink();
		hyperLink.CssClass = "ms-lsmin ms-vb";
		if (string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(Page.Request, "ListId")))
		{
			hyperLink.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2448));
			hyperLink.NavigateUrl = "/";
		}
		else
		{
			try
			{
				Guid value = SPRequestParameterUtility.GetValue<Guid?>(Page.Request, "ListId").Value;
				SPWeb web = SPContext.Current.Web;
				SPList val = web.Lists[value];
				hyperLink.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2449), new object[1] { val.Title }));
				hyperLink.NavigateUrl = val.DefaultViewUrl;
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(897086307u, ULSCat.msoulscat_excelprofilepage_cs, ULSTraceLevel.High, "Failed to get the list with listId: {0}, exception {1}", SPRequestParameterUtility.GetValue<string>(Page.Request, "ListId"), ex.ToString());
			}
			catch (SPException ex2)
			{
				SPException ex3 = ex2;
				ULS.SendTraceTag(897086308u, ULSCat.msoulscat_excelprofilepage_cs, ULSTraceLevel.High, "Failed to get the list with listId: {0}, exception {1}", SPRequestParameterUtility.GetValue<string>(Page.Request, "ListId"), ((object)ex3).ToString());
			}
		}
		Controls.Add(hyperLink);
	}
}
