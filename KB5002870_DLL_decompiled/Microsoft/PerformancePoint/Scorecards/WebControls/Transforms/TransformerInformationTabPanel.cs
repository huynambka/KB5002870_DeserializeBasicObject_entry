using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal class TransformerInformationTabPanel : TransformerTabControlPanel
{
	[Flags]
	public enum DisplayMode
	{
		WebPartInformation = 1,
		FilterInformation = 2,
		Instructions = 4
	}

	private const string TransformerInformationTabPanelClass = "ms-biTITPC";

	private const string TransformerInformationTabWebPartInformationClass = "ms-biTITWPIC";

	private const string TransformerInformationTabFilterInformationClass = "ms-biTITFIC";

	private const string TransformerInformationTabInstructionClass = "ms-biTITIC";

	private const string TransformerInformationTabWebPartInformationListClass = "ms-biTITWPILC";

	private const string TransformerInformationTabFilterInformationListClass = "ms-biTITFILC";

	private const string TransformerInformationTabInstructionsListClass = "ms-biTITILC";

	private readonly List<string> _webPartInformation = new List<string>();

	private readonly List<KeyValuePair<string, string>> _filterInformation = new List<KeyValuePair<string, string>>();

	private readonly LiteralControl _informationControl = new LiteralControl();

	private DisplayMode _panelDisplayMode;

	public DisplayMode PanelDisplayMode
	{
		set
		{
			_panelDisplayMode = value;
		}
	}

	public List<string> WebPartInformation => _webPartInformation;

	public List<KeyValuePair<string, string>> FilterInformation => _filterInformation;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		Controls.Add(_informationControl);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		Panel panel = new Panel();
		if (ServerUrl.CompatibilityLevel == 14)
		{
			panel.Style.Add(HtmlTextWriterStyle.Margin, "5px");
		}
		else
		{
			CssClass += " ms-biTITPC";
		}
		if ((_panelDisplayMode & DisplayMode.WebPartInformation) == DisplayMode.WebPartInformation)
		{
			Label label = new Label();
			if (ServerUrl.CompatibilityLevel == 14)
			{
				label.Style.Add(HtmlTextWriterStyle.FontWeight, "bold");
				label.Style.Add(HtmlTextWriterStyle.FontSize, "larger");
			}
			else
			{
				label.CssClass = "ms-biTITWPIC";
			}
			label.Text = SPHttpUtility.HtmlEncode(InternalHelper.GetString("TransformerInformationTabPanel.WebPartInformationHeader"));
			panel.Controls.Add(label);
			StringBuilder stringBuilder = new StringBuilder();
			if (ServerUrl.CompatibilityLevel == 14)
			{
				stringBuilder.AppendLine("<ul style='margin-left:15px;margin-top:0px;margin-bottom:5px;list-style:none;'>");
			}
			else
			{
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "<ul class='{0}'>", new object[1] { "ms-biTITWPILC" }));
			}
			foreach (string item in _webPartInformation)
			{
				stringBuilder.AppendFormat("<li>{0}</li>", SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(item));
			}
			stringBuilder.AppendLine("</ul>");
			panel.Controls.Add(new LiteralControl(stringBuilder.ToString()));
		}
		if ((_panelDisplayMode & DisplayMode.FilterInformation) == DisplayMode.FilterInformation)
		{
			Label label2 = new Label();
			if (ServerUrl.CompatibilityLevel == 14)
			{
				label2.Style.Add(HtmlTextWriterStyle.FontWeight, "bold");
				label2.Style.Add(HtmlTextWriterStyle.FontSize, "larger");
			}
			else
			{
				label2.CssClass = "ms-biTITFIC";
			}
			label2.Text = SPHttpUtility.HtmlEncode(InternalHelper.GetString("TransformerInformationTabPanel.FilterInformationHeader"));
			panel.Controls.Add(label2);
			StringBuilder stringBuilder2 = new StringBuilder();
			if (ServerUrl.CompatibilityLevel == 14)
			{
				stringBuilder2.AppendLine("<ul style='margin-left:15px;margin-top:0px;margin-bottom:5px;list-style:none;'>");
			}
			else
			{
				stringBuilder2.AppendLine(string.Format(CultureInfo.InvariantCulture, "<ul class='{0}'>", new object[1] { "ms-biTITFILC" }));
			}
			foreach (KeyValuePair<string, string> item2 in _filterInformation)
			{
				if (ServerUrl.CompatibilityLevel == 14)
				{
					stringBuilder2.AppendFormat("<li><span style='font-weight:bold;'>{0}: </span>{1}</li>", SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(item2.Key), SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(item2.Value));
				}
				else
				{
					stringBuilder2.AppendFormat("<li><span><b>{0}:</b></span>{1}</li>", SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(item2.Key), SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(item2.Value));
				}
			}
			stringBuilder2.AppendLine("</ul>");
			panel.Controls.Add(new LiteralControl(stringBuilder2.ToString()));
		}
		if ((_panelDisplayMode & DisplayMode.Instructions) == DisplayMode.Instructions)
		{
			Label label3 = new Label();
			if (ServerUrl.CompatibilityLevel == 14)
			{
				label3.Style.Add(HtmlTextWriterStyle.FontWeight, "bold");
				label3.Style.Add(HtmlTextWriterStyle.FontSize, "larger");
			}
			else
			{
				label3.CssClass = "ms-biTITIC";
			}
			label3.Text = SPHttpUtility.HtmlEncode(InternalHelper.GetString("TransformerInformationTabPanel.InstructionsHeader"));
			panel.Controls.Add(label3);
			StringBuilder stringBuilder3 = new StringBuilder();
			if (ServerUrl.CompatibilityLevel == 14)
			{
				stringBuilder3.AppendLine("<ul style='margin-left:15px;margin-top:0px;margin-bottom:5px;list-style-position:inside;'>");
			}
			else
			{
				stringBuilder3.AppendLine(string.Format(CultureInfo.InvariantCulture, "<ul class='{0}'>", new object[1] { "ms-biTITILC" }));
			}
			stringBuilder3.AppendFormat("<li>{0}</li>", SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(InternalHelper.GetString("TransformerInformationTabPanel.AddConnectionInstruction")));
			stringBuilder3.AppendFormat("<li>{0}</li>", SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(InternalHelper.GetString("TransformerInformationTabPanel.SelectBeginPointInstruction")));
			stringBuilder3.AppendFormat("<li>{0}</li>", SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(InternalHelper.GetString("TransformerInformationTabPanel.SelectEndPointInstruction")));
			stringBuilder3.AppendLine("</ul>");
			panel.Controls.Add(new LiteralControl(stringBuilder3.ToString()));
		}
		Controls.Add(panel);
	}
}
