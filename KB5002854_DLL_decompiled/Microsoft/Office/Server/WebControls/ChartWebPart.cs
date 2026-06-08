using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Internal.Charting.Data;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.Office.Server.Internal.Charting.WebParts.Resources;
using Microsoft.Office.Server.WebControls.Charting;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Guid("875D1044-C0CF-4244-8865-D2A0039C2A49")]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxItem(false)]
public class ChartWebPart : Microsoft.Office.Server.WebControls.Charting.WebPart, ISerializable, IDesignTimeHtmlProvider, IWebPartTable
{
	private static readonly string imageUrl = Constant.Path.TempUrl + "/ChartPic_#SEQ(300,3)";

	private Chart storedDesignModeChart;

	private Chart renderModeChart;

	private HtmlGenericControl toolbarHtml = new HtmlGenericControl();

	private HtmlInputHidden hidProcessKey = new HtmlInputHidden();

	private ChartEditorPartPreview editorPartPreview;

	private ChartEditorPartGeneral editorPartGeneral;

	private ChartEditorPartSeries editorPartSeries;

	private ChartEditorPartChartArea editorPartChartArea;

	private ChartEditorPartLegend editorPartLegend;

	private ChartEditorPartOptions editorPartOptions;

	private bool isCustomized;

	private ChartTheme designerChartTheme;

	private string designerTemplateId = "";

	private bool alignDataPointsByAxisLabel;

	private string action;

	private string actionProcessKey;

	private string actionCustomSesionKey;

	private DataSet actionResult;

	private DataTable providerTable;

	private ArrayList tableCallback = new ArrayList();

	private string chartXml;

	public static string LayoutsUrl => Constant.Path.LayoutsUrl;

	public static string WebUIUrl => Constant.Path.WebUIUrl;

	public static string TempUrl => Constant.Path.TempUrl;

	public static string ImageUrl => imageUrl;

	public static string WebControlResourcesUrl => Constant.Path.WebControlResourcesUrl;

