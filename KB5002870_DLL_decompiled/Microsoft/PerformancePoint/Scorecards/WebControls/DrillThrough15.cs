using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.UI;
using Microsoft.PerformancePoint.Scorecards.Script;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class DrillThrough15 : LayoutsPageBase
{
	private bool exportToExcel;

	private RepositoryLocation reportLocation = new RepositoryLocation();

	private string tupleXml = string.Empty;

	private string resultTableIndex = string.Empty;

	private string page = "1";

	private string isScorecard = "false";

	private string isAccessibleMode;

	public readonly string RequestContextDrillThroughPage = ServerUrl.DrillThroughPage;

	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
		page = ((Page)this).Request.Form["page"];
		if (!page.Equals("Excel"))
		{
			((Page)this).Master.EnableTheming = true;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		CssRegistration.Register("ppsDashboard.css");
		CssRegistration.Register("Themable/PerformancePoint.css");
	}

	protected override void OnLoadComplete(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoadComplete(e);
		if (((Page)this).Request.Form == null || ((Page)this).Request.Form.Count == 0)
		{
			return;
		}
		foreach (string key in ((Page)this).Request.Form.Keys)
		{
			switch (key)
			{
			case "reportId":
			{
				string text2 = ((Page)this).Request.Form[key];
				reportLocation = RepositoryLocation.CreateFromUriString(text2);
				break;
			}
			case "tuple":
				tupleXml = ((Page)this).Request.Form[key];
				break;
			case "resultTableIndex":
				resultTableIndex = ((Page)this).Request.Form[key];
				break;
			case "page":
				page = ((Page)this).Request.Form[key];
				break;
			case "isScorecard":
				isScorecard = ((Page)this).Request.Form[key];
				break;
			case "accessMode":
				isAccessibleMode = ((Page)this).Request.Form[key];
				break;
			}
		}
		if (page.Equals("Excel"))
		{
			exportToExcel = true;
		}
		if (RepositoryLocation.IsNullOrEmpty(reportLocation) || string.IsNullOrEmpty(tupleXml))
		{
			return;
		}
		Control control = ((((Page)this).Master != null) ? ((Page)this).Master.FindControl("PlaceHolderMain") : null);
		if (control != null)
		{
			PlaceholderHider.HideSuperfluousPlaceholders(control.Controls, new List<string> { "PlaceHolderMain", "PlaceHolderAdditionalPageHead", "PlaceHolderPageTitle" });
		}
		if (!exportToExcel && control == null)
		{
			return;
		}
		string text3 = default(string);
		byte[] array = default(byte[]);
		string text4 = default(string);
		string drillThroughPreview = BIMonitoringServiceApplicationProxy.Default.GetDrillThroughPreview(reportLocation, isScorecard, page, tupleXml, resultTableIndex, isAccessibleMode, ref text3, ref array, ref text4);
		InternalHelper.AddScript(((Control)(object)this).Page, "Microsoft.PerformancePoint.Scorecards.Script.Resources.ScriptResources.js", typeof(ScriptDependency).Assembly.FullName);
		ServerConnectionManager.RegisterScriptDescriptor(new ClientWebPart.PartScriptControlDescriptor("PPSMA.ClientWebPart", ((Control)(object)this).ClientID));
		if (exportToExcel && array != null && !string.IsNullOrEmpty(text4))
		{
			DrillThroughExportToExcel(array, text4);
			return;
		}
		LiteralControl child = new LiteralControl(drillThroughPreview);
		control.Controls.Add(child);
		((Page)this).Master.FindControl("PlaceHolderPageTitle")?.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(text3)));
		Control control2 = ((Page)this).Master.FindControl("PlaceHolderPageTitleInTitleArea");
		if (control2 != null)
		{
			control2.Visible = false;
		}
		((Page)this).Title = SPHttpUtility.HtmlEncode(text3);
	}

	protected override void OnInit(EventArgs e)
	{
		ServerUtils.SetThreadCultures();
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	private string EncodeDownloadFilename(string filename)
	{
		string text = filename.Replace(":", "_").Replace(" ", "");
		return SPHttpUtility.UrlPathEncode(text, false, true);
	}

	private void DrillThroughExportToExcel(byte[] officeDocumentBytes, string downloadFileName)
	{
		if (officeDocumentBytes != null && officeDocumentBytes.GetLength(0) != 0)
		{
			downloadFileName += ".xlsx";
			downloadFileName = EncodeDownloadFilename(downloadFileName);
			MemoryStream memoryStream = new MemoryStream();
			memoryStream.Write(officeDocumentBytes, 0, officeDocumentBytes.GetLength(0));
			memoryStream.Close();
			((Page)this).Response.Clear();
			((Page)this).Response.AddHeader("Content-Disposition", "attachment; filename=\"" + downloadFileName + "\"");
			((Page)this).Response.ContentType = "application/vnd.excel";
			((Page)this).Response.BinaryWrite(officeDocumentBytes);
			HttpContext.Current.ApplicationInstance.CompleteRequest();
		}
	}
}
