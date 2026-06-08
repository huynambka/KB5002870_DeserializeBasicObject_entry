using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.Office.Visio.Server.WebControls15;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Visio.Server.WebControls;

[DefaultProperty("DiagramPath")]
[ToolboxData("<{0}:VisioWebAccess runat=server></{0}:VisioWebAccess>")]
[XmlRoot(Namespace = "Microsoft.Office.Visio.Server.WebControls")]
public sealed class VisioWebAccess : WebPart, IDesignTimeHtmlProvider, IWebPartRow
{
	internal class VwaToolPart : ToolPart
	{
		public const string VwaControlID = "VwaControlID";

		public const string VwaViewSettings = "VwaViewSettings";

		private VisioWebAccess vwaWebPart;

		public VwaToolPart(VisioWebAccess vwaWebPart)
		{
			this.vwaWebPart = vwaWebPart;
		}

		public override void ApplyChanges()
		{
			vwaWebPart.ViewSettings = ((Control)(object)this).Context.Request.Params["VwaViewSettings"];
			((ToolPart)this).ApplyChanges();
		}
	}

	private const string DefaultHeight = "400px";

	private static readonly Guid SilverliteDeprecatedKillSwitch = new Guid("efa8e081-7772-4d45-8969-adfe9520c7e1");

	private IVwaControl control;

	private DataTable shapeDataOut;

	private string shapeDataNames;

	private bool IsSilverliteDeprecated = !SPKillSwitch.IsActivated(SilverliteDeprecatedKillSwitch, "5/4/2018", "VisioService_SilverliteDeprecation");

