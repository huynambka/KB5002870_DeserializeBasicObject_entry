using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI.DataVisualization.Charting;
using System.Xml.Serialization;
using Microsoft.Office.Server.Internal.Charting.Data;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.Office.Server.Internal.Charting.WebParts.Resources;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ChartDataBinding : DataBinding
{
	private SeriesDataBindingCollection seriesBindings = new SeriesDataBindingCollection();

	[XmlArray("SeriesBindings")]
	[XmlArrayItem("SeriesBinding")]
	public SeriesDataBindingCollection SeriesBindings
	{
		get
		{
			return seriesBindings;
		}
		set
		{
			seriesBindings = value;
		}
	}

	internal void Bind(System.Web.UI.DataVisualization.Charting.Chart designtimeChart, System.Web.UI.DataVisualization.Charting.Chart renderChart, int index)
	{
		IEnumerable enumerableData = GetEnumerableData(designtimeChart, index);
		if (SeriesBindings.Count == 0)
		{
			SeriesBindings.Add(new SeriesDataBinding());
		}
		Series firstSeries = ChartHelper.GetFirstSeries(designtimeChart);
		IDictionary<string, string> columnMapping = base.DataSource.ColumnMapping;
		foreach (SeriesDataBinding seriesBinding in SeriesBindings)
		{
			seriesBinding.Bind(renderChart, enumerableData, firstSeries, columnMapping);
		}
	}

	private IEnumerable GetEnumerableData(System.Web.UI.DataVisualization.Charting.Chart designtimeChart, int index)
	{
		DetermineColumnNamesToTruncateData();
		IEnumerable enumerable = ((base.DataSource != null) ? base.DataSource.Data : null);
		if (enumerable == null)
		{
			enumerable = GetDesigntimeEnumerableData(designtimeChart, index);
		}
		return enumerable;
	}

	private void DetermineColumnNamesToTruncateData()
	{
		IDictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (SeriesDataBinding seriesBinding in SeriesBindings)
		{
			if (!string.IsNullOrEmpty(seriesBinding.GroupField))
			{
				dictionary.Add(seriesBinding.GroupField, seriesBinding.GroupField);
			}
			if (!string.IsNullOrEmpty(seriesBinding.XField) && !dictionary.ContainsKey(seriesBinding.XField))
			{
				dictionary.Add(seriesBinding.XField, seriesBinding.XField);
			}
			if (seriesBinding.OtherFieldsHashtable.Count == 0)
			{
				continue;
			}
			foreach (string key in seriesBinding.OtherFieldsHashtable.Keys)
			{
				if ("href|tooltip|url|legendtooltip".IndexOf(key, StringComparison.OrdinalIgnoreCase) < 0)
				{
					string text2 = seriesBinding.OtherFieldsHashtable[key].ToString();
					if (!dictionary.ContainsKey(text2))
					{
						dictionary.Add(text2, text2);
					}
				}
			}
		}
		if (base.DataSource != null)
		{
			base.DataSource.TruncateFields = dictionary;
		}
	}

	private IEnumerable GetDesigntimeEnumerableData(System.Web.UI.DataVisualization.Charting.Chart designtimeChart, int index)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = ChartDataBindingHelper.GetCultureInfo();
		List<string> groupFields = new List<string>();
		List<string> xFields = new List<string>();
		List<List<string>> yFields = new List<List<string>>();
		CreateDesigntimeDataSchema(designtimeChart, dataTable, index, groupFields, xFields, yFields);
		double minXValue = ((designtimeChart.ChartAreas.Count > 0) ? designtimeChart.ChartAreas[0].AxisX.Minimum : double.NaN);
		double maxXValue = ((designtimeChart.ChartAreas.Count > 0) ? designtimeChart.ChartAreas[0].AxisX.Maximum : double.NaN);
		double minYValue = ((designtimeChart.ChartAreas.Count > 0) ? designtimeChart.ChartAreas[0].AxisY.Minimum : double.NaN);
		double maxYValue = ((designtimeChart.ChartAreas.Count > 0) ? designtimeChart.ChartAreas[0].AxisY.Maximum : double.NaN);
		ChartDataBindingHelper.FillRandomData(dataTable, groupFields, xFields, yFields, minXValue, maxXValue, minYValue, maxYValue);
		return dataTable.DefaultView;
	}

	private void CreateDesigntimeDataSchema(System.Web.UI.DataVisualization.Charting.Chart chart, DataTable table, int chartBindingIndex, List<string> groupFields, List<string> xFields, List<List<string>> yFields)
	{
		checked
		{
			if (SeriesBindings.Count == 0)
			{
				string text = string.Format(CultureInfo.InvariantCulture, GlobalResources.SeriesNamePattern, new object[2]
				{
					chartBindingIndex + 1,
					1
				});
				table.Columns.Add(text, typeof(double));
				yFields.Add(new List<string>());
				yFields[0].Add(text);
				return;
			}
			int num = 0;
			foreach (SeriesDataBinding seriesBinding in SeriesBindings)
			{
				Series series = ChartHelper.FindSeries(chart.Series, seriesBinding.SeriesName);
				ChartValueType valueType = series?.XValueType ?? ChartValueType.String;
				ChartValueType valueType2 = series?.YValueType ?? ChartValueType.Double;
				if (!string.IsNullOrEmpty(seriesBinding.GroupField) && table.Columns[seriesBinding.GroupField] == null)
				{
					table.Columns.Add(seriesBinding.GroupField, typeof(string));
					groupFields.Add(seriesBinding.GroupField);
				}
				if (!string.IsNullOrEmpty(seriesBinding.XField) && table.Columns[seriesBinding.XField] == null)
				{
					table.Columns.Add(seriesBinding.XField, ChartHelper.GetValueType(valueType));
					xFields.Add(seriesBinding.XField);
				}
				List<string> list = new List<string>();
				yFields.Add(list);
				if (seriesBinding.YFields.Length != 0)
				{
					string[] array = seriesBinding.YFields.Split(',');
					int num2 = 0;
					string[] array2 = array;
					foreach (string text2 in array2)
					{
						string text3 = ((text2.Trim().Length != 0) ? text2.Trim() : string.Format(CultureInfo.InvariantCulture, GlobalResources.SeriesNamePattern + "-{2}", new object[3]
						{
							chartBindingIndex + 1,
							num + 1,
							num2
						}));
						if (table.Columns[text3] == null)
						{
							table.Columns.Add(text3, ChartHelper.GetValueType(valueType2));
							list.Add(text3);
						}
						num2++;
					}
				}
				else
				{
					string text4 = string.Format(CultureInfo.InvariantCulture, GlobalResources.SeriesNamePattern, new object[2]
					{
						chartBindingIndex + 1,
						num + 1
					});
					table.Columns.Add(text4, ChartHelper.GetValueType(valueType2));
					list.Add(text4);
				}
				if (seriesBinding.OtherFields.Length != 0)
				{
					string[] array3 = seriesBinding.OtherFields.Split(',');
					string[] array4 = array3;
					foreach (string text5 in array4)
					{
						string[] array5 = text5.Trim().Split('=');
						if (array5.Length == 2)
						{
							string text6 = array5[1].Trim();
							if (table.Columns[text6] == null)
							{
								table.Columns.Add(text6, typeof(string));
							}
						}
					}
				}
				num++;
			}
		}
	}
}
