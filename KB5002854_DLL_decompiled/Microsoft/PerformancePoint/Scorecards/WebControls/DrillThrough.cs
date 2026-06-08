using System;
using System.IO;
using System.Web;
using System.Web.UI;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class DrillThrough : LayoutsPageBase
{
	private bool exportToExcel;

	private RepositoryLocation reportLocation = new RepositoryLocation();

	private string tupleXml = string.Empty;

	private string resultTableIndex = string.Empty;

	private string page = "1";

	private string isScorecard = "false";

	private string isAccessibleMode;

	private void Page_Load(object sender, EventArgs e)
	{
		ServerUtils.SetThreadCultures();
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
		if (!RepositoryLocation.IsNullOrEmpty(reportLocation))
		{
			string.IsNullOrEmpty(tupleXml);
		}
	}

	protected override void CreateChildControls()
	{
		ServerUtils.SetThreadCultures();
		((UnsecuredLayoutsPageBase)this).CreateChildControls();
		Control control = ((Control)(object)this).FindControl("mainBody");
		if (exportToExcel || control != null)
		{
			string text = default(string);
			byte[] array = default(byte[]);
			string text2 = default(string);
			string drillThroughPreview = BIMonitoringServiceApplicationProxy.Default.GetDrillThroughPreview(reportLocation, isScorecard, page, tupleXml, resultTableIndex, isAccessibleMode, ref text, ref array, ref text2);
			if (exportToExcel && array != null && !string.IsNullOrEmpty(text2))
			{
				DrillThroughExportToExcel(array, text2);
				return;
			}
			LiteralControl child = new LiteralControl(drillThroughPreview);
			control.Controls.Add(child);
			((Page)this).Title = SPHttpUtility.HtmlEncode(text);
		}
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