	[Browsable(true)]
	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("DiagramPathName", "DisplayDiagramCategory", "DiagramPathDescription")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string DiagramPath
	{
		get
		{
			return control.DiagramPath;
		}
		set
		{
			control.DiagramPath = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("OverrideViewSettingsName", "DisplayDiagramCategory", "OverrideViewSettingsDescription")]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool OverrideViewSettings
	{
		get
		{
			return control.OverrideViewSettings;
		}
		set
		{
			control.OverrideViewSettings = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(null)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ViewSettings
	{
		get
		{
			return control.ViewSettings;
		}
		set
		{
			control.ViewSettings = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("AlwaysRasterName_15", "DisplayDiagramCategory", "AlwaysRasterDescription")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool AlwaysRaster
	{
		get
		{
			if (IsSilverliteDeprecated)
			{
				return true;
			}
			return control.AlwaysRaster;
		}
		set
		{
			control.AlwaysRaster = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(0)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("AutoRefreshIntervalName", "DisplayDiagramCategory", "AutoRefreshIntervalDescription")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int AutoRefreshInterval
	{
		get
		{
			return control.AutoRefreshInterval;
		}
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			if (value < 0 || value > 86400)
			{
				throw new WebPartPageUserException(StringResourceManager.GetString("InvalidAutoRefreshInterval"));
			}
			control.AutoRefreshInterval = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("FitViewToShapes", "DisplayDiagramCategory", "FitViewToShapesDescription")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool FitViewToShapes
	{
		get
		{
			return control.FitViewToShapes;
		}
		set
		{
			control.FitViewToShapes = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(1)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("DefaultPageShown", "DisplayDiagramCategory", "DefaultPageShownDescription")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int DefaultPageShown
	{
		get
		{
			return control.DefaultPageShown;
		}
		set
		{
			control.DefaultPageShown = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("ShowRefreshName", "WebPartUICategory", "ShowRefreshDescription")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowRefresh
	{
		get
		{
			return control.ShowRefresh;
		}
		set
		{
			control.ShowRefresh = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("ShowOpenInVisioName", "WebPartUICategory", "ShowOpenInVisioDescription")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowOpenInVisio
	{
		get
		{
			return control.ShowOpenInVisio;
		}
		set
		{
			control.ShowOpenInVisio = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("ShowPageNavigationName", "WebPartUICategory", "ShowPageNavigationDescription")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowPageNavigation
	{
		get
		{
			return control.ShowPageNavigation;
		}
		set
		{
			control.ShowPageNavigation = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("ShowZoomControlName_15", "WebPartUICategory", "ShowZoomControlDescription_15")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowZoomControl
	{
		get
		{
			return control.ShowZoomControl;
		}
		set
		{
			control.ShowZoomControl = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("ShowShapeInfoButtonName", "WebPartUICategory", "ShowShapeInfoButtonDescription")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowShapeInfoButton
	{
		get
		{
			return control.ShowShapeInfoButton;
		}
		set
		{
			control.ShowShapeInfoButton = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("ShowBackgroundName", "WebPartUICategory", "ShowBackgroundDescription")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowBackground
	{
		get
		{
			return control.ShowBackground;
		}
		set
		{
			control.ShowBackground = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("DisableZoomName", "DiagramInteractivityCategory", "DisableZoomDescription")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool DisableZoom
	{
		get
		{
			return control.DisableZoom;
		}
		set
		{
			control.DisableZoom = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("DisablePanName", "DiagramInteractivityCategory", "DisablePanDescription")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool DisablePan
	{
		get
		{
			return control.DisablePan;
		}
		set
		{
			control.DisablePan = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("DisableHyperlinkName", "DiagramInteractivityCategory", "DisableHyperlinkDescription")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool DisableHyperlink
	{
		get
		{
			return control.DisableHyperlink;
		}
		set
		{
			control.DisableHyperlink = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("DisableSelectionName", "DiagramInteractivityCategory", "DisableSelectionDescription")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool DisableSelection
	{
		get
		{
			return control.DisableSelection;
		}
		set
		{
			control.DisableSelection = value;
		}
	}

	[Browsable(true)]
	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("ShapeDataNames", "DisplayDiagramCategory", "ShapeDataNamesDescription")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ShapeDataNames
	{
		get
		{
			return shapeDataNames;
		}
		set
		{
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			string[] array = (string.IsNullOrEmpty(value) ? null : value.Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries));
			if (array != null && array.Length > 0)
			{
				Hashtable hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
				hashtable.Add(StringResourceManager.GetString("Vwa_ShapeId"), null);
				hashtable.Add(StringResourceManager.GetString("Vwa_ShapeName"), null);
				hashtable.Add(StringResourceManager.GetString("Vwa_DiagramUrl"), null);
				hashtable.Add(StringResourceManager.GetString("Vwa_PageName"), null);
				string[] array2 = array;
				foreach (string key in array2)
				{
					if (!hashtable.Contains(key))
					{
						hashtable.Add(key, null);
						continue;
					}
					string text = string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((SPUtility.ContextCompatibilityLevel == 14) ? "InvalidShapeDataNames" : "InvalidShapeDataNames_15"), StringResourceManager.GetString("Vwa_ShapeId"), StringResourceManager.GetString("Vwa_ShapeName"), StringResourceManager.GetString("Vwa_DiagramUrl"), StringResourceManager.GetString("Vwa_PageName"));
					throw new WebPartPageUserException(text);
				}
			}
			shapeDataNames = value;
		}
	}

	[Browsable(false)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public PropertyDescriptorCollection Schema
	{
		get
		{
			if (shapeDataOut == null)
			{
				return null;
			}
			return TypeDescriptor.GetProperties(shapeDataOut.DefaultView[0]);
		}
	}

	internal Control InnerControl => (Control)control;

	public VisioWebAccess()
	{
		Control control = ((14 != VwaUtility.ContextCompatibilityLevel) ? ((Control)new Microsoft.Office.Visio.Server.WebControls15.VwaControl()) : ((Control)new VwaControl()));
		((Control)(object)this).Controls.Add(control);
		this.control = (IVwaControl)control;
	}

	public string GetDesignTimeHtml()
	{
		return string.Format(CultureInfo.InvariantCulture, "\r\n<table style='margin:22px;' cellpadding='0' cellspacing='0'>\r\n    <tr>\r\n        <td>\r\n            <img style='width:48px;height:48px;' src='{0}' />\r\n        </td>\r\n        <td style='padding-left:7px;padding-right:7px;'></td>\r\n        <td>{1}</td>\r\n    </tr>\r\n</table>", new object[2]
		{
			HttpUtility.HtmlEncode(VwaUtility.CreateLayoutVwaFileUrl("visiosrv.png")),
			HttpUtility.HtmlEncode(StringResourceManager.GetString("SPDesignerUIText"))
		});
	}

	public override ToolPart[] GetToolParts()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0017: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0021: Expected O, but got Unknown
		CustomPropertyToolPart val = null;
		WebPartToolPart val2 = null;
		VwaToolPart vwaToolPart = null;
		ToolPart[] array = (ToolPart[])(object)new ToolPart[3];
		try
		{
			CustomPropertyToolPart val3 = new CustomPropertyToolPart();
			val = val3;
			array[0] = (ToolPart)val3;
			WebPartToolPart val4 = new WebPartToolPart();
			val2 = val4;
			array[1] = (ToolPart)val4;
			vwaToolPart = (VwaToolPart)(object)(array[2] = (ToolPart)(object)new VwaToolPart(this));
			val.Expand(0);
			val.Expand(1);
			val.Expand(2);
			((Control)(object)val).PreRender += ToolPart_OnPreRender;
			val = null;
			val2 = null;
			vwaToolPart = null;
			return array;
		}
		finally
		{
			((Control)(object)val)?.Dispose();
			((Control)(object)val2)?.Dispose();
			((Control)(object)vwaToolPart)?.Dispose();
		}
	}

	public override string LoadResource(string id)
	{
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			if (string.Compare(id, "AlwaysRasterName_15", StringComparison.Ordinal) == 0)
			{
				id = "AlwaysRasterName";
			}
			else if (string.Compare(id, "ShowZoomControlName_15", StringComparison.Ordinal) == 0)
			{
				id = "ShowZoomControlName";
			}
			else if (string.Compare(id, "ShowZoomControlDescription_15", StringComparison.Ordinal) == 0)
			{
				id = "ShowZoomControlDescription";
			}
		}
		return StringResourceManager.GetString(id);
	}

	[LocalizableConnectionConsumer("Vwa_DiagramUrlPageName", "DiagramUrlPageName")]
	public void SetDrawingUrlPageNameConnection(IWebPartParameters provider)
	{
		ConstructTwoParametersConsumerConnection(provider, StringResourceManager.GetString("Vwa_DiagramUrl"), StringResourceManager.GetString("Vwa_PageName"), DiagramUrlPageNameCallback);
	}

	[LocalizableConnectionConsumer("Vwa_ShapesToHighlight", "ShapesToHighlight")]
	public void SetShapesToHighlightConnection(IWebPartParameters provider)
	{
		ConstructTwoParametersConsumerConnection(provider, StringResourceManager.GetString("Vwa_ShapeNames"), StringResourceManager.GetString("Vwa_HighlightColor"), ShapesToHighlightCallback);
	}

	[LocalizableConnectionConsumer("Vwa_FilteredList", "FilteredList")]
	public void SetFilteredListConnection(IWebPartTable provider)
	{
		provider?.GetTableData(FilteredListCallback);
	}

	[LocalizableConnectionConsumer("Vwa_ShapeToPan", "ShapeToPan")]
	public void SetShapeToPanConnection(IWebPartParameters provider)
	{
		ConstructTwoParametersConsumerConnection(provider, StringResourceManager.GetString("Vwa_ShapeName"), StringResourceManager.GetString("Vwa_Zoom"), ShapeToPanCallback);
	}

	[LocalizableConnectionProvider("Vwa_ShapeData", "ShapeData")]
	public IWebPartRow GetShapeDataConnection()
	{
		shapeDataOut = new DataTable();
		shapeDataOut.Locale = CultureInfo.InvariantCulture;
		shapeDataOut.Columns.Add(new DataColumn(StringResourceManager.GetString("Vwa_ShapeId"), typeof(string)));
		shapeDataOut.Columns.Add(new DataColumn(StringResourceManager.GetString("Vwa_ShapeName"), typeof(string)));
		shapeDataOut.Columns.Add(new DataColumn(StringResourceManager.GetString("Vwa_DiagramUrl"), typeof(string)));
		shapeDataOut.Columns.Add(new DataColumn(StringResourceManager.GetString("Vwa_PageName"), typeof(string)));
		string[] array = null;
		if (!string.IsNullOrEmpty(ShapeDataNames))
		{
			array = ShapeDataNames.Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
		}
		if (array != null && array.Length > 0)
		{
			string[] array2 = array;
			foreach (string columnName in array2)
			{
				shapeDataOut.Columns.Add(new DataColumn(columnName, typeof(string)));
			}
			control.ShapeDataNames = array;
		}
		string text = string.Format(CultureInfo.InvariantCulture, "{0}ShapeData", new object[1] { ((Control)(object)this).ID });
		DataRow dataRow = shapeDataOut.NewRow();
		if (((Control)(object)this).Page != null && ((Control)(object)this).Page.IsPostBack)
		{
			string text2 = ((Control)(object)this).Page.Request.Form["__EVENTTARGET"];
			if (!string.IsNullOrEmpty(text2) && string.Compare(text2, text, StringComparison.OrdinalIgnoreCase) == 0 && !string.IsNullOrEmpty(((Control)(object)this).Page.Request.Form[text2]))
			{
				NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(((Control)(object)this).Page.Request.Form[text2]);
				dataRow[StringResourceManager.GetString("Vwa_ShapeId")] = nameValueCollection["ShapeId"];
				dataRow[StringResourceManager.GetString("Vwa_ShapeName")] = nameValueCollection["ShapeName"];
				dataRow[StringResourceManager.GetString("Vwa_DiagramUrl")] = DiagramPath;
				dataRow[StringResourceManager.GetString("Vwa_PageName")] = nameValueCollection["PageName"];
				if (array != null)
				{
					string[] array3 = array;
					foreach (string text3 in array3)
					{
						if (!string.IsNullOrEmpty(nameValueCollection[text3]))
						{
							dataRow[text3] = nameValueCollection[text3];
						}
					}
				}
			}
		}
		shapeDataOut.Rows.Add(dataRow);
		if (((Control)(object)this).Page != null)
		{
			SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, text, "");
			control.SelectedShapeDataFieldId = text;
		}
		return this;
	}

	public void GetRowData(RowCallback callback)
	{
		callback?.Invoke((shapeDataOut != null) ? shapeDataOut.DefaultView[0] : null);
	}

	protected override void RenderWebPart(HtmlTextWriter output)
	{
		if (((Control)this).DesignMode)
		{
			RenderSPDesignerUI(output);
		}
		else if (control.DoesUserHaveLicense || !control.ServiceEnabled)
		{
			((WebPart)this).RenderWebPart(output);
		}
		else
		{
			RenderUserLicensingErrorWebPartUI(output);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		control.Direction = ((Panel)(object)this).Direction;
		if (string.IsNullOrEmpty(((WebPart)this).Height))
		{
			((WebPart)this).Height = "400px";
		}
		string text = string.Format(CultureInfo.InvariantCulture, "{0}DiagramState", new object[1] { ((Control)(object)this).ID });
		if (((Control)(object)this).Page.IsPostBack && !string.IsNullOrEmpty(((Control)(object)this).Page.Request.Form[text]))
		{
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(((Control)(object)this).Page.Request.Form[text]);
			if (int.TryParse(nameValueCollection["Page"], out var result))
			{
				control.RequestedPageIndex = result;
			}
			if (control.Zoom == int.MinValue && int.TryParse(nameValueCollection["Zoom"], out var result2))
			{
				control.Zoom = result2;
			}
			if (control.ShapeToPan == null && int.TryParse(nameValueCollection["PanX"], out var result3) && int.TryParse(nameValueCollection["PanY"], out var result4))
			{
				control.Pan = new Point(result3, result4);
			}
			string text2 = nameValueCollection["ShapeInfoPane"];
			if (!string.IsNullOrEmpty(text2))
			{
				control.ShapeInfoPaneState = text2;
			}
			string text3 = nameValueCollection["HyperlinkPane"];
			if (!string.IsNullOrEmpty(text3))
			{
				control.HyperlinkPanePosition = text3;
			}
			control.ShapeToSelect = nameValueCollection["Shape"];
		}
		else
		{
			control.RequestedPageIndex = checked(control.DefaultPageShown - 1);
		}
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, text, "");
		control.DiagramStateFieldId = text;
		((WebPart)this).OnPreRender(e);
	}

	private static void ConstructTwoParametersConsumerConnection(IWebPartParameters provider, string param1Name, string param2Name, ParametersCallback callback)
	{
		if (provider != null)
		{
			using (DataTable dataTable = new DataTable())
			{
				dataTable.Locale = CultureInfo.InvariantCulture;
				dataTable.Columns.Add(new DataColumn(param1Name, typeof(string)));
				dataTable.Columns.Add(new DataColumn(param2Name, typeof(string)));
				dataTable.Rows.Add(dataTable.NewRow());
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(dataTable.DefaultView[0]);
				provider.SetConsumerSchema(properties);
				provider.GetParametersData(callback);
			}
		}
	}

	private static Control FindControlRecursive(string ID, Control parent)
	{
		ControlCollection controls = parent.Controls;
		if (controls == null)
		{
			return null;
		}
		foreach (Control item in controls)
		{
			if (string.Equals(item.ID, ID, StringComparison.Ordinal))
			{
				return item;
			}
			Control control2 = FindControlRecursive(ID, item);
			if (control2 != null)
			{
				return control2;
			}
		}
		return null;
	}

	private void RenderSPDesignerUI(HtmlTextWriter writer)
	{
		((Control)(object)this).Controls.Remove((Control)control);
		writer.Write(GetDesignTimeHtml());
	}

	private static void RenderUserLicensingErrorWebPartUI(HtmlTextWriter writer)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		checked
		{
			string text = string.Format(CultureInfo.CurrentUICulture, SPUtility.GetLocalizedString("$Resources:RequiredUserLicenseMissingTitle", "core", (uint)CultureInfo.CurrentUICulture.LCID), new object[1] { StringResourceManager.GetString("LandingPageTitle") });
			string localizedString = SPUtility.GetLocalizedString("$Resources:RequiredUserLicenseMissingDetails", "core", (uint)CultureInfo.CurrentUICulture.LCID);
			WebPartError val = new WebPartError(text, localizedString);
			try
			{
				((Control)(object)val).RenderControl(writer);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	private void ToolPart_OnPreRender(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		CustomPropertyToolPart val = (CustomPropertyToolPart)sender;
		Control control = FindControlRecursive("DiagramPath_EDITOR", (Control)(object)val);
		if (control != null)
		{
			AssetUrlSelector val2 = new AssetUrlSelector();
			((Control)(object)val).Controls.Add((Control)(object)val2);
			((Control)(object)val2).Visible = false;
			val2.DefaultOpenLocationUrl = "~Site/";
			val2.DefaultToLastUsedLocation = false;
			val2.DisplayLookInSection = false;
			val2.AssetUrlClientID = control.ClientID;
			SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "VwaControlID", InnerControl.ClientID);
			SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "VwaViewSettings", string.Empty);
			string script = string.Format(CultureInfo.InvariantCulture, "\r\n<script type=\"text/javascript\">\r\nSys.Application.add_init(function() {{\r\n    if (typeof(VisioWebAccess) != \"undefined\" && VisioWebAccess && VisioWebAccess.ToolPart) {{\r\n        VisioWebAccess.ToolPart.initialize(\"ToolPart{0}\", \"{1}\"); \r\n    }}\r\n}});\r\n</script>", new object[2]
			{
				((Control)(object)val).ClientID,
				val2.GetClientLaunchPickerReference()
			});
			ScriptManager.RegisterStartupScript((Control)(object)val, typeof(CustomPropertyToolPart), "VisioWebAccess.ToolPart.Startup", script, addScriptTags: false);
		}
	}

	private void DiagramUrlPageNameCallback(IDictionary data)
	{
		if (data != null)
		{
			string text = data[StringResourceManager.GetString("Vwa_DiagramUrl")] as string;
			if (!string.IsNullOrEmpty(text))
			{
				DiagramPath = text;
			}
			control.RequestedPageName = data[StringResourceManager.GetString("Vwa_PageName")] as string;
		}
	}

	private void ShapesToHighlightCallback(IDictionary data)
	{
		if (data == null)
		{
			return;
		}
		string text = data[StringResourceManager.GetString("Vwa_ShapeNames")] as string;
		string text2 = data[StringResourceManager.GetString("Vwa_HighlightColor")] as string;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Split(",".ToCharArray());
		if (array.Length > 0)
		{
			control.ShapesToHighlight = array;
		}
		if (!string.IsNullOrEmpty(text2))
		{
			Regex regex = new Regex("#[0-9a-fA-F]{6}");
			if (regex.IsMatch(text2))
			{
				control.HighlightColor = text2;
			}
		}
	}

	private void FilteredListCallback(ICollection tableData)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		foreach (WebPartConnection connection in ((WebPartManager)(object)((WebPart)this).WebPartManager).Connections)
		{
			if (connection.Consumer.ID == ((Control)(object)this).ID)
			{
				if (connection.Provider.GetType().Equals(typeof(XsltListViewWebPart)) && ((DataFormWebPart)(XsltListViewWebPart)connection.Provider).FilterValues.Collection.Count == 0)
				{
					flag = false;
				}
				break;
			}
		}
		if (tableData == null || !flag)
		{
			return;
		}
		DataView dataView = (DataView)tableData;
		DataColumn dataColumn = dataView.Table.Columns["ID"];
		if (dataColumn == null || dataView.Table.Rows.Count <= 0)
		{
			return;
		}
		List<string> list = new List<string>(dataView.Table.Rows.Count);
		foreach (DataRow row in dataView.Table.Rows)
		{
			list.Add(row[dataColumn].ToString());
		}
		control.FilteredIdsForHighlight = list;
	}

	private void ShapeToPanCallback(IDictionary data)
	{
		if (data != null)
		{
			control.ShapeToPan = data[StringResourceManager.GetString("Vwa_ShapeName")] as string;
			if (int.TryParse(data[StringResourceManager.GetString("Vwa_Zoom")] as string, out var result))
			{
				control.Zoom = result;
			}
		}
	}
}
