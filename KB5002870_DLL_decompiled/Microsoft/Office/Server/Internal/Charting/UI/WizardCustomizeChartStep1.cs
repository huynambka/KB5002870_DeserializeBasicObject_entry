using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.DataVisualization.Charting;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class WizardCustomizeChartStep1 : WizardStepControl
{
	private const string TAB_STANDARD = "1";

	private const string TAB_CUSTOM = "2";

	private const string TAB_ALL = "1";

	private const string TAB_2D = "2";

	private const string TAB_3D = "3";

	private const string PATH_STANDARD = "App_Data/Templates/Standard/";

	private const string PATH_CUSTOM = "App_Data/Templates/Custom/";

	private const string METADATA_FILENAME = "_metadata.xml";

	protected ImageListBox listboxStandardCategory;

	protected ImageTabList tablistStandardDimesions;

	protected ImageListView listviewStandardTemplateAll;

	protected ImageListView listviewStandardTemplate2D;

	protected ImageListView listviewStandardTemplate3D;

	protected ImageListBox listboxCustomCategory;

	protected ImageTabList tablistCustomDimesions;

	protected ImageListView listviewCustomTemplateAll;

	protected ChartPreview ctlChartPreview;

	private TemplateController standardTemplateController;

	private TemplateController customTemplateController;

	private ChartWebPart ChartWebPart => ((WizardCustomizeChartPage)(object)Page).ChartWebPart;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		listboxStandardCategory.SelectedIndexChanged += listboxStandardCategory_SelectedIndexChanged;
		listboxCustomCategory.SelectedIndexChanged += listboxCustomCategory_SelectedIndexChanged;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (standardTemplateController == null)
		{
			standardTemplateController = new TemplateController(base.Server.MapPath("App_Data/Templates/Standard/_metadata.xml"));
			customTemplateController = new TemplateController(base.Server.MapPath("App_Data/Templates/Custom/_metadata.xml"));
		}
		ctlChartPreview.ProcessKey = ((WizardCustomizeChartPage)(object)Page).ProcessKey;
		if (!base.IsPostBack)
		{
			BindStandardCategories();
			BindStandardTemplates();
			BindCustomCategories();
			BindCustomTemplates();
		}
	}

	private void BindStandardCategories()
	{
		listboxStandardCategory.DataSource = standardTemplateController.LoadCategories().DefaultView;
		listboxStandardCategory.DataBind();
	}

	private void BindStandardTemplates()
	{
		DataView defaultView = standardTemplateController.LoadTemplatesByCategoryId(listboxStandardCategory.SelectedItem.Value).DefaultView;
		listviewStandardTemplateAll.DataSource = defaultView;
		listviewStandardTemplateAll.DataBind();
		defaultView.RowFilter = "dimensions='2'";
		listviewStandardTemplate2D.DataSource = defaultView;
		listviewStandardTemplate2D.DataBind();
		defaultView.RowFilter = "dimensions='3'";
		listviewStandardTemplate3D.DataSource = defaultView;
		listviewStandardTemplate3D.DataBind();
	}

	private void BindCustomCategories()
	{
		listboxCustomCategory.DataSource = customTemplateController.LoadCategories().DefaultView;
		listboxCustomCategory.DataBind();
		listboxCustomCategory.Items.Insert(0, new ImageListItem(SPUtility.GetLocalizedString("$Resources:mosschart, wizardCC_aspx_chartCategory_Current;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID)), "Current", "Custom"));
	}

	private void BindCustomTemplates()
	{
		if (listboxCustomCategory.SelectedIndex <= 0)
		{
			listviewCustomTemplateAll.ImageUrlFormat = "{0}";
			listviewCustomTemplateAll.Items.Clear();
			listviewCustomTemplateAll.Items.Add(new ImageListItem(SPUtility.GetLocalizedString("$Resources:mosschart, wizardCC_aspx_customCategoryTemplate_CurrentType;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID)), "Current", ctlChartPreview.GetImageUrl()));
		}
		else
		{
			listviewCustomTemplateAll.ImageUrlFormat = "Images/Templates/Custom/Template_{0}.png";
			DataTable dataTable = customTemplateController.LoadTemplatesByCategoryId(listboxCustomCategory.SelectedItem.Value);
			DataView defaultView = dataTable.DefaultView;
			listviewCustomTemplateAll.DataSource = defaultView;
			listviewCustomTemplateAll.DataBind();
		}
	}

	private static void SetAdditionalProperties(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		foreach (ChartArea chartArea in chart.ChartAreas)
		{
			LabelStyle labelStyle = chartArea.AxisX.LabelStyle;
			bool enabled = (chartArea.AxisY.LabelStyle.Enabled = true);
			labelStyle.Enabled = enabled;
		}
		foreach (Series item in chart.Series)
		{
			switch (item.ChartType)
			{
			case SeriesChartType.Point:
			case SeriesChartType.Bubble:
			case SeriesChartType.Line:
			case SeriesChartType.Spline:
			case SeriesChartType.StepLine:
			case SeriesChartType.Column:
			case SeriesChartType.Area:
			case SeriesChartType.SplineArea:
			case SeriesChartType.Range:
			case SeriesChartType.SplineRange:
			case SeriesChartType.Radar:
			case SeriesChartType.Polar:
				item["LabelStyle"] = "Auto";
				break;
			}
		}
	}

	public override void LoadFromModel()
	{
		string text = standardTemplateController.FindCategoryByTemplate(ChartWebPart.DesignerTemplateId);
		if (text != null)
		{
			listboxStandardCategory.SelectedValues = text;
			BindStandardTemplates();
			tablistStandardDimesions.SelectedValues = (ChartWebPart.Chart.ChartAreas[0].Area3DStyle.Enable3D ? "3" : "2");
			listviewStandardTemplateAll.SelectedValues = ChartWebPart.DesignerTemplateId;
			listviewStandardTemplate3D.SelectedValues = ChartWebPart.DesignerTemplateId;
			listviewStandardTemplate2D.SelectedValues = ChartWebPart.DesignerTemplateId;
		}
		else
		{
			text = customTemplateController.FindCategoryByTemplate(ChartWebPart.DesignerTemplateId);
			if (text != null)
			{
				listboxCustomCategory.SelectedValues = text;
				BindCustomTemplates();
				listviewCustomTemplateAll.SelectedValues = ChartWebPart.DesignerTemplateId;
				tablistMain.SelectedIndex = 1;
			}
		}
		if (ChartWebPart.IsCustomized)
		{
			tablistMain.SelectedIndex = 1;
		}
	}

	public override void SaveToModel()
	{
		string text = null;
		string text2 = null;
		int count = ChartWebPart.Chart.Series.Count;
		switch (tablistMain.SelectedValues)
		{
		case "1":
			switch (tablistStandardDimesions.SelectedValues)
			{
			case "1":
				text = listviewStandardTemplateAll.SelectedValues;
				break;
			case "2":
				text = listviewStandardTemplate2D.SelectedValues;
				break;
			case "3":
				text = listviewStandardTemplate3D.SelectedValues;
				break;
			}
			text2 = base.Server.MapPath("App_Data/Templates/Standard/" + text + ".xml");
			ChartWebPart.Chart.Serializer.NonSerializableContent = "*.Width,*.Height,*.BuildNumber,*.AutoSize";
			ChartWebPart.Chart.Serializer.Load(text2);
			ChartWebPart.Chart.Serializer.NonSerializableContent = "";
			ChartWebPart.DesignerTemplateId = text;
			ChartHelper.ApplyTheme(ChartWebPart.Chart, ChartTheme.BrightPastel);
			ChartHelper.ApplyTransparency(ChartWebPart.Chart, Transparency.Alfa80);
			break;
		case "2":
			text = listviewCustomTemplateAll.SelectedValues;
			if (text == "Current")
			{
				return;
			}
			text2 = base.Server.MapPath("App_Data/Templates/Custom/" + text + ".xml");
			ChartWebPart.Chart.Serializer.NonSerializableContent = "*.Width,*.Height,*.BuildNumber,*.AutoSize";
			ChartWebPart.Chart.Serializer.Load(text2);
			ChartWebPart.Chart.Serializer.NonSerializableContent = "";
			ChartWebPart.DesignerTemplateId = text;
			break;
		}
		ChartWebPart.IsCustomized = true;
		if (count == 1 && ChartWebPart.Chart.Series.Count == 2 && ChartWebPart.DataBindings.Count > 0)
		{
			ChartWebPart.Chart.Series.RemoveAt(1);
		}
		SetAdditionalProperties(ChartWebPart.Chart);
	}

	private void listboxStandardCategory_SelectedIndexChanged(object sender, EventArgs e)
	{
		BindStandardTemplates();
	}

	private void listboxCustomCategory_SelectedIndexChanged(object sender, EventArgs e)
	{
		BindCustomTemplates();
	}
}
