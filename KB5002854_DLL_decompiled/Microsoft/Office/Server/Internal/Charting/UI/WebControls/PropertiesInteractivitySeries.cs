using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class PropertiesInteractivitySeries : UserControl, IHasLocalResources
{
	protected const int VALUE_PER_SERIES = 6;

	protected DropDownList ddlSeries;

	protected TextBox txtHref;

	protected TextBox txtTooltip;

	protected TextBox txtLegendHref;

	protected TextBox txtLegendTooltip;

	protected TextBox txtLabelHref;

	protected TextBox txtLabelTooltip;

	protected Literal litClientScript;

	protected HtmlInputHidden hiddenValueFieldCount;

	private List<HiddenField> hiddenFields;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (base.Request[hiddenValueFieldCount.Name] != null)
		{
			int result = -1;
			if (int.TryParse(base.Request[hiddenValueFieldCount.Name], out result))
			{
				hiddenFields = GenerateHiddenFields(result);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		SetCallbackFunctions();
	}

	private void SetCallbackFunctions()
	{
		ddlSeries.Attributes.Add("onchange", "PropertiesInteractivitySeries_OnSeriesSelected(this.selectedIndex);");
		txtHref.Attributes.Add("onchange", "PropertiesInteractivitySeries_OnValueSet(0, this.value); ");
		txtTooltip.Attributes.Add("onchange", "PropertiesInteractivitySeries_OnValueSet(1, this.value); ");
		txtLegendHref.Attributes.Add("onchange", "PropertiesInteractivitySeries_OnValueSet(2, this.value); ");
		txtLegendTooltip.Attributes.Add("onchange", "PropertiesInteractivitySeries_OnValueSet(3, this.value); ");
		txtLabelHref.Attributes.Add("onchange", "PropertiesInteractivitySeries_OnValueSet(4, this.value); ");
		txtLabelTooltip.Attributes.Add("onchange", "PropertiesInteractivitySeries_OnValueSet(5, this.value); ");
	}

	private void PrepareClientScript()
	{
		checked
		{
			if (!litClientScript.Text.Contains("<script>"))
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < hiddenFields.Count; i++)
				{
					stringBuilder.AppendFormat("\"{0}\"{1}", hiddenFields[i].ClientID, (i == hiddenFields.Count - 1) ? "" : ",");
				}
				string text = string.Format(CultureInfo.InvariantCulture, "\"{0}\", \"{1}\", \"{2}\", \"{3}\", \"{4}\", \"{5}\"", txtHref.ClientID, txtTooltip.ClientID, txtLegendHref.ClientID, txtLegendTooltip.ClientID, txtLabelHref.ClientID, txtLabelTooltip.ClientID);
				litClientScript.Text = string.Format(CultureInfo.InvariantCulture, litClientScript.Text, "script", stringBuilder.ToString(), text, 6);
			}
			if (!Page.ClientScript.IsClientScriptBlockRegistered("jsHelpers"))
			{
				Page.ClientScript.RegisterClientScriptBlock(Page.GetType(), "jsHelpers", "<script type=\"text/javascript\" language=\"javascript\" src=\"scripts/jsHelpers.js\"></script>\n\r");
			}
		}
	}

	private List<HiddenField> GenerateHiddenFields(int count)
	{
		List<HiddenField> list = new List<HiddenField>(count);
		for (int i = 0; i < count; i = checked(i + 1))
		{
			HiddenField hiddenField = new HiddenField();
			hiddenField.ID = "hidden_" + i.ToString(CultureInfo.InvariantCulture);
			Controls.Add(hiddenField);
			list.Add(hiddenField);
		}
		return list;
	}

	public void LoadUI(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		checked
		{
			if (hiddenFields == null)
			{
				int count = chart.Series.Count * 6;
				hiddenValueFieldCount.Value = count.ToString(CultureInfo.InvariantCulture);
				hiddenFields = GenerateHiddenFields(count);
			}
			PrepareClientScript();
			ddlSeries.Items.Clear();
			for (int i = 0; i < chart.Series.Count; i++)
			{
				Series series = chart.Series[i];
				ddlSeries.Items.Add(chart.Series[i].Name);
				for (int j = 0; j < 6; j++)
				{
					HiddenField hiddenField = hiddenFields[i * 6 + j];
					switch (j)
					{
					case 0:
						hiddenField.Value = series.Url;
						if (i == 0)
						{
							txtHref.Text = series.Url;
						}
						break;
					case 1:
						hiddenField.Value = series.ToolTip;
						if (i == 0)
						{
							txtTooltip.Text = series.ToolTip;
						}
						break;
					case 2:
						hiddenField.Value = series.LegendUrl;
						if (i == 0)
						{
							txtLegendHref.Text = series.LegendUrl;
						}
						break;
					case 3:
						hiddenField.Value = series.LegendToolTip;
						if (i == 0)
						{
							txtLegendTooltip.Text = series.LegendToolTip;
						}
						break;
					case 4:
						hiddenField.Value = series.LabelUrl;
						if (i == 0)
						{
							txtLabelHref.Text = series.LabelUrl;
						}
						break;
					case 5:
						hiddenField.Value = series.LabelToolTip;
						if (i == 0)
						{
							txtLabelTooltip.Text = series.LabelToolTip;
						}
						break;
					}
				}
			}
			ddlSeries.SelectedIndex = 0;
		}
	}

	public void SaveUI(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		checked
		{
			for (int i = 0; i < chart.Series.Count; i++)
			{
				Series series = chart.Series[i];
				for (int j = 0; j < 6; j++)
				{
					HiddenField hiddenField = hiddenFields[i * 6 + j];
					switch (j)
					{
					case 0:
						series.Url = hiddenField.Value;
						break;
					case 1:
						series.ToolTip = hiddenField.Value;
						break;
					case 2:
						series.LegendUrl = hiddenField.Value;
						break;
					case 3:
						series.LegendToolTip = hiddenField.Value;
						break;
					case 4:
						series.LabelUrl = hiddenField.Value;
						break;
					case 5:
						series.LabelToolTip = hiddenField.Value;
						break;
					}
				}
			}
		}
	}
}
