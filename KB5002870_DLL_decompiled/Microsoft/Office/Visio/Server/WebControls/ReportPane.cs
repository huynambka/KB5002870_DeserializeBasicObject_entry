using System;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Visio.Server.Internal.Resources;

namespace Microsoft.Office.Visio.Server.WebControls;

internal sealed class ReportPane : Panel
{
	public enum ReportMode
	{
		Info,
		Error
	}

	public enum ReportDetails
	{
		SelectDiagram
	}

	private const string SelectDiagramDetailsFormat = "\r\n{1}<br/>\r\n{2}<br/>\r\n<a href=\"#\" onclick=\"javascript:MSOTlPn_ShowToolPane2('Edit','{0}');\">{3}</a><br/>\r\n<p><a href=\"javascript:HelpWindowKey('WSSEndUser_ViewVisioWebDiagram')\">{4}</a></p>";

	private static string imageUrl;

	protected override HtmlTextWriterTag TagKey => HtmlTextWriterTag.Div;

	public ReportPane()
	{
		CssClass = "VwaReportPane";
	}

	public string CreateInfoReport(ReportDetails details, params object[] args)
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		if (details == ReportDetails.SelectDiagram)
		{
			empty = StringResourceManager.GetString("TitleSelectDiagram");
			empty2 = string.Format(CultureInfo.InvariantCulture, "\r\n{1}<br/>\r\n{2}<br/>\r\n<a href=\"#\" onclick=\"javascript:MSOTlPn_ShowToolPane2('Edit','{0}');\">{3}</a><br/>\r\n<p><a href=\"javascript:HelpWindowKey('WSSEndUser_ViewVisioWebDiagram')\">{4}</a></p>", args[0], HttpUtility.HtmlEncode(StringResourceManager.GetString("GettingStartedDisplayDiagram")), HttpUtility.HtmlEncode(StringResourceManager.GetString("GettingStartedSelectDiagram")), HttpUtility.HtmlEncode(StringResourceManager.GetString("GettingStartedOpenToolPane")), HttpUtility.HtmlEncode(StringResourceManager.GetString("GettingStartedHelpText")));
			return CreateReport(ReportMode.Info, empty, empty2);
		}
		throw new InvalidOperationException();
	}

	public string CreateInfoReport(string title, string details)
	{
		return CreateReport(ReportMode.Info, title, details);
	}

	public string CreateErrorReport(string title, Exception error)
	{
		return CreateReport(ReportMode.Error, title, CreateErrorDetails(error));
	}

	public string CreateReport(ReportMode mode, string title, string details)
	{
		string value = string.Format(CultureInfo.InvariantCulture, "VwaReportMode {0}", new object[1] { (ReportMode.Error == mode) ? "VwaReportError" : "VwaReportInfo" });
		if (imageUrl == null && Page != null && Page.ClientScript != null)
		{
			imageUrl = Page.ClientScript.GetWebResourceUrl(GetType(), "Microsoft.Office.Visio.Server.WebControls.Images.AllImages.png");
		}
		using HtmlTable htmlTable = new HtmlTable();
		htmlTable.CellPadding = 0;
		htmlTable.CellSpacing = 0;
		htmlTable.Attributes.Add("summary", string.Empty);
		HtmlTableRow htmlTableRow = new HtmlTableRow();
		htmlTable.Rows.Add(htmlTableRow);
		HtmlTableRow htmlTableRow2 = new HtmlTableRow();
		htmlTable.Rows.Add(htmlTableRow2);
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell.Attributes.Add("class", "VwaReportTitle");
		htmlTableCell.Attributes.Add("colspan", "2");
		htmlTableCell.Attributes.Add("nowrap", "true");
		htmlTableCell.InnerText = StringResourceManager.GetString("TitleSelectDiagram");
		HtmlTableCell htmlTableCell2 = new HtmlTableCell();
		htmlTableRow2.Cells.Add(htmlTableCell2);
		htmlTableCell2.Attributes.Add("class", value);
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		htmlTableCell2.Controls.Add(htmlGenericControl);
		htmlGenericControl.Attributes.Add("class", value);
		HtmlImage htmlImage = new HtmlImage();
		htmlGenericControl.Controls.Add(htmlImage);
		htmlImage.Attributes.Add("class", value);
		htmlImage.Src = imageUrl;
		HtmlTableCell htmlTableCell3 = new HtmlTableCell();
		htmlTableRow2.Cells.Add(htmlTableCell3);
		htmlTableCell3.Attributes.Add("class", "VwaReportDetails");
		htmlTableCell3.InnerHtml = details;
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		try
		{
			using HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			stringWriter = null;
			htmlTable.RenderControl(htmlTextWriter);
			return htmlTextWriter.InnerWriter.ToString();
		}
		finally
		{
			stringWriter?.Dispose();
		}
	}

	public void RenderInfoReport(ReportDetails details, params object[] args)
	{
		Controls.Clear();
		Controls.Add(new LiteralControl(CreateInfoReport(details, args)));
	}

	public void RenderInfoReport(string title, string details)
	{
		Controls.Clear();
		Controls.Add(new LiteralControl(CreateInfoReport(title, details)));
	}

	public void RenderErrorReport(string title, Exception error)
	{
		Controls.Clear();
		Controls.Add(new LiteralControl(CreateErrorReport(title, error)));
	}

	public void RenderReport(ReportMode mode, string title, string details)
	{
		Controls.Clear();
		Controls.Add(new LiteralControl(CreateReport(mode, title, details)));
	}

	public void RenderFullReport(string report)
	{
		Controls.Clear();
		Controls.Add(new LiteralControl(report));
	}

	private static string CreateErrorDetails(Exception error)
	{
		VwaErrorInfo vwaErrorInfo = VwaErrorInfo.Create(error);
		return CreateErrorDetails(vwaErrorInfo.Message, vwaErrorInfo.Detail);
	}

	private static string CreateErrorDetails(string message, string detail)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		try
		{
			using HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter, string.Empty);
			stringWriter = null;
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Pre);
			htmlTextWriter.WriteEncodedText(message);
			htmlTextWriter.RenderEndTag();
			if (HttpContext.Current.IsDebuggingEnabled)
			{
				CreateDebugErrorDetails(htmlTextWriter, detail);
			}
			return htmlTextWriter.InnerWriter.ToString();
		}
		finally
		{
			stringWriter?.Dispose();
		}
	}

	private static void CreateDebugErrorDetails(HtmlTextWriter htmlWriter, string detail)
	{
		htmlWriter.RenderBeginTag(HtmlTextWriterTag.Pre);
		htmlWriter.WriteEncodedText(detail);
		htmlWriter.RenderEndTag();
	}
}
