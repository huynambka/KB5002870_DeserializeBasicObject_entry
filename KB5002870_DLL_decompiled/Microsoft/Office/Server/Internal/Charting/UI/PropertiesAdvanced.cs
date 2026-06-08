using System;
using System.Collections.Specialized;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Data;
using Microsoft.Office.Server.Internal.Charting.UI.Resources;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class PropertiesAdvanced : UserControl, IHasLocalResources
{
	private class DummyClass
	{
	}

	protected string STORAGE__CHARTPART_PATH = "CWP-ChartPartPath";

	protected string STORAGE__COLLECTION_ITEM_NAME = "CWP-CollectionItemName";

	protected Literal litHeader;

	protected DropDownList dropDownListCollectionItems;

	protected ImageButton imageButtonNew;

	protected ImageButton imageButtonDelete;

	protected AddItemControl addItemControl;

	protected PropertyGrid chartPropertyGrid;

	protected HtmlInputHidden hidProcessKey;

	protected Microsoft.Office.Server.WebControls.Chart chartPreview;

	protected UpdatePanel chartPreviewUpdatePanel;

	private string processKey;

	private StringCollection hiddenCategoriesOfChart = new StringCollection();

	private StringCollection hiddenPropertiesOfChart = new StringCollection();

	private StringCollection dynamicPropertiesOfChart = new StringCollection();

	private StringCollection hiddenCategoriesOfAnnotations = new StringCollection();

	private StringCollection hiddenPropertiesOfAnnotations = new StringCollection();

	private StringCollection hiddenCategoriesOfChartAreas = new StringCollection();

	private StringCollection hiddenPropertiesOfChartAreas = new StringCollection();

	private StringCollection hiddenCategoriesOfLegends = new StringCollection();

	private StringCollection hiddenPropertiesOfLegends = new StringCollection();

	private StringCollection hiddenCategoriesOfSeries = new StringCollection();

	private StringCollection hiddenPropertiesOfSeries = new StringCollection();

	private StringCollection hiddenValuesOfSeries = new StringCollection();

	private StringCollection dynamicPropertiesOfSeries = new StringCollection();

	private StringCollection hiddenPropertiesOfTitles = new StringCollection();

	private StringCollection dynamicPropertiesOfUI = new StringCollection();

	private StringCollection hiddenPropertiesOfUI = new StringCollection();

	private PropertiesAdvancedPage currentPropertiesAdvancedPage;

	public string SelectedChartPartPath
	{
		get
		{
			return GetStringProperty(STORAGE__CHARTPART_PATH);
		}
		set
		{
			SetStringProperty(STORAGE__CHARTPART_PATH, value);
		}
	}

	private PropertiesAdvancedPage currentPage
	{
		get
		{
			if (currentPropertiesAdvancedPage == null)
			{
				currentPropertiesAdvancedPage = (PropertiesAdvancedPage)(object)Page;
			}
			return currentPropertiesAdvancedPage;
		}
	}

	public string ProcessKey
	{
		get
		{
			return processKey;
		}
		set
		{
			processKey = value;
		}
	}

	private string SelectedCollectionItemName
	{
		get
		{
			return GetStringProperty(STORAGE__COLLECTION_ITEM_NAME);
		}
		set
		{
			SetStringProperty(STORAGE__COLLECTION_ITEM_NAME, value);
		}
	}

	private ChartWebPart ChartWebPart => ((PropertiesAdvancedPage)(object)Page).ChartWebPart;

	private Microsoft.Office.Server.WebControls.Chart DesignerChart => ((PropertiesAdvancedPage)(object)Page).DesignerChart;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Invalid comparison between Unknown and I8
		base.OnLoad(e);
		chartPropertyGrid.IsScrollable = Page.Request.Browser.Browser == "IE";
		chartPropertyGrid.ValueSet += chartPropertyGrid_ValueSet;
		hiddenCategoriesOfChart.AddRange(new string[8] { "Accessibility", "Animation", "Behavior", "Chart", "Data", "Map", "User Interface", "ViewState" });
		hiddenPropertiesOfChart.AddRange(new string[6] { "ID", "ImageStorageMode", "PaletteCustomColors", "ImageType", "RenderType", "CssClass" });
		dynamicPropertiesOfChart.AddRange(new string[2] { "Height", "Width" });
		hiddenCategoriesOfAnnotations.Add("Anchor/Axes");
		hiddenPropertiesOfAnnotations.AddRange(new string[2] { "AnchorDataPoint", "Name" });
		hiddenCategoriesOfChartAreas.AddRange(new string[2] { "Axes", "DataView" });
		hiddenPropertiesOfChartAreas.AddRange(new string[2] { "Name", "CustomLabels" });
		hiddenCategoriesOfLegends.AddRange(new string[2] { "CellColumns", "Misc" });
		hiddenPropertiesOfLegends.Add("CustomItems");
		hiddenCategoriesOfSeries.AddRange(new string[3] { "DataSource", "FinancialMarkers", "EmptyPoints" });
		hiddenPropertiesOfSeries.AddRange(new string[2] { "Name", "Points" });
		hiddenValuesOfSeries.AddRange(new string[4] { "Type.Renko", "Type.ThreeLineBreak", "Type.Kagi", "Type.PointAndFigure" });
		dynamicPropertiesOfSeries.AddRange(new string[1] { "Type" });
		hiddenPropertiesOfTitles.Add("Name");
		dynamicPropertiesOfUI.AddRange(new string[1] { "Enabled" });
		hiddenPropertiesOfUI.AddRange(new string[2] { "Items", "AllowMouseMoving" });
		if (!string.IsNullOrEmpty(((PropertiesAdvancedPage)(object)Page).ChartWebPartUrl))
		{
			SPFile file = SPContext.Current.Web.GetFile(((PropertiesAdvancedPage)(object)Page).ChartWebPartUrl);
			if (file != null && (long)(file.EffectiveRawPermissions & 0x40000) == 0)
			{
				hiddenPropertiesOfChart.Add("AllowUnsafeImageMapUrls");
			}
		}
		if (!base.IsPostBack)
		{
			addItemControl.Items.Add(new ListItem("Line Annotation", "LineAnnotation"));
			addItemControl.Items.Add(new ListItem("Vertical Line Annotation", "VerticalLineAnnotation"));
			addItemControl.Items.Add(new ListItem("Horizontal Line Annotation", "HorizontalLineAnnotation"));
			addItemControl.Items.Add(new ListItem("Text Annotation", "TextAnnotation"));
			addItemControl.Items.Add(new ListItem("Rectangle Annotation", "RectangleAnnotation"));
			addItemControl.Items.Add(new ListItem("Ellipse Annotation", "EllipseAnnotation"));
			addItemControl.Items.Add(new ListItem("Arrow Annotation", "ArrowAnnotation"));
			addItemControl.Items.Add(new ListItem("Border 3D Annotation", "Border3DAnnotation"));
			addItemControl.Items.Add(new ListItem("Callout Annotation", "CalloutAnnotation"));
			addItemControl.Items.Add(new ListItem("Image Annotation", "ImageAnnotation"));
			addItemControl.ListHeight = new Unit(145);
			imageButtonDelete.Attributes["onmousedown"] = "this.src = 'Images/Buttons/minus_down.gif';";
			imageButtonDelete.Attributes["onmouseup"] = "this.src = 'Images/Buttons/minus_over.gif';";
			imageButtonDelete.Attributes["onmouseover"] = "this.src = 'Images/Buttons/minus_over.gif';";
			imageButtonDelete.Attributes["onmouseout"] = "this.src = 'Images/Buttons/minus_out.gif';";
			imageButtonNew.Attributes["onmousedown"] = "this.src = 'Images/Buttons/plus_down.gif';";
			imageButtonNew.Attributes["onmouseup"] = "this.src = 'Images/Buttons/plus_over.gif';";
			imageButtonNew.Attributes["onmouseover"] = "this.src = 'Images/Buttons/plus_over.gif';";
			imageButtonNew.Attributes["onmouseout"] = "this.src = 'Images/Buttons/plus_out.gif';";
		}
		if (base.IsPostBack && !Page.IsCallback)
		{
			SelectedCollectionItemName = dropDownListCollectionItems.SelectedValue;
		}
		if (Page.IsCallback)
		{
			string selectedChartPartPath = SelectedChartPartPath;
			SelectedCollectionItemName = SetupCollectionItemCombo(selectedChartPartPath, SelectedCollectionItemName, DesignerChart);
			if (chartPropertyGrid.SelectedObject == null)
			{
				chartPropertyGrid.SelectedObject = GetSelectedChartPart(DesignerChart, selectedChartPartPath, SelectedCollectionItemName);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (!Page.IsCallback)
		{
			string selectedChartPartPath = SelectedChartPartPath;
			SelectedCollectionItemName = SetupCollectionItemCombo(selectedChartPartPath, SelectedCollectionItemName, DesignerChart);
			if (chartPropertyGrid.SelectedObject == null)
			{
				chartPropertyGrid.SelectedObject = GetSelectedChartPart(DesignerChart, selectedChartPartPath, SelectedCollectionItemName);
			}
			litHeader.Text = SPHttpUtility.NoEncode(ResourceHelper.GetMossChartGlobalResource("propertiesAdvanced_ascx_litHeader_" + selectedChartPartPath.Replace(".", "_") + "_Text"));
			ChartWebPart.PrepareRenderChart(DesignerChart, chartPreview);
		}
		ChartHelper.FixKnownChartIssues(chartPreview);
	}

	private void SaveChart(Microsoft.Office.Server.WebControls.Chart chart)
	{
		((PropertiesAdvancedPage)(object)Page).SaveChart(chart);
	}

	private void LoadChart(Microsoft.Office.Server.WebControls.Chart chart)
	{
		((PropertiesAdvancedPage)(object)Page).LoadChart(chart);
	}

	private void SaveChartDataBindings()
	{
		((PropertiesAdvancedPage)(object)Page).SaveChartDataBindings(ChartWebPart.DataBindings);
	}

	private string SetupCollectionItemCombo(string selectedPropertyPath, string selectedCollectionItem, System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		bool flag = false;
		bool visible = true;
		bool flag2 = true;
		bool flag3 = false;
		bool flag4 = false;
		bool visible2 = false;
		dropDownListCollectionItems.Items.Clear();
		switch (selectedPropertyPath)
		{
		case "Annotations":
			flag3 = true;
			flag4 = true;
			if (chart.Annotations.Count > 0)
			{
				flag = true;
				visible2 = true;
				foreach (Annotation annotation in chart.Annotations)
				{
					dropDownListCollectionItems.Items.Add(new ListItem(annotation.Name, annotation.Name));
				}
			}
			else
			{
				flag2 = false;
				dropDownListCollectionItems.Items.Add(new ListItem(ResourceHelper.GetMossChartGlobalResource("propertiesAdvanced_aspx_dropDownListCollectionItems_NoAnnotationsMessage"), string.Empty));
			}
			chartPropertyGrid.ExcludedCategories = hiddenCategoriesOfAnnotations;
			chartPropertyGrid.ExcludedProperties = hiddenPropertiesOfAnnotations;
			break;
		case "ChartAreas":
			flag3 = true;
			if (chart.ChartAreas.Count > 0)
			{
				flag = true;
				if (chart.ChartAreas.Count > 1)
				{
					visible2 = true;
				}
				foreach (ChartArea chartArea in chart.ChartAreas)
				{
					dropDownListCollectionItems.Items.Add(chartArea.Name);
					for (int i = 0; i < 4; i = checked(i + 1))
					{
						ListItem listItem = new ListItem();
						listItem.Text = base.Server.HtmlDecode("&nbsp;&nbsp;&nbsp;") + chartArea.Axes[i].Name;
						listItem.Value = chartArea.Name + ".Axes." + i;
						dropDownListCollectionItems.Items.Add(listItem);
						if (listItem.Value == selectedCollectionItem)
						{
							visible2 = false;
						}
					}
				}
			}
			else
			{
				flag2 = false;
				dropDownListCollectionItems.Items.Add(new ListItem(ResourceHelper.GetMossChartGlobalResource("propertiesAdvanced_aspx_dropDownListCollectionItems_NoChartAreasMessage"), string.Empty));
			}
			chartPropertyGrid.ExcludedCategories = hiddenCategoriesOfChartAreas;
			chartPropertyGrid.ExcludedProperties = hiddenPropertiesOfChartAreas;
			break;
		case "Legends":
			flag3 = true;
			if (chart.Legends.Count > 0)
			{
				flag = (visible2 = true);
				foreach (Legend legend in chart.Legends)
				{
					dropDownListCollectionItems.Items.Add(legend.Name);
				}
			}
			else
			{
				flag2 = false;
				dropDownListCollectionItems.Items.Add(new ListItem(ResourceHelper.GetMossChartGlobalResource("propertiesAdvanced_aspx_dropDownListCollectionItems_NoLegendsMessage"), string.Empty));
			}
			chartPropertyGrid.ExcludedCategories = hiddenCategoriesOfLegends;
			chartPropertyGrid.ExcludedProperties = hiddenPropertiesOfLegends;
			break;
		case "Series":
			flag3 = true;
			if (chart.Series.Count > 0)
			{
				flag = (visible2 = true);
				foreach (Series item in chart.Series)
				{
					dropDownListCollectionItems.Items.Add(item.Name);
					ListItem listItem2 = new ListItem();
					listItem2.Text = base.Server.HtmlDecode("&nbsp;&nbsp;&nbsp;Empty Point Style");
					listItem2.Value = item.Name + ".EmptyPointStyle";
					dropDownListCollectionItems.Items.Add(listItem2);
					if (listItem2.Value == selectedCollectionItem)
					{
						visible2 = false;
					}
				}
			}
			else
			{
				flag2 = false;
				dropDownListCollectionItems.Items.Add(new ListItem(ResourceHelper.GetMossChartGlobalResource("propertiesAdvanced_aspx_dropDownListCollectionItems_NoSeriesMessage"), string.Empty));
			}
			chartPropertyGrid.ExcludedCategories = hiddenCategoriesOfSeries;
			chartPropertyGrid.ExcludedProperties = hiddenPropertiesOfSeries;
			chartPropertyGrid.ExcludedValues = hiddenValuesOfSeries;
			chartPropertyGrid.DynamicProperties = dynamicPropertiesOfSeries;
			if (chart.Series.Count < 2)
			{
				visible2 = false;
			}
			break;
		case "Titles":
			flag3 = true;
			if (chart.Titles.Count > 0)
			{
				flag = (visible2 = true);
				foreach (Title title in chart.Titles)
				{
					dropDownListCollectionItems.Items.Add(title.Name);
				}
			}
			else
			{
				flag2 = false;
				dropDownListCollectionItems.Items.Add(new ListItem(ResourceHelper.GetMossChartGlobalResource("propertiesAdvanced_aspx_dropDownListCollectionItems_NoTitlesMessage"), string.Empty));
			}
			chartPropertyGrid.ExcludedProperties = hiddenPropertiesOfTitles;
			break;
		case "UI.Toolbar":
			visible = false;
			chartPropertyGrid.ExcludedProperties = hiddenPropertiesOfUI;
			chartPropertyGrid.DynamicProperties = dynamicPropertiesOfUI;
			break;
		case "UI.ContextMenu":
			visible = false;
			chartPropertyGrid.ExcludedProperties = hiddenPropertiesOfUI;
			chartPropertyGrid.DynamicProperties = dynamicPropertiesOfUI;
			break;
		default:
			visible = false;
			chartPropertyGrid.ExcludedCategories = hiddenCategoriesOfChart;
			chartPropertyGrid.ExcludedProperties = hiddenPropertiesOfChart;
			chartPropertyGrid.DynamicProperties = dynamicPropertiesOfChart;
			break;
		case "PaletteCustomColors":
			break;
		}
		string result = string.Empty;
		if (flag)
		{
			ListItem listItem3 = dropDownListCollectionItems.Items.FindByValue(selectedCollectionItem);
			if (listItem3 != null)
			{
				dropDownListCollectionItems.SelectedIndex = dropDownListCollectionItems.Items.IndexOf(listItem3);
				result = selectedCollectionItem;
			}
			else
			{
				dropDownListCollectionItems.SelectedIndex = 0;
				result = dropDownListCollectionItems.SelectedValue;
			}
		}
		dropDownListCollectionItems.Visible = visible;
		imageButtonNew.Visible = flag3 && !flag4;
		addItemControl.Visible = flag3 && flag4;
		imageButtonDelete.Visible = visible2;
		if (!flag2)
		{
			chartPropertyGrid.SelectedObject = new DummyClass();
		}
		return result;
	}

	private static object GetSelectedChartPart(Microsoft.Office.Server.WebControls.Chart chart, string selectedPropertyPath, string selectedCollectionItem)
	{
		string text = selectedPropertyPath + "." + ((selectedCollectionItem != null) ? selectedCollectionItem : string.Empty);
		if (string.IsNullOrEmpty(text) || text == "Chart.")
		{
			return chart;
		}
		PropertyHelper propertyHelper = new PropertyHelper();
		object propertyByReflection = propertyHelper.GetPropertyByReflection(chart, text);
		if (propertyByReflection != null)
		{
			return propertyByReflection;
		}
		return chart;
	}

	private void CreateNewChartPart(Microsoft.Office.Server.WebControls.Chart chart, string chartPartPath)
	{
		CreateNewChartPart(chart, chartPartPath, null);
	}

	private void CreateNewChartPart(Microsoft.Office.Server.WebControls.Chart chart, string chartPartPath, string partType)
	{
		checked
		{
			switch (chartPartPath)
			{
			default:
				return;
			case "ChartAreas":
			{
				ChartArea chartArea = new ChartArea();
				chart.ChartAreas.Add(chartArea);
				SelectedCollectionItemName = chartArea.Name;
				break;
			}
			case "Series":
			{
				if (chart.ChartAreas.Count == 0)
				{
					return;
				}
				SeriesChartType seriesChartType = SeriesChartType.Column;
				string name2 = chart.ChartAreas[chart.ChartAreas.Count - 1].Name;
				Series series = new Series();
				if (chart.Series.Count > 0)
				{
					Series series2 = chart.Series[chart.Series.Count - 1];
					name2 = chart.ChartAreas[series2.ChartArea].Name;
					seriesChartType = series2.ChartType;
					ChartDataBindingHelper.CopySeriesProperties(series2, series);
					if (!ChartHelper.IsNewChartTypeCompatible(chart, series2.ChartArea, seriesChartType))
					{
						ChartArea chartArea2 = new ChartArea();
						chart.ChartAreas.Add(chartArea2);
						name2 = chartArea2.Name;
					}
				}
				series.ChartType = seriesChartType;
				series.ChartArea = name2;
				chart.Series.Add(series);
				SelectedCollectionItemName = series.Name;
				break;
			}
			case "Legends":
			{
				Legend legend = new Legend();
				chart.Legends.Add(legend);
				SelectedCollectionItemName = legend.Name;
				break;
			}
			case "Titles":
			{
				Title title = new Title();
				chart.Titles.Add(title);
				string selectedCollectionItemName = (title.Text = title.Name);
				SelectedCollectionItemName = selectedCollectionItemName;
				break;
			}
			case "Annotations":
			{
				if (partType == null)
				{
					partType = "TextAnnotation";
				}
				Annotation annotation = null;
				switch (partType)
				{
				case "LineAnnotation":
				{
					annotation = new LineAnnotation();
					Annotation annotation3 = annotation;
					double width2 = (annotation.Height = 25.0);
					annotation3.Width = width2;
					break;
				}
				case "VerticalLineAnnotation":
					annotation = new VerticalLineAnnotation();
					annotation.Height = 25.0;
					break;
				case "HorizontalLineAnnotation":
					annotation = new HorizontalLineAnnotation();
					annotation.Width = 25.0;
					break;
				case "TextAnnotation":
					annotation = new TextAnnotation();
					break;
				case "RectangleAnnotation":
					annotation = new RectangleAnnotation();
					break;
				case "EllipseAnnotation":
					annotation = new EllipseAnnotation();
					break;
				case "ArrowAnnotation":
				{
					annotation = new ArrowAnnotation();
					Annotation annotation2 = annotation;
					double width = (annotation.Height = 25.0);
					annotation2.Width = width;
					break;
				}
				case "Border3DAnnotation":
					annotation = new Border3DAnnotation();
					break;
				case "CalloutAnnotation":
					annotation = new CalloutAnnotation();
					break;
				case "ImageAnnotation":
					annotation = new ImageAnnotation();
					break;
				}
				if (annotation != null)
				{
					Annotation annotation4 = annotation;
					double x = (annotation.Y = 0.0);
					annotation4.X = x;
					chart.Annotations.Add(annotation);
					SelectedCollectionItemName = annotation.Name;
					if (annotation is TextAnnotation textAnnotation)
					{
						textAnnotation.Text = annotation.Name;
					}
				}
				break;
			}
			}
			SaveChart(chart);
		}
	}

	private void DeleteChartPart(Microsoft.Office.Server.WebControls.Chart chart, string chartPartPath, string item)
	{
		checked
		{
			switch (chartPartPath)
			{
			default:
				return;
			case "Annotations":
			{
				Annotation annotation = chart.Annotations.FindByName(item);
				if (annotation != null)
				{
					chart.Annotations.Remove(annotation);
				}
				break;
			}
			case "ChartAreas":
			{
				for (int num3 = chart.ChartAreas.Count - 1; num3 > -1; num3--)
				{
					if (chart.ChartAreas[num3].Name == item)
					{
						if (IsChartAreaRemovable(chart.ChartAreas[num3], chart))
						{
							chart.ChartAreas.RemoveAt(num3);
						}
						else
						{
							base.Response.Write("<script language=\"javascript\">alert('This Chart Area cannot be deleted, because there are Series, Legends or Titles associated to it!');</script>");
						}
						break;
					}
				}
				break;
			}
			case "Series":
			{
				Series series = chart.Series[item];
				foreach (Microsoft.Office.Server.Internal.Charting.Data.DataBinding dataBinding in ChartWebPart.DataBindings)
				{
					if (dataBinding is ChartDataBinding { SeriesBindings: var seriesBindings })
					{
						SeriesDataBinding seriesDataBinding = seriesBindings[series.Name];
						if (seriesDataBinding != null)
						{
							seriesBindings.Remove(seriesDataBinding);
						}
					}
				}
				SaveChartDataBindings();
				chart.Series.Remove(series);
				break;
			}
			case "Legends":
			{
				for (int num2 = chart.Legends.Count - 1; num2 > -1; num2--)
				{
					if (chart.Legends[num2].Name == item)
					{
						chart.Legends.RemoveAt(num2);
						break;
					}
				}
				break;
			}
			case "Titles":
			{
				int num = chart.Titles.IndexOf(item);
				if (num != -1)
				{
					chart.Titles.RemoveAt(num);
				}
				break;
			}
			}
			SaveChart(chart);
		}
	}

	private static bool IsChartAreaRemovable(ChartArea area, System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		foreach (Series item in chart.Series)
		{
			if (item.ChartArea == area.Name)
			{
				return false;
			}
		}
		foreach (Legend legend in chart.Legends)
		{
			if (legend.DockedToChartArea == area.Name)
			{
				return false;
			}
		}
		foreach (Title title in chart.Titles)
		{
			if (title.DockedToChartArea == area.Name)
			{
				return false;
			}
		}
		return true;
	}

	private void SetStringProperty(string propertyName, string value)
	{
		if (processKey != null)
		{
			currentPage.SaveInCurrentWorkingSet(processKey + propertyName, value);
		}
	}

	private string GetStringProperty(string propertyName)
	{
		object obj = currentPage.FetchFromCurrentWorkingSet(processKey + propertyName);
		if (obj != null)
		{
			return obj.ToString();
		}
		return string.Empty;
	}

	private bool TrySetProperty(string propertyID, string propertyValue, bool mustThrowException)
	{
		if (chartPropertyGrid.GetPropertyType(propertyID) == typeof(ChartColorPalette) && DesignerChart.PaletteCustomColors.Length > 0)
		{
			if (mustThrowException)
			{
				throw new InvalidOperationException(Global.PaletteCannotBeAppliedMessage);
			}
			return false;
		}
		try
		{
			chartPropertyGrid.SetValue(propertyID, propertyValue);
			Microsoft.Office.Server.WebControls.Chart chart = new Microsoft.Office.Server.WebControls.Chart();
			ChartHelper.CopyChartProperties(DesignerChart, chart);
			ChartDataBindingHelper.BindChartToDesignTimeEnumerableData(chart);
			ChartHelper.FixKnownChartIssues(chart);
			SaveChart(DesignerChart);
			ChartWebPart.PrepareRenderChart(DesignerChart, chartPreview);
			chart.SaveImage(Stream.Null);
		}
		catch
		{
			LoadChart(DesignerChart);
			if (mustThrowException)
			{
				throw;
			}
			return false;
		}
		return true;
	}

	protected void chartPreview_Init(object sender, EventArgs e)
	{
		hidProcessKey = (HtmlInputHidden)FindControl("hidProcessKey");
		if (!Page.IsPostBack)
		{
			hidProcessKey.Value = Guid.NewGuid().ToString();
		}
	}

	protected void chartPreview_Callback(object sender, CommandEventArgs e)
	{
		Verify.ArgumentNotNull(sender, "sender", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotNull(e, "e", 0u, ULSCat.msoulscat_mosschart);
		if (TrySetProperty(e.CommandName, e.CommandArgument.ToString(), mustThrowException: false))
		{
			SaveChart(DesignerChart);
		}
		ChartWebPart.PrepareRenderChart(DesignerChart, chartPreview);
	}

	protected bool chartPropertyGrid_ValueSet(object sender, PropertyGridCallbackEventArgs e)
	{
		Verify.ArgumentNotNull(sender, "sender", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotNull(e, "e", 0u, ULSCat.msoulscat_mosschart);
		return TrySetProperty(e.PropertyId, e.NewValue, mustThrowException: true);
	}

	protected void imageButtonNew_Click(object sender, ImageClickEventArgs e)
	{
		CreateNewChartPart(DesignerChart, SelectedChartPartPath);
	}

	protected void addItemControl_ItemSelected(object sender, EventArgs e)
	{
		CreateNewChartPart(DesignerChart, SelectedChartPartPath, addItemControl.SelectedValue);
	}

	protected void addItemControl_DefaultItemAdded(object sender, EventArgs e)
	{
		CreateNewChartPart(DesignerChart, SelectedChartPartPath, "CalloutAnnotation");
	}

	protected void imageButtonDelete_Click(object sender, ImageClickEventArgs e)
	{
		DeleteChartPart(DesignerChart, SelectedChartPartPath, SelectedCollectionItemName);
	}
}