	private Chart designModeChart
	{
		get
		{
			if (!string.IsNullOrEmpty(chartXml))
			{
				using (StringReader reader = new StringReader(chartXml))
				{
					storedDesignModeChart.Serializer.SerializableContent = "*.*";
					storedDesignModeChart.Serializer.NonSerializableContent = "*.ImageResolution";
					storedDesignModeChart.Serializer.Load(reader);
				}
				chartXml = null;
			}
			return storedDesignModeChart;
		}
		set
		{
			storedDesignModeChart = value;
			chartXml = null;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[XmlIgnore]
	public Chart Chart
	{
		get
		{
			return designModeChart;
		}
		set
		{
			designModeChart = value;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[XmlIgnore]
	public Chart RenderChart => renderModeChart;

	[Browsable(false)]
	[Personalizable(PersonalizationScope.User)]
	[XmlElement]
	public bool IsCustomized
	{
		get
		{
			if (!isCustomized)
			{
				return !string.IsNullOrEmpty(designerTemplateId);
			}
			return true;
		}
		set
		{
			isCustomized = value;
		}
	}

	[Browsable(false)]
	[Personalizable(PersonalizationScope.User)]
	[XmlElement]
	public string DesignerTemplateId
	{
		get
		{
			return designerTemplateId;
		}
		set
		{
			designerTemplateId = value;
		}
	}

	[Browsable(false)]
	[Personalizable(PersonalizationScope.User)]
	[XmlElement]
	public string ChartXml
	{
		get
		{
			using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			designModeChart.Serializer.Content = SerializationContents.All;
			designModeChart.Serializer.NonSerializableContent = "";
			designModeChart.Serializer.Save(stringWriter);
			return stringWriter.ToString();
		}
		set
		{
			chartXml = value;
		}
	}

	[Browsable(false)]
	[Personalizable(PersonalizationScope.User)]
	[XmlElement]
	public ChartTheme DesignerChartTheme
	{
		get
		{
			return designerChartTheme;
		}
		set
		{
			designerChartTheme = value;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	internal ChartEditorPartPreview EditorPartPreview => editorPartPreview;

	[Browsable(false)]
	[XmlIgnore]
	internal ChartEditorPartGeneral EditorPartGeneral => editorPartGeneral;

	[Browsable(false)]
	[XmlIgnore]
	internal ChartEditorPartSeries EditorPartSeries => editorPartSeries;

	[Browsable(false)]
	[XmlIgnore]
	internal ChartEditorPartChartArea EditorPartChartArea => editorPartChartArea;

	[Browsable(false)]
	[XmlIgnore]
	internal ChartEditorPartLegend EditorPartLegend => editorPartLegend;

	[Browsable(false)]
	[XmlIgnore]
	internal ChartEditorPartOptions EditorPartOptions => editorPartOptions;

	[Browsable(false)]
	[XmlIgnore]
	public string ProcessKey
	{
		get
		{
			if (hidProcessKey != null && !string.IsNullOrEmpty(hidProcessKey.Value))
			{
				return hidProcessKey.Value;
			}
			return Context.Request[hidProcessKey.Name];
		}
	}

	[XmlIgnore]
	public string SiteSpecificWebUIUrl => base.SiteUrl + Constant.Path.ContextLayoutsFolder + "/Chart/WebUI";

	[Browsable(false)]
	[Personalizable(PersonalizationScope.User)]
	[XmlElement]
	public bool AlignDataPointsByAxisLabel
	{
		get
		{
			return alignDataPointsByAxisLabel;
		}
		set
		{
			alignDataPointsByAxisLabel = value;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public PropertyDescriptorCollection Schema
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return TypeDescriptor.GetProperties(providerTable.DefaultView[0]);
		}
	}

	public override WebPartVerbCollection Verbs
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			List<WebPartVerb> list = new List<WebPartVerb>();
			if (DoesUserHaveAdminRights())
			{
				WebPartVerb webPartVerb = new WebPartVerb("vWizardList", miWizardList_Click);
				webPartVerb.Text = GlobalResources.WizardList;
				list.Add(webPartVerb);
				webPartVerb = new WebPartVerb("vCustomizeChart", miCustomizeChart_Click);
				webPartVerb.Text = GlobalResources.CustomizeYourChart;
				webPartVerb.ImageUrl = string.Format(CultureInfo.InvariantCulture, "{0}/images/WizardCustomizeChart16.gif", new object[1] { WebUIUrl });
				list.Add(webPartVerb);
				webPartVerb = new WebPartVerb("vConnectToData", miConnectToData_Click);
				webPartVerb.Text = GlobalResources.ConnectToData;
				webPartVerb.ImageUrl = string.Format(CultureInfo.InvariantCulture, "{0}/images/WizardConnectToData16.gif", new object[1] { WebUIUrl });
				list.Add(webPartVerb);
				webPartVerb = new WebPartVerb("vAdvancedProperties", miAdvancedProperties_Click);
				webPartVerb.Text = GlobalResources.AdvancedProperties;
				webPartVerb.ImageUrl = string.Format(CultureInfo.InvariantCulture, "{0}/images/WizardAdvancedProperties16.gif", new object[1] { WebUIUrl });
				list.Add(webPartVerb);
				if (!base.ShowToolbar)
				{
					webPartVerb = new WebPartVerb("vShowHideToolbar", miShowHideToolbar_Click);
					webPartVerb.Text = (base.ShowToolbar ? GlobalResources.HideToolbar : GlobalResources.ShowToolbar);
					list.Add(webPartVerb);
				}
			}
			return new WebPartVerbCollection(list);
		}
	}

	public ChartWebPart()
	{
		Initialize();
	}

	protected ChartWebPart(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		Verify.ArgumentNotNull(info, "info", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotNull(context, "context", 0u, ULSCat.msoulscat_mosschart);
		Initialize();
		designerTemplateId = info.GetString("designerTemplateId");
		designerChartTheme = (ChartTheme)info.GetValue("designerChartTheme", typeof(ChartTheme));
		ChartXml = info.GetString("chartXml");
	}

	protected virtual void Initialize()
	{
		designModeChart = new Chart();
		ChartHelper.AddDefaults(designModeChart);
		DesignerChartTheme = ChartTheme.BrightPastel;
		ChartGalleryHelper.ApplyAppearanceStyle(designModeChart, DesignerChartTheme.ToString());
		renderModeChart = new Chart();
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		Verify.ArgumentNotNull(info, "info", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotNull(context, "context", 0u, ULSCat.msoulscat_mosschart);
		base.GetObjectData(info, context);
		info.AddValue("designerTemplateId", designerTemplateId);
		info.AddValue("designerChartTheme", designerChartTheme);
		info.AddValue("chartXml", ChartXml);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		hidProcessKey.ID = "ProcessKey";
		Controls.Add(hidProcessKey);
		if (!Page.IsPostBack)
		{
			hidProcessKey.Value = Guid.NewGuid().ToString();
		}
		CreateToolbar();
		Controls.Add(toolbarHtml);
		if (!Page.IsPostBack)
		{
			initializeRenderChart(designModeChart, renderModeChart);
		}
		renderModeChart.ID = "RC";
		Controls.Add(renderModeChart);
		base.ErrorSummary.HeaderText = GlobalResources.ChartErrorSummaryHeaderText;
		Controls.Add(base.ErrorSummary);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		string text = Page.Request["wpaction"];
		string text2 = Page.Request["wpsk"];
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text.Trim()) && text2 == ID)
		{
			action = text;
			actionProcessKey = Page.Request["wizpk"];
			actionCustomSesionKey = Page.Request["wizcsk"];
		}
		_ = base.RealTimeInterval;
		_ = 0;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		toolbarHtml.Visible = DoesUserHaveAdminRights() && base.ShowToolbar;
		ChartHelper.FixKnownChartIssues(renderModeChart);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnProvidersReady()
	{
		PrepareRenderChart(designModeChart, renderModeChart);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		foreach (Control control in Controls)
		{
			try
			{
				control.RenderControl(writer);
			}
			catch (Exception exception)
			{
				base.ErrorSummary.AddException(exception);
			}
		}
		ProcessWebPartActions();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnUnload(EventArgs e)
	{
		base.OnUnload(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		return "<img src=\"" + Constant.Path.ContextLayoutsFolder + "/Chart/WebUI/Images/Templates/Standard/template_column3d.png\">";
	}

	private static void initializeRenderChart(Chart designtimeChart, Chart renderChart)
	{
		ChartHelper.CopyChartProperties(designtimeChart, renderChart);
		renderChart.ImageLocation = ImageUrl;
		renderChart.RenderType = RenderType.ImageTag;
	}

	public void PrepareRenderChart(Chart designtimeChart, Chart renderChart)
	{
		PrepareRenderChart(designtimeChart, renderChart, initialize: true);
	}

	public void PrepareRenderChart(Chart designtimeChart, Chart renderChart, bool initialize)
	{
		//IL_004c: Expected O, but got Unknown
		try
		{
			if (initialize)
			{
				initializeRenderChart(designtimeChart, renderChart);
			}
			BindData(designtimeChart, renderChart);
			if (AlignDataPointsByAxisLabel)
			{
				renderModeChart.AlignDataPointsByAxisLabel();
			}
			CreateProviderTableFromSeries();
			if (renderChart.Series.Count == 0)
			{
				renderChart.Titles.Add("No Data");
			}
		}
		catch (AuthenticationException ex)
		{
			AuthenticationException bdcAuthenticationException = ex;
			base.ErrorSummary.AddItem(ChartDataBindingHelper.GetAccessDeniedErrorString(bdcAuthenticationException));
		}
		catch (Exception exception)
		{
			base.ErrorSummary.AddException(exception);
		}
	}

	private void CreateProviderTableFromSeries()
	{
		checked
		{
			try
			{
				if (this.tableCallback.Count <= 0)
				{
					return;
				}
				providerTable = new DataTable();
				providerTable.Locale = SPContext.Current.Web.Locale;
				int num = renderModeChart.Series[0].Points.Count;
				foreach (Series item in renderModeChart.Series)
				{
					int count = item.Points.Count;
					if (count > num)
					{
						num = count;
					}
					DataColumn dataColumn = new DataColumn();
					dataColumn.DataType = ChartHelper.GetValueType(item.XValueType);
					dataColumn.ColumnName = item.ChartType.ToString() + "." + item.Name + ".x";
					providerTable.Columns.Add(dataColumn);
					int yValuesPerPoint = item.YValuesPerPoint;
					for (int i = 0; i < yValuesPerPoint; i++)
					{
						DataColumn dataColumn2 = new DataColumn();
						dataColumn2.DataType = ChartHelper.GetValueType(item.YValueType);
						dataColumn2.ColumnName = item.ChartType.ToString() + "." + item.Name + ".y" + i.ToString(CultureInfo.InvariantCulture);
						providerTable.Columns.Add(dataColumn2);
					}
				}
				for (int j = 0; j < num; j++)
				{
					DataRow dataRow = providerTable.NewRow();
					for (int k = 0; k < renderModeChart.Series.Count; k++)
					{
						Series series = renderModeChart.Series[k];
						if (j < series.Points.Count)
						{
							DataPoint dataPoint = series.Points[j];
							if (series.XValueType == ChartValueType.String)
							{
								dataRow[series.ChartType.ToString() + "." + series.Name + ".x"] = dataPoint.AxisLabel;
							}
							else if (series.XValueType == ChartValueType.DateTime)
							{
								dataRow[series.ChartType.ToString() + "." + series.Name + ".x"] = DateTime.FromOADate(dataPoint.XValue);
							}
							else
							{
								dataRow[series.ChartType.ToString() + "." + series.Name + ".x"] = dataPoint.XValue;
							}
							int yValuesPerPoint2 = series.YValuesPerPoint;
							for (int l = 0; l < yValuesPerPoint2; l++)
							{
								dataRow[series.ChartType.ToString() + "." + series.Name + ".y" + l.ToString(CultureInfo.InvariantCulture)] = dataPoint.YValues[l];
							}
						}
						else
						{
							dataRow[series.ChartType.ToString() + "." + series.Name + ".x"] = DBNull.Value;
							int yValuesPerPoint3 = series.YValuesPerPoint;
							for (int m = 0; m < yValuesPerPoint3; m++)
							{
								dataRow[series.ChartType.ToString() + "." + series.Name + ".y" + m.ToString(CultureInfo.InvariantCulture)] = DBNull.Value;
							}
						}
						if (k == renderModeChart.Series.Count - 1)
						{
							providerTable.Rows.Add(dataRow);
						}
					}
				}
				foreach (TableCallback item2 in this.tableCallback)
				{
					item2(providerTable.DefaultView);
				}
			}
			catch
			{
			}
		}
	}

	private void ProcessWebPartActions()
	{
		string text;
		if ((text = action) != null && text == "dumpdata")
		{
			DumpData();
			string text2 = ChartWebPartDataStorage.Save(actionResult, ChartDataBindingHelper.GetCurrentUserCredentials());
			Page.Response.Redirect(string.Format(CultureInfo.InvariantCulture, "{0}/WizardConnectToData.aspx?skey={1}&pkey={2}&csk={3}&dumpcsk={4}&stopRedirect=true&nextStep=3", SiteSpecificWebUIUrl, ID, actionProcessKey, actionCustomSesionKey, text2));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override Microsoft.Office.Server.Internal.Charting.Data.DataBinding CreateDataBinding()
	{
		return new ChartDataBinding();
	}

	public void BindData()
	{
		BindData(designModeChart, renderModeChart);
	}

	private void BindData(System.Web.UI.DataVisualization.Charting.Chart designtimeChart, System.Web.UI.DataVisualization.Charting.Chart renderChart)
	{
		if (base.DataBindings.Count == 0)
		{
			foreach (Series item in renderChart.Series)
			{
				ChartDataBindingHelper.BindSeriesToDesignTimeEnumerableData(designtimeChart, item);
			}
			return;
		}
		RemoveUnreferencedSeries(renderChart);
		int num = 0;
		foreach (ChartDataBinding dataBinding in base.DataBindings)
		{
			dataBinding.Bind(designtimeChart, renderChart, checked(num++));
		}
	}

	private void DumpData()
	{
		actionResult = new DataSet();
		actionResult.Locale = SPContext.Current.Web.Locale;
		foreach (ChartDataBinding dataBinding in base.DataBindings)
		{
			if (dataBinding.DataSource != null && dataBinding.DataSource is DataSourceWebPartTable && dataBinding.DataSource.Data is DataView dataView)
			{
				actionResult.Tables.Add(dataView.Table.Copy());
			}
		}
	}

	private bool IsSeriesReferenced(string seriesName)
	{
		foreach (ChartDataBinding dataBinding in base.DataBindings)
		{
			foreach (SeriesDataBinding seriesBinding in dataBinding.SeriesBindings)
			{
				if (seriesBinding.SeriesName.ToLower(CultureInfo.InvariantCulture) == seriesName.ToLower(CultureInfo.InvariantCulture))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void RemoveUnreferencedSeries(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		checked
		{
			for (int i = 0; i < chart.Series.Count; i++)
			{
				if (!IsSeriesReferenced(chart.Series[i].Name))
				{
					chart.Series.RemoveAt(i);
					i--;
				}
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override EditorPartCollection CreateEditorParts()
	{
		List<EditorPart> list = new List<EditorPart>();
		editorPartPreview = new ChartEditorPartPreview();
		editorPartPreview.ID = "ChartToolPartPreview";
		editorPartGeneral = new ChartEditorPartGeneral();
		editorPartGeneral.ID = "ChartToolPartGeneral";
		editorPartSeries = new ChartEditorPartSeries();
		editorPartSeries.ID = "ChartToolPartSeries";
		editorPartChartArea = new ChartEditorPartChartArea();
		editorPartChartArea.ID = "ChartToolPartChartArea";
		editorPartLegend = new ChartEditorPartLegend();
		editorPartLegend.ID = "ChartToolPartLegend";
		editorPartOptions = new ChartEditorPartOptions();
		editorPartOptions.ID = "ChartToolPartOptions";
		list.Add(editorPartPreview);
		list.Add(editorPartGeneral);
		list.Add(editorPartSeries);
		list.Add(editorPartChartArea);
		list.Add(editorPartLegend);
		list.Add(editorPartOptions);
		EditorPartCollection editorPartCollection = base.CreateEditorParts();
		foreach (EditorPart item in editorPartCollection)
		{
			list.Add(item);
		}
		return new EditorPartCollection(list);
	}

	private void CreateToolbar()
	{
		string text = "hoverActive=\"ms-SPLink ms-SpLinkButtonActive ms-hovercellactive\" hoverInactive=\"ms-SPLink ms-SpLinkButtonInActive ms-hovercellinactive\" class=\"ms-SPLink ms-SpLinkButtonInActive ms-hovercellinactive\"";
		toolbarHtml.TagName = "span";
		toolbarHtml.Attributes.Add("style", "width:100%;");
		toolbarHtml.InnerHtml = string.Format(CultureInfo.InvariantCulture, "\r\n                <table class=\"ms-menutoolbar\" border=\"0\" cellspacing=\"0\" cellpadding=\"2\" width=\"100%\">\r\n                   <tr>\r\n                      <td class=\"ms-toolbar\" nowrap=\"true\">\r\n                      </td>\r\n                      <td class=\"ms-toolbar\" nowrap='true'>\r\n                         <div {4} onmouseover='MMU_EcbTableMouseOverOut(this, true);'>\r\n                             <a tabindex=\"0\" style='cursor:hand;white-space:nowrap;' href=\"{3}/WizardList.aspx?skey={0}\" style=\"cursor:hand;\">{1}</a>\r\n                         </div>\r\n                      </td>\r\n                      <td class=\"ms-separator\"><img src=\"" + Constant.Path.ContextLayoutsFolder + "/images/blank.gif\" alt=\"\"></td>\r\n                      <td class=\"ms-toolbar\" nowrap='true'>\r\n                         <div {4} onmouseover='MMU_EcbTableMouseOverOut(this, true);'>\r\n\t\t\t\t\t\t\t<a tabindex=\"0\" style='cursor:hand;white-space:nowrap;' href=\"{3}/propertiesAdvanced.aspx?skey={0}\" style=\"cursor:hand;\">{2}</a>\r\n                         </div>\r\n                      </td>\r\n\t\t\t\t\t  <td width=\"99%\" class=\"ms-toolbar\" nowrap><IMG SRC=" + Constant.Path.ContextLayoutsFolder + "/images/blank.gif\" width=1 height=18 alt=\"\"></td>\r\n                   </tr>\r\n\t            </table>", ID, GlobalResources.WizardList, GlobalResources.AdvancedProperties, SiteSpecificWebUIUrl, text);
	}

	private void miWizardList_Click(object sender, EventArgs args)
	{
		Page.Response.Redirect(string.Format(CultureInfo.InvariantCulture, "{0}/WizardList.aspx?skey={1}", new object[2] { SiteSpecificWebUIUrl, ID }));
	}

	private void miAdvancedProperties_Click(object sender, EventArgs args)
	{
		Page.Response.Redirect(string.Format(CultureInfo.InvariantCulture, "{0}/propertiesAdvanced.aspx?skey={1}", new object[2] { SiteSpecificWebUIUrl, ID }));
	}

	private void miCustomizeChart_Click(object sender, EventArgs args)
	{
		Page.Response.Redirect(string.Format(CultureInfo.InvariantCulture, "{0}/WizardCustomizeChart.aspx?skey={1}", new object[2] { SiteSpecificWebUIUrl, ID }));
	}

	private void miConnectToData_Click(object sender, EventArgs args)
	{
		Page.Response.Redirect(string.Format(CultureInfo.InvariantCulture, "{0}/WizardConnectToData.aspx?skey={1}", new object[2] { SiteSpecificWebUIUrl, ID }));
	}

	private void miShowHideToolbar_Click(object sender, EventArgs args)
	{
		base.ShowToolbar = !base.ShowToolbar;
		SetPersonalizationDirty();
	}

	internal string GetUrl()
	{
		if (Page == null)
		{
			return "";
		}
		if (Page.Request.Url.AbsoluteUri.Length == 0)
		{
			return "";
		}
		if (Page.Request.Url.Query.Length == 0)
		{
			return Page.Request.Url.AbsoluteUri;
		}
		return Page.Request.Url.AbsoluteUri.Remove(checked(Page.Request.Url.AbsoluteUri.Length - Page.Request.Url.Query.Length));
	}

	private static bool DoesUserHaveAdminRights()
	{
		return ((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions((SPBasePermissions)4);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void GetTableData(TableCallback callback)
	{
		if (tableCallback.LastIndexOf(callback) < 0)
		{
			tableCallback.Add(callback);
		}
	}

	[ConnectionProvider("Table", "TableProvider", typeof(TableProviderConnectionPoint), AllowsMultipleConnections = true)]
	public IWebPartTable GetConnectionInterface()
	{
		return this;
	}
}
