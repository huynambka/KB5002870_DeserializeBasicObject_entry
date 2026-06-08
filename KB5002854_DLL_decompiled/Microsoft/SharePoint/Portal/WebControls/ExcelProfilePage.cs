using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Excel.WebUI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ExcelProfilePage : WebPartPage
{
	protected ExcelWebRenderer excelWebRenderer;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0159: Expected O, but got Unknown
		try
		{
			Guid? value = SPRequestParameterUtility.GetValue<Guid?>(((Control)(object)this).Page.Request, "ListId");
			int? value2 = SPRequestParameterUtility.GetValue<int?>(((Control)(object)this).Page.Request, "ID");
			if (value.HasValue && value2.HasValue)
			{
				SPWeb web = SPContext.Current.Web;
				if (excelWebRenderer != null)
				{
					excelWebRenderer.WorkbookUri = web.Url + "/" + web.Lists[value.Value].GetItemById(value2.Value).Url;
				}
			}
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(897086265u, ULSCat.msoulscat_excelprofilepage_cs, ULSTraceLevel.High, "Failed to convert the listid to guid or ID to a number.  ListId: {0}, ID: {1}, exception {2}", SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "ListId"), SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "ID"), ex.ToString());
		}
		catch (ArgumentException ex2)
		{
			ULS.SendTraceTag(897086305u, ULSCat.msoulscat_excelprofilepage_cs, ULSTraceLevel.High, "Failed to get the list item.  ListId: {0}, ID: {1}, exception {2}", SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "ListId"), SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "ID"), ex2.ToString());
		}
		catch (SPException ex3)
		{
			SPException ex4 = ex3;
			ULS.SendTraceTag(897086306u, ULSCat.msoulscat_excelprofilepage_cs, ULSTraceLevel.High, "Failed to get the list item.  ListId: {0}, ID: {1}, exception {2}", SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "ListId"), SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "ID"), ((object)ex4).ToString());
		}
		((Control)this).OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		((WebPartPage)this).OnPreRender(e);
	}
}
