using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Data;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class Binding : UserControl, IHasLocalResources
{
	private const int defaultHttpTimeout = 60000;

	private const string bindingDumpSessionKeyIsNull = "The Query String parameter dumpcsk (dumpCustomSessionKey) is null or ";

	protected HtmlImage imgExample;

	protected PlaceHolder pnlNoData;

	protected PlaceHolder pnlGotData;

	protected HtmlTableRow trTable;

	protected DropDownList ddlTable;

	protected DropDownList ddlSeries;

	protected ImageButton btnAdd;

	protected ImageButton btnRemove;

	protected HtmlInputHidden hidSeriesCount;

	protected PlaceHolder pnlBindingSeriesInfo;

	protected PlaceHolder pnlBindingFieldInfo;

	protected TextBox txtRealTimeInterval;

	protected CheckBox chkAlignField;

	protected DataSet linkedData;

	private int seriesCount;

	protected bool seriesPropertiesVisible;

	private IDataBindingPage DataBindingPage => (IDataBindingPage)Page;

	private string dumpCustomSessionKey => base.Request["dumpcsk"];

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		ddlTable.SelectedIndexChanged += ddlTable_SelectedIndexChanged;
		btnAdd.Click += btnAdd_Click;
		btnRemove.Click += btnRemove_Click;
		if (int.TryParse(base.Request[hidSeriesCount.Name], out seriesCount) && seriesCount > 0)
		{
			CreateSeriesControls(seriesCount);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		hidSeriesCount.Value = pnlBindingSeriesInfo.Controls.Count.ToString(CultureInfo.InvariantCulture);
		btnRemove.Visible = ddlSeries.Items.Count > 1;
	}

	private void ddlTable_SelectedIndexChanged(object sender, EventArgs e)
	{
		BindLists();
		BindSeriesControls();
	}

	private void btnAdd_Click(object sender, ImageClickEventArgs e)
	{
		updateSeriesList();
		Series series = new Series();
		ChartDataBindingHelper.CopySeriesProperties(DataBindingPage.ChartWebPart.Chart.Series[ddlSeries.SelectedIndex], series);
		checked
		{
			series.Name = ChartHelper.GetUniqueSeriesName(DataBindingPage.ChartWebPart.Chart, SPUtility.GetLocalizedString("$Resources:mosschart, Binding_ascx_Series_Name;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID) + " " + (DataBindingPage.ChartWebPart.Chart.Series.Count + 1).ToString(CultureInfo.InvariantCulture));
			DataBindingPage.ChartWebPart.Chart.Series.Add(series);
			CreateSeriesControl(DataBindingPage.ChartWebPart.Chart.Series.Count - 1);
			BindingSeriesInfo bindingSeriesInfo = (BindingSeriesInfo)pnlBindingSeriesInfo.Controls[pnlBindingSeriesInfo.Controls.Count - 1];
			BindingFieldInfo bindingFieldInfo = (BindingFieldInfo)pnlBindingFieldInfo.Controls[pnlBindingFieldInfo.Controls.Count - 1];
			if (linkedData == null)
			{
				ReloadLinkedData();
			}
			if (linkedData != null && linkedData.Tables[ddlTable.SelectedValue] != null)
			{
				bindingSeriesInfo.BindLists(DataBindingPage.ChartWebPart.Chart);
				IDictionary<string, string> columnMapping = DataBindingPage.ChartDataBinding.DataSource.ColumnMapping;
				bindingFieldInfo.BindLists(linkedData.Tables[ddlTable.SelectedValue], DataBindingPage.ChartWebPart.Chart.Series.Count - 1, columnMapping);
				bindingSeriesInfo.LoadUI(series);
				bindingFieldInfo.LoadUI(null);
			}
			ddlSeries.Items.Add(series.Name);
			ddlSeries.SelectedIndex = ddlSeries.Items.Count - 1;
			seriesPropertiesVisible = true;
		}
	}

	private void btnRemove_Click(object sender, ImageClickEventArgs e)
	{
		DataBindingPage.ChartWebPart.Chart.Series.RemoveAt(ddlSeries.SelectedIndex);
		SeriesDataBinding seriesDataBinding = DataBindingPage.ChartDataBinding.SeriesBindings.Find(ddlSeries.SelectedValue);
		if (seriesDataBinding != null)
		{
			DataBindingPage.ChartDataBinding.SeriesBindings.Remove(seriesDataBinding);
		}
		pnlBindingSeriesInfo.Controls.RemoveAt(ddlSeries.SelectedIndex);
		int num = 0;
		checked
		{
			foreach (BindingSeriesInfo control in pnlBindingSeriesInfo.Controls)
			{
				control.ID = "SeriesInfo" + num++.ToString(CultureInfo.InvariantCulture);
			}
			pnlBindingFieldInfo.Controls.RemoveAt(ddlSeries.SelectedIndex);
			num = 0;
			foreach (BindingFieldInfo control2 in pnlBindingFieldInfo.Controls)
			{
				control2.ID = "FieldInfo" + num++.ToString(CultureInfo.InvariantCulture);
			}
			ddlSeries.Items.RemoveAt(ddlSeries.SelectedIndex);
			updateSeriesList();
		}
	}

	public void LoadUI()
	{
		try
		{
			LoadLinkedData();
			if (DataBindingPage.ChartDataBinding.SeriesBindings.Count == 0)
			{
				DataBindingPage.ChartDataBinding.SeriesBindings.Add(new SeriesDataBinding());
				if (linkedData.Tables.Count > 0)
				{
					ChartDataBindingHelper.GuessSeriesBindingFields(DataBindingPage.ChartDataBinding, 0, linkedData.Tables[0]);
				}
			}
			BindTableList();
			BindLists();
			CreateSeriesControls(ddlSeries.Items.Count);
			BindSeriesControls();
			LoadSeriesControls();
		}
		catch (Exception ex)
		{
			base.Trace.Warn(ex.ToString());
		}
		pnlGotData.Visible = ddlTable.Items.Count > 0 && ddlSeries.Items.Count > 0;
		pnlNoData.Visible = ddlTable.Items.Count <= 0 || ddlSeries.Items.Count <= 0;
		txtRealTimeInterval.Text = DataBindingPage.ChartWebPart.RealTimeInterval.ToString(CultureInfo.InvariantCulture);
		chkAlignField.Checked = DataBindingPage.ChartWebPart.AlignDataPointsByAxisLabel;
	}

	public void SaveUI()
	{
		DataBindingPage.ChartDataBinding.SeriesBindings.Clear();
		for (int i = 0; i < ddlSeries.Items.Count; i = checked(i + 1))
		{
			Series series = DataBindingPage.ChartWebPart.Chart.Series[i];
			BindingSeriesInfo bindingSeriesInfo = (BindingSeriesInfo)pnlBindingSeriesInfo.Controls[i];
			BindingFieldInfo bindingFieldInfo = (BindingFieldInfo)pnlBindingFieldInfo.Controls[i];
			if (bindingFieldInfo.HasAssignedValueFields)
			{
				bindingSeriesInfo.SaveUI(series);
				SeriesDataBinding seriesDataBinding = new SeriesDataBinding();
				bindingFieldInfo.SaveUI(seriesDataBinding, series);
				DataBindingPage.ChartDataBinding.SeriesBindings.Add(seriesDataBinding);
			}
		}
		PerformValidation();
		int result = 0;
		int.TryParse(txtRealTimeInterval.Text, out result);
		DataBindingPage.ChartWebPart.RealTimeInterval = result;
		DataBindingPage.ChartWebPart.AlignDataPointsByAxisLabel = chkAlignField.Checked;
	}

	private void PerformValidation()
	{
		if (DataBindingPage.ChartWebPart.Chart.Series.Count <= 1)
		{
			return;
		}
		checked
		{
			for (int i = 1; i < DataBindingPage.ChartWebPart.Chart.Series.Count; i++)
			{
				Series series = null;
				Series series2 = DataBindingPage.ChartWebPart.Chart.Series[i];
				for (int j = 0; j < i; j++)
				{
					if (DataBindingPage.ChartWebPart.Chart.Series[j].ChartArea == series2.ChartArea)
					{
						series = DataBindingPage.ChartWebPart.Chart.Series[j];
					}
				}
				if (series != null && !ChartHelper.AreChartTypesCompatible(series, series2))
				{
					ChartArea chartArea = ChartHelper.GetFirstEmptyArea(DataBindingPage.ChartWebPart.Chart);
					if (chartArea == null)
					{
						chartArea = new ChartArea();
						DataBindingPage.ChartWebPart.Chart.ChartAreas.Add(chartArea);
					}
					series2.ChartArea = chartArea.Name;
				}
			}
		}
	}

	private void LoadLinkedData()
	{
		if (DataBindingPage.ChartDataBinding.DataSource is DataSourceWebPartTable)
		{
			if (!string.IsNullOrEmpty(dumpCustomSessionKey))
			{
				ChartWebPartDataStorage.TryLoad(dumpCustomSessionKey, ChartDataBindingHelper.GetCurrentUserCredentials(), out linkedData);
			}
			if (linkedData == null)
			{
				string url = string.Format(CultureInfo.InvariantCulture, "{0}{1}wpaction=dumpdata&wpsk={2}&wizpk={3}&wizcsk={4}", DataBindingPage.ChartWebPartUrl, (DataBindingPage.ChartWebPartUrl.IndexOf('?') < 0) ? "?" : "&", DataBindingPage.ChartWebPart.ID, DataBindingPage.ProcessKey, DataBindingPage.CustomSessionKey);
				Page.Response.Redirect(url, endResponse: false);
				Page.Response.End();
			}
		}
		else
		{
			DataTable metaData = DataBindingPage.ChartDataBinding.DataSource.MetaData;
			if (metaData.DataSet != null)
			{
				linkedData = metaData.DataSet;
				linkedData.Locale = SPContext.Current.Web.Locale;
			}
			else
			{
				linkedData = new DataSet();
				linkedData.Tables.Add(metaData);
			}
		}
		ViewState["LinkedDataLoadedFlag"] = true;
	}

	private void ReloadLinkedData()
	{
		if (DataBindingPage.ChartDataBinding.DataSource is DataSourceWebPartTable)
		{
			ChartWebPartDataStorage.TryLoad(dumpCustomSessionKey, ChartDataBindingHelper.GetCurrentUserCredentials(), out linkedData);
		}
		else if (DataBindingPage != null && DataBindingPage.ChartDataBinding != null && DataBindingPage.ChartDataBinding.DataSource != null)
		{
			DataTable metaData = DataBindingPage.ChartDataBinding.DataSource.MetaData;
			metaData.Locale = SPContext.Current.Web.Locale;
			if (metaData.DataSet != null)
			{
				linkedData = metaData.DataSet;
				return;
			}
			linkedData = new DataSet();
			linkedData.Locale = SPContext.Current.Web.Locale;
			linkedData.Tables.Add(metaData);
		}
	}

	private void BindTableList()
	{
		if (linkedData == null)
		{
			ReloadLinkedData();
		}
		if (linkedData == null)
		{
			return;
		}
		ddlTable.Items.Clear();
		foreach (DataTable table in linkedData.Tables)
		{
			ddlTable.Items.Add(table.TableName);
		}
		trTable.Visible = ddlTable.Items.Count > 1;
	}

	private void BindLists()
	{
		if (linkedData == null)
		{
			ReloadLinkedData();
		}
		if (linkedData == null || linkedData.Tables[ddlTable.SelectedValue] == null)
		{
			return;
		}
		ddlSeries.Items.Clear();
		foreach (Series item in DataBindingPage.ChartWebPart.Chart.Series)
		{
			ddlSeries.Items.Add(item.Name);
		}
	}

	private void updateSeriesList()
	{
		int count = ddlSeries.Items.Count;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			if (pnlBindingSeriesInfo.Controls[i] is BindingSeriesInfo bindingSeriesInfo)
			{
				ListItem listItem = ddlSeries.Items[i];
				string text = (ddlSeries.Items[i].Value = bindingSeriesInfo.SeriesName);
				listItem.Text = text;
			}
		}
	}

	private void CreateSeriesControls(int controlsCount)
	{
		for (int i = 0; i < controlsCount; i = checked(i + 1))
		{
			CreateSeriesControl(i);
		}
	}

	private void CreateSeriesControl(int index)
	{
		BindingSeriesInfo bindingSeriesInfo = (BindingSeriesInfo)LoadControl("BindingSeriesInfo.ascx");
		bindingSeriesInfo.ID = "SeriesInfo" + index.ToString(CultureInfo.InvariantCulture);
		pnlBindingSeriesInfo.Controls.Add(bindingSeriesInfo);
		BindingFieldInfo bindingFieldInfo = (BindingFieldInfo)LoadControl("BindingFieldInfo.ascx");
		bindingFieldInfo.ID = "FieldInfo" + index.ToString(CultureInfo.InvariantCulture);
		pnlBindingFieldInfo.Controls.Add(bindingFieldInfo);
	}

	private void BindSeriesControls()
	{
		if (linkedData == null)
		{
			ReloadLinkedData();
		}
		if (linkedData == null || linkedData.Tables[ddlTable.SelectedValue] == null)
		{
			return;
		}
		foreach (BindingSeriesInfo control in pnlBindingSeriesInfo.Controls)
		{
			control.BindLists(DataBindingPage.ChartWebPart.Chart);
		}
		int num = 0;
		foreach (BindingFieldInfo control2 in pnlBindingFieldInfo.Controls)
		{
			IDictionary<string, string> columnMapping = DataBindingPage.ChartDataBinding.DataSource.ColumnMapping;
			control2.BindLists(linkedData.Tables[ddlTable.SelectedValue], checked(num++), columnMapping);
		}
	}

	private void LoadSeriesControls()
	{
		if (linkedData == null)
		{
			ReloadLinkedData();
		}
		if (linkedData == null || linkedData.Tables[ddlTable.SelectedValue] == null)
		{
			return;
		}
		int num = 0;
		checked
		{
			foreach (BindingSeriesInfo control in pnlBindingSeriesInfo.Controls)
			{
				if (num < DataBindingPage.ChartWebPart.Chart.Series.Count)
				{
					control.LoadUI(DataBindingPage.ChartWebPart.Chart.Series[num++]);
				}
			}
			num = 0;
			foreach (BindingFieldInfo control2 in pnlBindingFieldInfo.Controls)
			{
				if (num < DataBindingPage.ChartDataBinding.SeriesBindings.Count)
				{
					control2.LoadUI(DataBindingPage.ChartDataBinding.SeriesBindings[num++]);
				}
			}
		}
	}

	protected static string GetResourceEncodedForEcmaScript(string resourceKey, string resourceName)
	{
		return SPHttpUtility.EcmaScriptStringLiteralEncode(ResourceHelper.GetMossChartGlobalResource("Binding_ascx_" + resourceKey + "_" + resourceName));
	}

	protected static string GetResourceEncodedForHtml(string resourceKey, string resourceName)
	{
		return SPHttpUtility.HtmlEncode(ResourceHelper.GetMossChartGlobalResource("Binding_ascx_" + resourceKey + "_" + resourceName));
	}
}
