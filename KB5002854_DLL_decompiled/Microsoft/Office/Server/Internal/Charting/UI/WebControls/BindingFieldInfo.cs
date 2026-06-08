using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class BindingFieldInfo : UserControl, IHasLocalResources
{
	protected DropDownList ddlValue0;

	protected DropDownList ddlValue1;

	protected DropDownList ddlValue2;

	protected DropDownList ddlValue3;

	protected DropDownList ddlValue4;

	protected DropDownList ddlValue5;

	protected DropDownList ddlCategoryField;

	protected DropDownList ddlLegendField;

	protected DropDownList ddlSeriesTooltipField;

	protected DropDownList ddlSeriesHrefField;

	protected DropDownList ddlDataLabelField;

	protected HtmlInputHidden hidCustomFields;

	protected DataGrid dtgCustomFields;

	protected HtmlTableRow trNewChartArea;

	protected HtmlTableRow trSeparator1;

	protected HtmlTableRow trFormulaTypeFullName;

	protected HtmlTableRow trErrorBarStyle;

	protected HtmlTableRow trErrorBarCalculationMethod;

	protected HtmlTableRow trRegressionType;

	protected HtmlTableRow trTxtParameter1;

	protected HtmlTableRow trTxtParameter2;

	protected HtmlTableRow trStartFirstColumn;

	protected HtmlTableRow trBoxPlotShowAverage;

	protected HtmlTableRow trBoxPlotShowMedian;

	protected HtmlTableRow trBoxPlotShowUnusualValues;

	protected HtmlTableRow trError;

	protected HtmlTableRow trForecastingError;

	protected HtmlTableRow trSeparator2;

	protected HtmlTableRow trShowLegend;

	protected HtmlTableRow trLegendText;

	protected Label labFormulaTypeFullName;

	protected Label litTxtParameter1;

	protected Label litTxtParameter2;

	protected DropDownList ddlFormulaType;

	protected CheckBox chkNewChartArea;

	protected DropDownList ddlErrorBarStyle;

	protected DropDownList ddlErrorBarCalculationMethod;

	protected DropDownList ddlRegressionType;

	protected TextBox txtParameter1;

	protected TextBox txtParameter2;

	protected CheckBox chkStartFirstColumn;

	protected CheckBox chkBoxPlotShowAverage;

	protected CheckBox chkBoxPlotShowMedian;

	protected CheckBox chkBoxPlotShowUnusualValues;

	protected CheckBox chkError;

	protected CheckBox chkForecastingError;

	protected CheckBox chkShowLegend;

	protected TextBox txtLegendText;

	private List<DropDownList> ddlControls = new List<DropDownList>();

	private List<TextBox> txtCustom = new List<TextBox>();

	private List<DropDownList> ddlCustom = new List<DropDownList>();

	public bool HasAssignedValueFields
	{
		get
		{
			foreach (DropDownList ddlControl in ddlControls)
			{
				if (!string.IsNullOrEmpty(ddlControl.SelectedValue))
				{
					return true;
				}
			}
			return false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		ddlControls.Add(ddlValue0);
		ddlControls.Add(ddlValue1);
		ddlControls.Add(ddlValue2);
		ddlControls.Add(ddlValue3);
		ddlControls.Add(ddlValue4);
		ddlControls.Add(ddlValue5);
		dtgCustomFields.ItemDataBound += dtgCustomFields_ItemDataBound;
		int result = 0;
		if (int.TryParse(base.Request[hidCustomFields.Name], out result) && result > 0)
		{
			BindCustomFieldsGrid();
		}
	}

	private void dtgCustomFields_ItemDataBound(object sender, DataGridItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
		{
			txtCustom.Add((TextBox)e.Item.FindControl("txtCustom"));
			ddlCustom.Add((DropDownList)e.Item.FindControl("ddlCustom"));
		}
	}

	public void BindLists(DataTable table, int index, IDictionary<string, string> dictColumnMapper)
	{
		ddlCategoryField.Items.Clear();
		ddlLegendField.Items.Clear();
		ddlSeriesTooltipField.Items.Clear();
		ddlSeriesTooltipField.Items.Clear();
		ddlDataLabelField.Items.Clear();
		foreach (DropDownList ddlControl in ddlControls)
		{
			ddlControl.Items.Clear();
			int num = 0;
			foreach (DataColumn column in table.Columns)
			{
				if (ChartDataBindingHelper.IsValueColumn(column))
				{
					ddlControl.Items.Add(new ListItem(ChartDataBindingHelper.GetDisplayNameFromInternalName(dictColumnMapper, column.ColumnName), column.ColumnName));
				}
				else if (table.Rows.Count > 0 && !(table.Rows[0][num] is DBNull))
				{
					bool flag = false;
					bool flag2 = false;
					try
					{
						flag = DateTime.TryParse(table.Rows[0][num].ToString(), out var _);
					}
					catch
					{
					}
					try
					{
						flag2 = double.TryParse(table.Rows[0][num].ToString(), out var _);
					}
					catch
					{
					}
					if (flag || flag2)
					{
						ddlControl.Items.Add(new ListItem(ChartDataBindingHelper.GetDisplayNameFromInternalName(dictColumnMapper, column.ColumnName), column.ColumnName));
					}
				}
				num = checked(num + 1);
			}
			if (ddlControls.IndexOf(ddlControl) > 0 || index > 0)
			{
				ddlControl.Items.Insert(0, new ListItem(ResourceHelper.GetMossChartGlobalResource("BindingFieldInfo_ascx_NotBoundOptionText"), ""));
			}
		}
		ddlLegendField.Items.Add(new ListItem(ResourceHelper.GetMossChartGlobalResource("BindingFieldInfo_ascx_NotBoundOptionText"), ""));
		ddlSeriesTooltipField.Items.Add(new ListItem(ResourceHelper.GetMossChartGlobalResource("BindingFieldInfo_ascx_NotBoundOptionText"), ""));
		ddlSeriesHrefField.Items.Add(new ListItem(ResourceHelper.GetMossChartGlobalResource("BindingFieldInfo_ascx_NotBoundOptionText"), ""));
		ddlDataLabelField.Items.Add(new ListItem(ResourceHelper.GetMossChartGlobalResource("BindingFieldInfo_ascx_NotBoundOptionText"), ""));
		foreach (DataColumn column2 in table.Columns)
		{
			string displayNameFromInternalName = ChartDataBindingHelper.GetDisplayNameFromInternalName(dictColumnMapper, column2.ColumnName);
			ddlCategoryField.Items.Add(new ListItem(displayNameFromInternalName, column2.ColumnName));
			ddlLegendField.Items.Add(new ListItem(displayNameFromInternalName, column2.ColumnName));
			ddlSeriesTooltipField.Items.Add(new ListItem(displayNameFromInternalName, column2.ColumnName));
			ddlSeriesHrefField.Items.Add(new ListItem(displayNameFromInternalName, column2.ColumnName));
			ddlDataLabelField.Items.Add(new ListItem(displayNameFromInternalName, column2.ColumnName));
		}
		BindCustomFieldsGrid();
		foreach (DropDownList item in ddlCustom)
		{
			item.Items.Clear();
			foreach (DataColumn column3 in table.Columns)
			{
				item.Items.Add(new ListItem(ChartDataBindingHelper.GetDisplayNameFromInternalName(dictColumnMapper, column3.ColumnName), column3.ColumnName));
			}
			item.Items.Insert(0, new ListItem(ResourceHelper.GetMossChartGlobalResource("BindingFieldInfo_ascx_NotBoundOptionText"), ""));
		}
		BindFormulasFields();
	}

	private void BindFormulasFields()
	{
		ResourceHelper.BindListControlToEnumUsingGlobalResources(typeof(ChartHelper.FormulasType), ddlFormulaType, "BindingFieldInfo_ascx_ddlFormulaType");
		ResourceHelper.BindListControlToEnumUsingGlobalResources(typeof(ChartHelper.ErrorBarStyle), ddlErrorBarStyle, "BindingFieldInfo_ascx_ddlErrorBarStyle");
		ResourceHelper.BindListControlToEnumUsingGlobalResources(typeof(ChartHelper.ErrorBarCalculationMethod), ddlErrorBarCalculationMethod, "BindingFieldInfo_ascx_ddlErrorBarCalculationMethod");
	}

	private void BindCustomFieldsGrid()
	{
		string[] dataSource = new string[10];
		dtgCustomFields.DataSource = dataSource;
		dtgCustomFields.DataBind();
	}

	public void LoadUI(SeriesDataBinding seriesBinding)
	{
		if (seriesBinding == null)
		{
			return;
		}
		ddlCategoryField.SelectedValue = seriesBinding.XField;
		ddlLegendField.SelectedValue = seriesBinding.GroupField;
		string[] array = seriesBinding.YFields.Split(',');
		checked
		{
			for (int i = 0; i < array.Length && i < ddlControls.Count; i++)
			{
				ddlControls[i].SelectedValue = array[i];
			}
			ddlSeriesHrefField.SelectedValue = (string)seriesBinding.OtherFieldsHashtable["Url"];
			ddlSeriesTooltipField.SelectedValue = (string)seriesBinding.OtherFieldsHashtable["ToolTip"];
			ddlDataLabelField.SelectedValue = (string)seriesBinding.OtherFieldsHashtable["Label"];
			int num = 0;
			foreach (string key in seriesBinding.OtherFieldsHashtable.Keys)
			{
				if ("href|tooltip|label".IndexOf(key, StringComparison.OrdinalIgnoreCase) < 0)
				{
					txtCustom[num].Text = key;
					ddlCustom[num].SelectedValue = (string)seriesBinding.OtherFieldsHashtable[key];
					num++;
				}
			}
			ddlFormulaType.SelectedValue = seriesBinding.FormulaType;
			if (string.Compare(seriesBinding.FormulaType, "None", StringComparison.OrdinalIgnoreCase) != 0)
			{
				trNewChartArea.Attributes["style"] = "display:block;";
				chkNewChartArea.Checked = seriesBinding.NewChartArea;
				trSeparator1.Attributes["style"] = "display:block;";
				LoadFormulasParameters(seriesBinding);
				trShowLegend.Attributes["style"] = "display:block;";
				chkShowLegend.Checked = seriesBinding.ShowLegend;
				trLegendText.Attributes["style"] = "display:block;";
				txtLegendText.Enabled = chkShowLegend.Checked;
				if (!string.IsNullOrEmpty(seriesBinding.LegendText) && seriesBinding.LegendText.Trim().Length != 0)
				{
					txtLegendText.Text = seriesBinding.LegendText;
				}
				else
				{
					txtLegendText.Text = ddlFormulaType.SelectedItem.Text;
				}
			}
		}
	}

	public void LoadFormulasParameters(SeriesDataBinding seriesBinding)
	{
		Verify.ArgumentNotNull(seriesBinding, "seriesBinding", 0u, ULSCat.msoulscat_mosschart);
		if (ChartHelper.GetFormulasParametersNumber(seriesBinding.FormulaType) == 0)
		{
			return;
		}
		trSeparator2.Attributes["style"] = "display:block;";
		trFormulaTypeFullName.Attributes["style"] = "display:block;";
		labFormulaTypeFullName.Text = SPHttpUtility.HtmlEncode(ResourceHelper.GetMossChartGlobalResource("Binding_ascx_labFormulaTypeFullName_", ddlFormulaType.SelectedValue));
		ChartHelper.FormulasType formulasType = (ChartHelper.FormulasType)Enum.Parse(typeof(ChartHelper.FormulasType), seriesBinding.FormulaType);
		switch (formulasType)
		{
		case ChartHelper.FormulasType.BollingerBands:
		case ChartHelper.FormulasType.Envelopes:
		case ChartHelper.FormulasType.MACD:
			trTxtParameter1.Attributes["style"] = "display:block;";
			txtParameter1.Text = seriesBinding.Parameters[0].ToString();
			trTxtParameter2.Attributes["style"] = "display:block;";
			txtParameter2.Text = seriesBinding.Parameters[1].ToString();
			break;
		case ChartHelper.FormulasType.ExponentialMovingAverage:
		case ChartHelper.FormulasType.MovingAverage:
		case ChartHelper.FormulasType.TriangularMovingAverage:
		case ChartHelper.FormulasType.WeightedMovingAverage:
			trTxtParameter1.Attributes["style"] = "display:block;";
			txtParameter1.Text = seriesBinding.Parameters[0].ToString();
			trStartFirstColumn.Attributes["style"] = "display:block;";
			chkStartFirstColumn.Checked = bool.Parse(seriesBinding.Parameters[1].ToString());
			break;
		case ChartHelper.FormulasType.DetrendedPriceOscillator:
		case ChartHelper.FormulasType.RateOfChange:
		case ChartHelper.FormulasType.RelativeStrengthIndex:
		case ChartHelper.FormulasType.StandardDeviation:
		case ChartHelper.FormulasType.TRIX:
			trTxtParameter1.Attributes["style"] = "display:block;";
			txtParameter1.Text = seriesBinding.Parameters[0].ToString();
			break;
		case ChartHelper.FormulasType.Error:
			trErrorBarStyle.Attributes["style"] = "display:block;";
			ddlErrorBarStyle.SelectedValue = seriesBinding.Parameters[0].ToString();
			trErrorBarCalculationMethod.Attributes["style"] = "display:block;";
			ddlErrorBarCalculationMethod.SelectedValue = seriesBinding.Parameters[1].ToString();
			trTxtParameter1.Attributes["style"] = "display:block;";
			txtParameter1.Text = seriesBinding.Parameters[2].ToString();
			break;
		case ChartHelper.FormulasType.BoxPlot:
			trTxtParameter1.Attributes["style"] = "display:block;";
			txtParameter1.Text = seriesBinding.Parameters[0].ToString();
			trTxtParameter2.Attributes["style"] = "display:block;";
			txtParameter2.Text = seriesBinding.Parameters[1].ToString();
			trBoxPlotShowAverage.Attributes["style"] = "display:block;";
			chkBoxPlotShowAverage.Checked = bool.Parse(seriesBinding.Parameters[2].ToString());
			trBoxPlotShowMedian.Attributes["style"] = "display:block;";
			chkBoxPlotShowMedian.Checked = bool.Parse(seriesBinding.Parameters[3].ToString());
			trBoxPlotShowUnusualValues.Attributes["style"] = "display:block;";
			chkBoxPlotShowUnusualValues.Checked = bool.Parse(seriesBinding.Parameters[4].ToString());
			break;
		case ChartHelper.FormulasType.Forecasting:
			trRegressionType.Attributes["style"] = "display:block;";
			ddlRegressionType.SelectedValue = seriesBinding.Parameters[0].ToString();
			trTxtParameter1.Attributes["style"] = "display:block;";
			txtParameter1.Enabled = ddlRegressionType.SelectedValue == "Polynomial";
			if (!string.IsNullOrEmpty(seriesBinding.Parameters[1].ToString()))
			{
				txtParameter1.Text = seriesBinding.Parameters[1].ToString();
			}
			else
			{
				txtParameter1.Text = "3";
			}
			trTxtParameter2.Attributes["style"] = "display:block;";
			txtParameter2.Text = seriesBinding.Parameters[2].ToString();
			trError.Attributes["style"] = "display:block;";
			chkError.Checked = bool.Parse(seriesBinding.Parameters[3].ToString());
			trForecastingError.Attributes["style"] = "display:block;";
			chkForecastingError.Checked = bool.Parse(seriesBinding.Parameters[4].ToString());
			break;
		}
		if (formulasType != ChartHelper.FormulasType.Error)
		{
			litTxtParameter1.Text = SPHttpUtility.HtmlEncode(ResourceHelper.GetMossChartGlobalResource("Binding_ascx_litTxtParameter1_", ddlFormulaType.SelectedValue));
		}
		else
		{
			litTxtParameter1.Text = SPHttpUtility.HtmlEncode(ResourceHelper.GetMossChartGlobalResource("Binding_ascx_litTxtParameter1_ErrorBar_" + ddlErrorBarCalculationMethod.SelectedValue));
		}
		litTxtParameter2.Text = SPHttpUtility.HtmlEncode(ResourceHelper.GetMossChartGlobalResource("Binding_ascx_litTxtParameter2_", ddlFormulaType.SelectedValue));
	}

	public void SaveFormulasParameters(SeriesDataBinding seriesBinding)
	{
		Verify.ArgumentNotNull(seriesBinding, "seriesBinding", 0u, ULSCat.msoulscat_mosschart);
		if (ChartHelper.GetFormulasParametersNumber(seriesBinding.FormulaType) != 0)
		{
			seriesBinding.Parameters = new object[ChartHelper.GetFormulasParametersNumber(seriesBinding.FormulaType)];
			switch ((ChartHelper.FormulasType)Enum.Parse(typeof(ChartHelper.FormulasType), seriesBinding.FormulaType))
			{
			case ChartHelper.FormulasType.BollingerBands:
			case ChartHelper.FormulasType.MACD:
				seriesBinding.Parameters[0] = txtParameter1.Text;
				seriesBinding.Parameters[1] = txtParameter2.Text;
				break;
			case ChartHelper.FormulasType.Envelopes:
				seriesBinding.Parameters[0] = txtParameter1.Text;
				seriesBinding.Parameters[1] = txtParameter2.Text;
				break;
			case ChartHelper.FormulasType.ExponentialMovingAverage:
			case ChartHelper.FormulasType.MovingAverage:
			case ChartHelper.FormulasType.TriangularMovingAverage:
			case ChartHelper.FormulasType.WeightedMovingAverage:
				seriesBinding.Parameters[0] = txtParameter1.Text;
				seriesBinding.Parameters[1] = chkStartFirstColumn.Checked.ToString();
				break;
			case ChartHelper.FormulasType.DetrendedPriceOscillator:
			case ChartHelper.FormulasType.RateOfChange:
			case ChartHelper.FormulasType.RelativeStrengthIndex:
			case ChartHelper.FormulasType.StandardDeviation:
			case ChartHelper.FormulasType.TRIX:
				seriesBinding.Parameters[0] = txtParameter1.Text;
				break;
			case ChartHelper.FormulasType.Error:
				seriesBinding.Parameters[0] = ddlErrorBarStyle.SelectedValue;
				seriesBinding.Parameters[1] = ddlErrorBarCalculationMethod.SelectedValue;
				seriesBinding.Parameters[2] = txtParameter1.Text;
				break;
			case ChartHelper.FormulasType.BoxPlot:
				seriesBinding.Parameters[0] = txtParameter1.Text;
				seriesBinding.Parameters[1] = txtParameter2.Text;
				seriesBinding.Parameters[2] = chkBoxPlotShowAverage.Checked;
				seriesBinding.Parameters[3] = chkBoxPlotShowMedian.Checked;
				seriesBinding.Parameters[4] = chkBoxPlotShowUnusualValues.Checked;
				break;
			case ChartHelper.FormulasType.Forecasting:
				seriesBinding.Parameters[0] = ddlRegressionType.SelectedValue;
				seriesBinding.Parameters[1] = txtParameter1.Text;
				seriesBinding.Parameters[2] = txtParameter2.Text;
				seriesBinding.Parameters[3] = chkError.Checked;
				seriesBinding.Parameters[4] = chkForecastingError.Checked;
				break;
			case ChartHelper.FormulasType.Performance:
			case ChartHelper.FormulasType.Mean:
			case ChartHelper.FormulasType.Median:
				break;
			}
		}
	}

	public void SaveUI(SeriesDataBinding seriesBinding, Series series)
	{
		List<string> list = new List<string>();
		foreach (DropDownList ddlControl in ddlControls)
		{
			list.Add(ddlControl.SelectedValue.Trim());
		}
		checked
		{
			while (list.Count > 0 && list[list.Count - 1].Length == 0)
			{
				list.RemoveAt(list.Count - 1);
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < list.Count; i++)
			{
				stringBuilder.Append(list[i]);
				if (i < list.Count)
				{
					stringBuilder.Append(",");
				}
			}
			string yFields = stringBuilder.ToString().Trim();
			seriesBinding.SeriesName = series.Name;
			seriesBinding.YFields = yFields;
			seriesBinding.XField = ddlCategoryField.SelectedValue;
			seriesBinding.GroupField = ddlLegendField.SelectedValue;
			if (!string.IsNullOrEmpty(ddlSeriesHrefField.SelectedValue))
			{
				seriesBinding.OtherFieldsHashtable["Url"] = ddlSeriesHrefField.SelectedValue;
			}
			if (!string.IsNullOrEmpty(ddlSeriesTooltipField.SelectedValue))
			{
				seriesBinding.OtherFieldsHashtable["ToolTip"] = ddlSeriesTooltipField.SelectedValue;
			}
			if (!string.IsNullOrEmpty(ddlDataLabelField.SelectedValue))
			{
				seriesBinding.OtherFieldsHashtable["Label"] = ddlDataLabelField.SelectedValue;
			}
			for (int j = 0; j < txtCustom.Count; j++)
			{
				string text = txtCustom[j].Text.Trim();
				string text2 = ddlCustom[j].SelectedValue.Trim();
				if (text.Length != 0 && text2.Length != 0)
				{
					seriesBinding.OtherFieldsHashtable[text] = text2;
				}
			}
			seriesBinding.FormulaType = ddlFormulaType.SelectedValue;
			if (seriesBinding.FormulaType != "None")
			{
				seriesBinding.NewChartArea = chkNewChartArea.Checked;
				SaveFormulasParameters(seriesBinding);
				seriesBinding.ShowLegend = chkShowLegend.Checked;
				seriesBinding.LegendText = txtLegendText.Text;
			}
		}
	}
}
