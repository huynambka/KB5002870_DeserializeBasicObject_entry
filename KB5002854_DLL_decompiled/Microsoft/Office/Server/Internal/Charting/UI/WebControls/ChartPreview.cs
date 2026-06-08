using System;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.UI.Resources;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ChartPreview : UserControl, ICallbackEventHandler
{
	internal static string SEPARATOR = "::";

	private string[] SEPARATORS = new string[1] { "::" };

	protected Literal litImageTag;

	protected Literal litJS;

	protected ChartWebPart chartWebPart;

	protected CheckBox chkAutoPreview;

	protected Button btnPreview;

	protected PlaceHolder pnlButtons;

	private string processKey;

	private int width;

	private int height;

	protected string callBackCommand;

	protected string[] callBackArgs;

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

	public int Width
	{
		get
		{
			return width;
		}
		set
		{
			width = value;
		}
	}

	public int Height
	{
		get
		{
			return height;
		}
		set
		{
			height = value;
		}
	}

	public bool ShowButtons
	{
		get
		{
			return pnlButtons.Visible;
		}
		set
		{
			pnlButtons.Visible = value;
		}
	}

	public event EventHandler Preview;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		btnPreview.Click += btnPreview_Click;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		ChartAdminPageBase chartAdminPageBase = (ChartAdminPageBase)(object)Page;
		chartWebPart = (ChartWebPart)chartAdminPageBase.FetchFromCurrentWorkingSet(processKey + "ChartWebPart");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		litImageTag.Text = SPHttpUtility.NoEncode(string.Format(CultureInfo.InvariantCulture, "<img id=\"{0}\" src=\"{1}\">", new object[2]
		{
			litImageTag.ClientID,
			SPHttpUtility.HtmlEncode(GetImageUrl())
		}));
		litImageTag.Text = SPHttpUtility.NoEncode("<img id=\"" + SPHttpUtility.HtmlEncode(litImageTag.ClientID) + "\" src=\"" + SPEncode.UrlEncodeAsUrl(GetImageUrl()) + "\">");
	}

	private void btnPreview_Click(object sender, EventArgs e)
	{
		OnPreview(e);
	}

	internal static string GetStyleSheetFileName()
	{
		return "/" + Constant.Path.ContextLayoutsFolder + "/" + CultureInfo.CurrentCulture.LCID.ToString(CultureInfo.InvariantCulture) + "/styles/core.css";
	}

	internal static string GetResourcePath()
	{
		return ChartWebPart.WebUIUrl;
	}

	internal static string GetControlsResourcePath()
	{
		return ChartWebPart.WebControlResourcesUrl;
	}

	public string GetImageUrl()
	{
		DateTime now = DateTime.Now;
		ChartAdminPageBase chartAdminPageBase = (ChartAdminPageBase)(object)Page;
		if (chartWebPart != null)
		{
			chartAdminPageBase.SaveInCurrentWorkingSet(processKey + "ChartWebPart", chartWebPart);
		}
		return string.Format(CultureInfo.InvariantCulture, "Controls/ChartPreviewImage.aspx?pk={0}&mw={1}&mh={2}&csk={3}&hash={4}{5}{6}", processKey, width, height, chartAdminPageBase.CustomSessionStateKey, now.Millisecond, now.Hour, now.Minute);
	}

	private string GetOnThemeTransparencyChangeCallbackResult()
	{
		return string.Format(CultureInfo.InvariantCulture, GetCallbackCommandArgumentStringFormat(18), GetImageUrl(), GetBorderSkinIndex(chartWebPart.Chart.BorderSkin.SkinStyle), AppearanceConverter.GetColorName(chartWebPart.Chart.BackColor), AppearanceConverter.GetColorName(chartWebPart.Chart.BackSecondaryColor), chartWebPart.Chart.BackGradientStyle.ToString(), chartWebPart.Chart.BackHatchStyle.ToString(), BorderPicker.GetTextBoxString(chartWebPart.Chart.BorderColor, chartWebPart.Chart.BorderStyle, typeof(ChartDashStyle), chartWebPart.Chart.BorderWidth.ToString(CultureInfo.InvariantCulture)), AppearanceConverter.GetColorName(chartWebPart.Chart.BorderColor), chartWebPart.Chart.BorderStyle.ToString(), chartWebPart.Chart.BorderWidth.ToString(CultureInfo.InvariantCulture), AppearanceConverter.GetColorName(chartWebPart.Chart.ChartAreas[0].BackColor), AppearanceConverter.GetColorName(chartWebPart.Chart.ChartAreas[0].BackSecondaryColor), chartWebPart.Chart.ChartAreas[0].BackGradientStyle.ToString(), chartWebPart.Chart.ChartAreas[0].BackHatchStyle.ToString(), BorderPicker.GetTextBoxString(chartWebPart.Chart.ChartAreas[0].BorderColor, chartWebPart.Chart.ChartAreas[0].BorderDashStyle, typeof(ChartDashStyle), chartWebPart.Chart.ChartAreas[0].BorderWidth.ToString(CultureInfo.InvariantCulture)), AppearanceConverter.GetColorName(chartWebPart.Chart.ChartAreas[0].BorderColor), chartWebPart.Chart.ChartAreas[0].BorderDashStyle.ToString(), chartWebPart.Chart.ChartAreas[0].BorderWidth.ToString(CultureInfo.InvariantCulture));
	}

	public string GetCallbackFunction(string command, Control control)
	{
		return GetCallbackFunction(command, control, "value");
	}

	internal static string GetCallbackCommandArgumentStringFormat(int argumentCount, string propertyName)
	{
		string text = "";
		checked
		{
			for (int i = 0; i < argumentCount; i++)
			{
				string text2 = text;
				text = text2 + "'+document.getElementById('{" + i.ToString(CultureInfo.InvariantCulture) + "}')." + propertyName + "+'";
				if (i < argumentCount - 1)
				{
					text += SEPARATOR;
				}
			}
			return text;
		}
	}

	internal static string GetCallbackCommandArgumentStringFormat(int argumentCount)
	{
		string text = "";
		checked
		{
			for (int i = 0; i < argumentCount; i++)
			{
				text = text + "{" + i.ToString(CultureInfo.InvariantCulture) + "}";
				if (i < argumentCount - 1)
				{
					text += SEPARATOR;
				}
			}
			return text;
		}
	}

	internal string GetCallbackFunction(string commandName, Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs.FontPicker fontPicker)
	{
		return GetCallbackFunction(commandName, "", fontPicker);
	}

	internal string GetCallbackFunction(string commandName, string argument, Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs.FontPicker fontPicker)
	{
		if (!string.IsNullOrEmpty(argument))
		{
			argument += SEPARATOR;
		}
		return GetCallbackFunction("'" + commandName + SEPARATOR + argument + string.Format(CultureInfo.InvariantCulture, GetCallbackCommandArgumentStringFormat(3, "value"), new object[3]
		{
			fontPicker.ClientID + "_Name",
			fontPicker.ClientID + "_Size",
			fontPicker.ClientID + "_Style"
		}) + "'");
	}

	internal string GetCallbackFunction(string commandName, string argument, FillPicker fillPicker)
	{
		if (!string.IsNullOrEmpty(argument))
		{
			argument += SEPARATOR;
		}
		return GetCallbackFunction("'" + commandName + SEPARATOR + argument + string.Format(CultureInfo.InvariantCulture, GetCallbackCommandArgumentStringFormat(4, "value"), fillPicker.TextBoxControl.ClientID, fillPicker.EndColorControl.ClientID, fillPicker.GradientStyleControl.ClientID, fillPicker.HatchingStyleControl.ClientID) + "'");
	}

	internal string GetCallbackFunction(string commandName, string argument, BorderPicker borderPicker)
	{
		if (!string.IsNullOrEmpty(argument))
		{
			argument += SEPARATOR;
		}
		return GetCallbackFunction("'" + commandName + SEPARATOR + argument + string.Format(CultureInfo.InvariantCulture, GetCallbackCommandArgumentStringFormat(3, "value"), new object[3]
		{
			borderPicker.LineColorControl.ClientID,
			borderPicker.LineStyleControl.ClientID,
			borderPicker.LineThicknessControl.ClientID
		}) + "'");
	}

	public string GetCallbackFunction(string command, Control control, string property)
	{
		Verify.ArgumentNotEmpty(command, "command", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotNull(control, "control", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotEmpty(property, "property", 0u, ULSCat.msoulscat_mosschart);
		return GetAutoPreviewScriptCondition() + Page.ClientScript.GetCallbackEventReference(this, string.Format(CultureInfo.InvariantCulture, "'{0}{1}'+document.getElementById('{2}').{3}", command, SEPARATOR, control.ClientID, property), "Control_ServerCallbackDone", "null", "Control_ServerCallbackError", useAsync: false);
	}

	public string GetCallbackFunction(string command, string subcommand, Control control)
	{
		return GetCallbackFunction(command, subcommand, control, "value");
	}

	public string GetCallbackFunction(string command, string subcommand, Control control, string property)
	{
		Verify.ArgumentNotEmpty(command, "command", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotEmpty(subcommand, "subcommand", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotNull(control, "control", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotEmpty(property, "property", 0u, ULSCat.msoulscat_mosschart);
		return GetAutoPreviewScriptCondition() + Page.ClientScript.GetCallbackEventReference(this, string.Format(CultureInfo.InvariantCulture, "'{0}{1}{2}{1}'+document.getElementById('{3}').{4}", command, SEPARATOR, subcommand, control.ClientID, property), "Control_ServerCallbackDone", "null", "Control_ServerCallbackError", useAsync: false);
	}

	public string GetCallbackFunction(string command, string controlClientId, string property)
	{
		return GetAutoPreviewScriptCondition() + Page.ClientScript.GetCallbackEventReference(this, string.Format(CultureInfo.InvariantCulture, "'{0}{1}'+document.getElementById('{2}').{3}", command, SEPARATOR, controlClientId, property), "Control_ServerCallbackDone", "null", "Control_ServerCallbackError", useAsync: false);
	}

	public string GetCallbackFunction(string command, string subcommand, string controlClientId, string property)
	{
		return GetAutoPreviewScriptCondition() + Page.ClientScript.GetCallbackEventReference(this, string.Format(CultureInfo.InvariantCulture, "'{0}{1}{2}{1}'+document.getElementById('{3}').{4}", command, SEPARATOR, subcommand, controlClientId, property), "Control_ServerCallbackDone", "null", "Control_ServerCallbackError", useAsync: false);
	}

	public string GetCallbackFunction(string commandAndArguments)
	{
		return GetAutoPreviewScriptCondition() + Page.ClientScript.GetCallbackEventReference(this, commandAndArguments, "Control_ServerCallbackDone", "null", "Control_ServerCallbackError", useAsync: false);
	}

	public string GetCallbackFunction(string commandAndArguments, string clientCallBack)
	{
		return GetAutoPreviewScriptCondition() + Page.ClientScript.GetCallbackEventReference(this, commandAndArguments, clientCallBack, "null", "Control_ServerCallbackError", useAsync: false);
	}

	private string GetAutoPreviewScriptCondition()
	{
		return string.Format(CultureInfo.InvariantCulture, "if( document.getElementById('{0}').checked )", new object[1] { chkAutoPreview.ClientID });
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaiseCallbackEvent(string eventArgument)
	{
		Verify.ArgumentNotEmpty(eventArgument, "eventArgument", 0u, ULSCat.msoulscat_mosschart);
		string[] array = eventArgument.Split(SEPARATORS, 2, StringSplitOptions.None);
		callBackCommand = array[0];
		callBackArgs = array[1].Split(SEPARATORS, StringSplitOptions.None);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetCallbackResult()
	{
		switch (callBackCommand)
		{
		case "ThemeTransparency":
		{
			ChartHelper.ApplyTheme(chartWebPart.Chart, callBackArgs[0]);
			Transparency transparency = (Transparency)Enum.Parse(typeof(Transparency), callBackArgs[1], ignoreCase: true);
			if (transparency != Transparency.Alfa100)
			{
				ChartHelper.ApplyTransparency(chartWebPart.Chart, transparency);
			}
			else
			{
				chartWebPart.Chart.PaletteCustomColors = null;
			}
			return GetOnThemeTransparencyChangeCallbackResult();
		}
		case "DrawingStyleColumnRow":
			ChartHelper.ApplyDrawingStyleColumnRow(chartWebPart.Chart, callBackArgs[0]);
			return GetImageUrl();
		case "DrawingStylePie":
			ChartHelper.ApplyDrawingStylePie(chartWebPart.Chart, callBackArgs[0]);
			return GetImageUrl();
		case "BorderSkinStyle":
			chartWebPart.Chart.BorderSkin.SkinStyle = (BorderSkinStyle)Enum.Parse(typeof(BorderSkinStyle), callBackArgs[0]);
			return GetImageUrl();
		case "ChartFill":
			SetChartFill(chartWebPart.Chart);
			return GetImageUrl();
		case "ChartBorder":
			SetChartBorder(chartWebPart.Chart);
			return GetImageUrl();
		case "ChartAreaFill":
			SetChartAreaFill(chartWebPart.Chart);
			return GetImageUrl();
		case "ChartAreaBorder":
			SetChartAreaBorder(chartWebPart.Chart);
			return GetImageUrl();
		case "Width":
			try
			{
				chartWebPart.Chart.Width = Unit.Parse(callBackArgs[0], CultureInfo.InvariantCulture);
			}
			catch
			{
			}
			return GetImageUrl();
		case "Height":
			try
			{
				chartWebPart.Chart.Height = Unit.Parse(callBackArgs[0], CultureInfo.InvariantCulture);
			}
			catch
			{
			}
			return GetImageUrl();
		case "3DEnabled":
			foreach (ChartArea chartArea in chartWebPart.Chart.ChartAreas)
			{
				chartArea.Area3DStyle.Enable3D = callBackArgs[0].ToLower(CultureInfo.InvariantCulture) == "true";
			}
			return GetImageUrl();
		case "3DClustered":
			foreach (ChartArea chartArea2 in chartWebPart.Chart.ChartAreas)
			{
				chartArea2.Area3DStyle.IsClustered = callBackArgs[0].ToLower(CultureInfo.InvariantCulture) == "true";
			}
			return GetImageUrl();
		case "3DRightAngleAxes":
			foreach (ChartArea chartArea3 in chartWebPart.Chart.ChartAreas)
			{
				chartArea3.Area3DStyle.IsRightAngleAxes = callBackArgs[0].ToLower(CultureInfo.InvariantCulture) == "true";
			}
			return GetImageUrl();
		case "3DRotationAroundXAxis":
		{
			int inclination = Convert.ToInt32(callBackArgs[0], CultureInfo.InvariantCulture);
			foreach (ChartArea chartArea4 in chartWebPart.Chart.ChartAreas)
			{
				chartArea4.Area3DStyle.Inclination = inclination;
			}
			return GetImageUrl();
		}
		case "3DRotationAroundYAxis":
		{
			int rotation = Convert.ToInt32(callBackArgs[0], CultureInfo.InvariantCulture);
			foreach (ChartArea chartArea5 in chartWebPart.Chart.ChartAreas)
			{
				chartArea5.Area3DStyle.Rotation = rotation;
			}
			return GetImageUrl();
		}
		case "3DPerspective":
		{
			int perspective = Convert.ToInt32(callBackArgs[0], CultureInfo.InvariantCulture);
			foreach (ChartArea chartArea6 in chartWebPart.Chart.ChartAreas)
			{
				chartArea6.Area3DStyle.Perspective = perspective;
			}
			return GetImageUrl();
		}
		case "3DWallThickness":
		{
			int wallWidth = Convert.ToInt32(callBackArgs[0], CultureInfo.InvariantCulture);
			foreach (ChartArea chartArea7 in chartWebPart.Chart.ChartAreas)
			{
				chartArea7.Area3DStyle.WallWidth = wallWidth;
			}
			return GetImageUrl();
		}
		case "3DLight":
		{
			LightStyle lightStyle = (LightStyle)Enum.Parse(typeof(LightStyle), callBackArgs[0]);
			foreach (ChartArea chartArea8 in chartWebPart.Chart.ChartAreas)
			{
				chartArea8.Area3DStyle.LightStyle = lightStyle;
			}
			return GetImageUrl();
		}
		case "ShowLegend":
			chartWebPart.Chart.Legends[0].Enabled = callBackArgs[0].ToLower(CultureInfo.InvariantCulture) == "true";
			return GetImageUrl();
		case "LegendFont":
			chartWebPart.Chart.Legends[0].Font = new Font(callBackArgs[0], (float)Convert.ToDouble(callBackArgs[1], CultureInfo.InvariantCulture), (FontStyle)Convert.ToInt32(callBackArgs[2], CultureInfo.InvariantCulture));
			return GetImageUrl();
		case "LegendFontColor":
			chartWebPart.Chart.Legends[0].ForeColor = Color.FromArgb(Convert.ToInt32(callBackArgs[0], CultureInfo.InvariantCulture));
			return GetImageUrl();
		case "LegendTitle":
			chartWebPart.Chart.Legends[0].Title = callBackArgs[0];
			return GetImageUrl();
		case "LegendTitleFont":
			chartWebPart.Chart.Legends[0].TitleFont = new Font(callBackArgs[0], (float)Convert.ToDouble(callBackArgs[1], CultureInfo.InvariantCulture), (FontStyle)Convert.ToInt32(callBackArgs[2], CultureInfo.InvariantCulture));
			return GetImageUrl();
		case "LegendTitleFontColor":
			chartWebPart.Chart.Legends[0].TitleForeColor = Color.FromArgb(Convert.ToInt32(callBackArgs[0], CultureInfo.InvariantCulture));
			return GetImageUrl();
		case "ShowLegendInsideChartArea":
			chartWebPart.Chart.Legends[0].IsDockedInsideChartArea = callBackArgs[0].ToLower(CultureInfo.InvariantCulture) == "true";
			return GetImageUrl();
		case "DockLegendToChartArea":
			if (callBackArgs[0].ToLower(CultureInfo.InvariantCulture) == "true")
			{
				chartWebPart.Chart.Legends[0].DockedToChartArea = callBackArgs[1];
			}
			else
			{
				chartWebPart.Chart.Legends[0].DockedToChartArea = "NotSet";
			}
			return GetImageUrl();
		case "LegendStyle":
			chartWebPart.Chart.Legends[0].LegendStyle = (LegendStyle)Enum.Parse(typeof(LegendStyle), callBackArgs[0]);
			return GetImageUrl();
		case "PositionSelectorLegend":
			PositionSelector.SaveUI(chartWebPart.Chart.Legends[0], callBackArgs[1]);
			return GetImageUrl();
		case "ShowChartTitle":
			chartWebPart.Chart.Titles[0].Visible = Convert.ToBoolean(callBackArgs[0], CultureInfo.InvariantCulture);
			return GetImageUrl();
		case "ChartTitle":
			chartWebPart.Chart.Titles[0].Text = callBackArgs[0];
			if (!string.IsNullOrEmpty(callBackArgs[0]))
			{
				chartWebPart.Chart.Titles[0].Visible = true;
			}
			return GetImageUrl();
		case "ChartTitleFont":
			chartWebPart.Chart.Titles[0].Font = new Font(callBackArgs[0], (float)Convert.ToDouble(callBackArgs[1], CultureInfo.InvariantCulture), (FontStyle)Convert.ToInt32(callBackArgs[2], CultureInfo.InvariantCulture));
			return GetImageUrl();
		case "ChartTitleFontColor":
			chartWebPart.Chart.Titles[0].ForeColor = Color.FromArgb(Convert.ToInt32(callBackArgs[0], CultureInfo.InvariantCulture));
			return GetImageUrl();
		case "ChartTitleFill":
			SetChartTitleFill(chartWebPart.Chart);
			return GetImageUrl();
		case "ChartTitleBorder":
			SetChartTitleBorder(chartWebPart.Chart);
			return GetImageUrl();
		case "ChartTitleStyle":
			chartWebPart.Chart.Titles[0].TextStyle = (TextStyle)Enum.Parse(typeof(TextStyle), callBackArgs[0]);
			return GetImageUrl();
		case "PositionSelectorTitle":
			_ = (PositionSelector)FindControlByClientId(Page, callBackArgs[0]);
			PositionSelector.SaveUI(chartWebPart.Chart.Titles[0], callBackArgs[1]);
			return GetImageUrl();
		case "AxisEnabled":
			foreach (ChartArea chartArea9 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName25 = PropertiesAxis.GetAxisByName(chartArea9, callBackArgs[0]);
				axisByName25.Enabled = (AxisEnabled)Enum.Parse(typeof(AxisEnabled), callBackArgs[1]);
			}
			return GetImageUrl();
		case "AxisShowTitle":
			foreach (ChartArea chartArea10 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName24 = PropertiesAxis.GetAxisByName(chartArea10, callBackArgs[0]);
				axisByName24.Title = ((callBackArgs[1] == "true") ? callBackArgs[2] : "");
			}
			return GetImageUrl();
		case "AxisTitleFont":
			foreach (ChartArea chartArea11 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName23 = PropertiesAxis.GetAxisByName(chartArea11, callBackArgs[0]);
				axisByName23.TitleFont = new Font(callBackArgs[1], (float)Convert.ToDouble(callBackArgs[2], CultureInfo.InvariantCulture), (FontStyle)Convert.ToInt32(callBackArgs[3], CultureInfo.InvariantCulture));
			}
			return GetImageUrl();
		case "AxisTitleFontColor":
			foreach (ChartArea chartArea12 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName22 = PropertiesAxis.GetAxisByName(chartArea12, callBackArgs[0]);
				axisByName22.TitleForeColor = Color.FromArgb(Convert.ToInt32(callBackArgs[1], CultureInfo.InvariantCulture));
			}
			return GetImageUrl();
		case "AxisTitleAlign":
			foreach (ChartArea chartArea13 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName21 = PropertiesAxis.GetAxisByName(chartArea13, callBackArgs[0]);
				axisByName21.TitleAlignment = (StringAlignment)Enum.Parse(typeof(StringAlignment), callBackArgs[1]);
			}
			return GetImageUrl();
		case "AxisShowAxisLabels":
			foreach (ChartArea chartArea14 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName20 = PropertiesAxis.GetAxisByName(chartArea14, callBackArgs[0]);
				axisByName20.LabelStyle.Enabled = callBackArgs[1] == "true";
			}
			return GetImageUrl();
		case "AxisLabelFont":
			foreach (ChartArea chartArea15 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName19 = PropertiesAxis.GetAxisByName(chartArea15, callBackArgs[0]);
				axisByName19.LabelStyle.Font = new Font(callBackArgs[1], (float)Convert.ToDouble(callBackArgs[2], CultureInfo.InvariantCulture), (FontStyle)Convert.ToInt32(callBackArgs[3], CultureInfo.InvariantCulture));
			}
			return GetImageUrl();
		case "AxisLabelFontColor":
			foreach (ChartArea chartArea16 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName18 = PropertiesAxis.GetAxisByName(chartArea16, callBackArgs[0]);
				axisByName18.LabelStyle.ForeColor = Color.FromArgb(Convert.ToInt32(callBackArgs[1], CultureInfo.InvariantCulture));
			}
			return GetImageUrl();
		case "AxisLabelFormat":
			foreach (ChartArea chartArea17 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName17 = PropertiesAxis.GetAxisByName(chartArea17, callBackArgs[0]);
				axisByName17.LabelStyle.Format = callBackArgs[1];
			}
			return GetImageUrl();
		case "AxisInterlaced":
			foreach (ChartArea chartArea18 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName16 = PropertiesAxis.GetAxisByName(chartArea18, callBackArgs[0]);
				axisByName16.IsInterlaced = callBackArgs[1] == "true";
				axisByName16.InterlacedColor = Color.FromArgb(128, Color.LightGray);
			}
			return GetImageUrl();
		case "AxisStartFromZero":
			foreach (ChartArea chartArea19 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName15 = PropertiesAxis.GetAxisByName(chartArea19, callBackArgs[0]);
				axisByName15.IsStartedFromZero = callBackArgs[1] == "true";
			}
			return GetImageUrl();
		case "AxisLogarithmicScale":
			foreach (ChartArea chartArea20 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName14 = PropertiesAxis.GetAxisByName(chartArea20, callBackArgs[0]);
				axisByName14.LogarithmBase = 10.0;
				axisByName14.IsLogarithmic = callBackArgs[1] == "true";
			}
			return GetImageUrl();
		case "AxisSideMargins":
			foreach (ChartArea chartArea21 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName13 = PropertiesAxis.GetAxisByName(chartArea21, callBackArgs[0]);
				axisByName13.IsMarginVisible = callBackArgs[1] == "true";
			}
			return GetImageUrl();
		case "AxisReversed":
			foreach (ChartArea chartArea22 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName12 = PropertiesAxis.GetAxisByName(chartArea22, callBackArgs[0]);
				axisByName12.IsReversed = callBackArgs[1] == "true";
			}
			return GetImageUrl();
		case "AxisScaleBreaks":
			foreach (ChartArea chartArea23 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName11 = PropertiesAxis.GetAxisByName(chartArea23, callBackArgs[0]);
				axisByName11.ScaleBreakStyle.Enabled = callBackArgs[1] == "true";
			}
			return GetImageUrl();
		case "AxisMinimum":
			foreach (ChartArea chartArea24 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName10 = PropertiesAxis.GetAxisByName(chartArea24, callBackArgs[0]);
				if (string.IsNullOrEmpty(callBackArgs[1].Trim()))
				{
					axisByName10.Minimum = double.NaN;
					continue;
				}
				try
				{
					axisByName10.Minimum = Convert.ToDouble(callBackArgs[1], CultureInfo.InvariantCulture);
				}
				catch (Exception)
				{
					try
					{
						axisByName10.Minimum = Convert.ToDouble(Convert.ToDateTime(callBackArgs[1], CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
					}
					catch
					{
						axisByName10.Minimum = double.NaN;
					}
				}
			}
			return GetImageUrl();
		case "AxisMaximum":
			foreach (ChartArea chartArea25 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName9 = PropertiesAxis.GetAxisByName(chartArea25, callBackArgs[0]);
				if (callBackArgs[1].Trim().Length == 0)
				{
					axisByName9.Maximum = double.NaN;
					continue;
				}
				try
				{
					axisByName9.Maximum = Convert.ToDouble(callBackArgs[1], CultureInfo.InvariantCulture);
				}
				catch (Exception)
				{
					try
					{
						axisByName9.Maximum = Convert.ToDouble(Convert.ToDateTime(callBackArgs[1], CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
					}
					catch
					{
						axisByName9.Maximum = double.NaN;
					}
				}
			}
			return GetImageUrl();
		case "AxisShowMajorGridlines":
			foreach (ChartArea chartArea26 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName8 = PropertiesAxis.GetAxisByName(chartArea26, callBackArgs[0]);
				axisByName8.MajorGrid.Enabled = callBackArgs[1] == "true";
				axisByName8.MajorTickMark.Enabled = callBackArgs[1] == "true";
			}
			return GetImageUrl();
		case "AxisMajorGridlinesInterval":
			foreach (ChartArea chartArea27 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName7 = PropertiesAxis.GetAxisByName(chartArea27, callBackArgs[0]);
				axisByName7.Interval = ((callBackArgs[1].Trim().Length != 0) ? Convert.ToDouble(callBackArgs[1], CultureInfo.InvariantCulture) : 0.0);
			}
			return GetImageUrl();
		case "AxisMajorGridlinesIntervalType":
			foreach (ChartArea chartArea28 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName6 = PropertiesAxis.GetAxisByName(chartArea28, callBackArgs[0]);
				axisByName6.IntervalType = (DateTimeIntervalType)Enum.Parse(typeof(DateTimeIntervalType), callBackArgs[1]);
			}
			return GetImageUrl();
		case "AxisMajorGridlinesTickmark":
			foreach (ChartArea chartArea29 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName5 = PropertiesAxis.GetAxisByName(chartArea29, callBackArgs[0]);
				axisByName5.MajorTickMark.TickMarkStyle = (TickMarkStyle)Enum.Parse(typeof(TickMarkStyle), callBackArgs[1]);
				axisByName5.MajorTickMark.Enabled = axisByName5.MajorTickMark.TickMarkStyle != TickMarkStyle.None;
			}
			return GetImageUrl();
		case "AxisShowMinorGridlines":
			foreach (ChartArea chartArea30 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName4 = PropertiesAxis.GetAxisByName(chartArea30, callBackArgs[0]);
				axisByName4.MinorGrid.Enabled = callBackArgs[1] == "true";
				axisByName4.MinorTickMark.Enabled = callBackArgs[1] == "true";
			}
			return GetImageUrl();
		case "AxisMinorGridlinesInterval":
			foreach (ChartArea chartArea31 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName3 = PropertiesAxis.GetAxisByName(chartArea31, callBackArgs[0]);
				axisByName3.MinorGrid.Interval = ((callBackArgs[1].Trim().Length != 0) ? Convert.ToDouble(callBackArgs[1], CultureInfo.InvariantCulture) : 0.0);
			}
			return GetImageUrl();
		case "AxisMinorGridlinesIntervalType":
			foreach (ChartArea chartArea32 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName2 = PropertiesAxis.GetAxisByName(chartArea32, callBackArgs[0]);
				axisByName2.MinorGrid.IntervalType = (DateTimeIntervalType)Enum.Parse(typeof(DateTimeIntervalType), callBackArgs[1]);
			}
			return GetImageUrl();
		case "AxisMinorGridlinesTickmark":
			foreach (ChartArea chartArea33 in chartWebPart.Chart.ChartAreas)
			{
				Axis axisByName = PropertiesAxis.GetAxisByName(chartArea33, callBackArgs[0]);
				axisByName.MinorTickMark.TickMarkStyle = (TickMarkStyle)Enum.Parse(typeof(TickMarkStyle), callBackArgs[1]);
				axisByName.MinorTickMark.Enabled = axisByName.MinorTickMark.TickMarkStyle != TickMarkStyle.None;
			}
			return GetImageUrl();
		case "DataLabelValue":
			foreach (Series item in chartWebPart.Chart.Series)
			{
				if (!(callBackArgs[0] == "true"))
				{
					item.IsValueShownAsLabel = false;
					item.Label = "";
					continue;
				}
				switch ((PropertiesDataLabel.LabelValue)Enum.Parse(typeof(PropertiesDataLabel.LabelValue), callBackArgs[1]))
				{
				case PropertiesDataLabel.LabelValue.ShowLabelAsValue:
					item.IsValueShownAsLabel = true;
					item.Label = "";
					break;
				case PropertiesDataLabel.LabelValue.XValue:
					item.IsValueShownAsLabel = false;
					item.Label = "#VALX";
					break;
				case PropertiesDataLabel.LabelValue.YValue:
					item.IsValueShownAsLabel = false;
					item.Label = "#VALY";
					break;
				case PropertiesDataLabel.LabelValue.Other:
					item.IsValueShownAsLabel = false;
					item.Label = callBackArgs[2];
					break;
				}
			}
			return GetImageUrl();
		case "DataLabelFont":
			foreach (Series item2 in chartWebPart.Chart.Series)
			{
				item2.Font = new Font(callBackArgs[0], (float)Convert.ToDouble(callBackArgs[1], CultureInfo.InvariantCulture), (FontStyle)Convert.ToInt32(callBackArgs[2], CultureInfo.InvariantCulture));
			}
			return GetImageUrl();
		case "DataLabelFontColor":
			foreach (Series item3 in chartWebPart.Chart.Series)
			{
				item3.LabelForeColor = Color.FromArgb(Convert.ToInt32(callBackArgs[0], CultureInfo.InvariantCulture));
			}
			return GetImageUrl();
		case "DataLabelFormat":
			foreach (Series item4 in chartWebPart.Chart.Series)
			{
				item4.LabelFormat = callBackArgs[0];
			}
			return GetImageUrl();
		case "DataLabelPosition":
			foreach (Series item5 in chartWebPart.Chart.Series)
			{
				bool flag = callBackArgs[0] == "true";
				if (!flag)
				{
					item5.SmartLabelStyle.Enabled = false;
					try
					{
						item5.LabelAngle = Convert.ToInt32(callBackArgs[1], CultureInfo.InvariantCulture);
					}
					catch
					{
					}
				}
				else
				{
					item5.SmartLabelStyle.Enabled = true;
				}
				switch (item5.ChartType)
				{
				default:
					item5[PropertiesDataLabel.LabelStyleColumnAttribute] = callBackArgs[2];
					break;
				case SeriesChartType.Bar:
				case SeriesChartType.StackedBar:
				case SeriesChartType.StackedBar100:
				case SeriesChartType.RangeBar:
					item5[PropertiesDataLabel.LabelStyleBarAttribute] = callBackArgs[2];
					break;
				case SeriesChartType.Pie:
				case SeriesChartType.Doughnut:
					item5[PropertiesDataLabel.LabelStylePieAttribute] = callBackArgs[2];
					break;
				case SeriesChartType.Funnel:
				case SeriesChartType.Pyramid:
					item5[item5.ChartType.ToString() + PropertiesDataLabel.LabelStylePyramidAttribute] = callBackArgs[2];
					break;
				case SeriesChartType.ErrorBar:
				case SeriesChartType.BoxPlot:
				case SeriesChartType.Renko:
				case SeriesChartType.ThreeLineBreak:
				case SeriesChartType.Kagi:
				case SeriesChartType.PointAndFigure:
					break;
				}
				item5.SmartLabelStyle.Enabled = flag;
			}
			return GetImageUrl();
		case "DataMarkerStyle":
			foreach (Series item6 in chartWebPart.Chart.Series)
			{
				item6.MarkerStyle = ((!(callBackArgs[0] != "true")) ? ((MarkerStyle)Enum.Parse(typeof(MarkerStyle), callBackArgs[1])) : MarkerStyle.None);
			}
			return GetImageUrl();
		case "DataMarkerSize":
			foreach (Series item7 in chartWebPart.Chart.Series)
			{
				item7.MarkerSize = Convert.ToInt32(callBackArgs[0], CultureInfo.InvariantCulture);
			}
			return GetImageUrl();
		case "DataMarkerStep":
			foreach (Series item8 in chartWebPart.Chart.Series)
			{
				item8.MarkerStep = Convert.ToInt32(callBackArgs[0], CultureInfo.InvariantCulture);
			}
			return GetImageUrl();
		default:
			throw new InvalidOperationException(Global.CallbackNotSupportedExceptionMessage);
		}
	}

	private void SetChartTitleFill(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		if (chart.Titles.Count != 0)
		{
			AppearanceConverter.GetFillProperties(callBackArgs, 0, out var startColor, out var endColor, out var gradientStyle, typeof(GradientStyle), out var hatchingStyle, typeof(ChartHatchStyle));
			chart.Titles[0].BackColor = startColor;
			chart.Titles[0].BackSecondaryColor = endColor;
			chart.Titles[0].BackGradientStyle = (GradientStyle)gradientStyle;
			chart.Titles[0].BackHatchStyle = (ChartHatchStyle)hatchingStyle;
		}
	}

	private void SetChartTitleBorder(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		if (chart.Titles.Count != 0)
		{
			AppearanceConverter.GetBorderProperties(callBackArgs, 0, out var lineColor, out var lineStyle, typeof(ChartDashStyle), out var lineThickness);
			chart.Titles[0].BorderColor = lineColor;
			chart.Titles[0].BorderDashStyle = (ChartDashStyle)lineStyle;
			chart.Titles[0].BorderWidth = checked((int)lineThickness);
		}
	}

	private void SetChartBorder(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		AppearanceConverter.GetBorderProperties(callBackArgs, 0, out var lineColor, out var lineStyle, typeof(ChartDashStyle), out var lineThickness);
		chart.BorderColor = lineColor;
		chart.BorderlineDashStyle = (ChartDashStyle)lineStyle;
		chart.BorderWidth = checked((int)lineThickness);
	}

	private void SetChartFill(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		AppearanceConverter.GetFillProperties(callBackArgs, 0, out var startColor, out var endColor, out var gradientStyle, typeof(GradientStyle), out var hatchingStyle, typeof(ChartHatchStyle));
		chart.BackColor = startColor;
		chart.BackSecondaryColor = endColor;
		chart.BackGradientStyle = (GradientStyle)gradientStyle;
		chart.BackHatchStyle = (ChartHatchStyle)hatchingStyle;
	}

	private void SetChartAreaBorder(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		AppearanceConverter.GetBorderProperties(callBackArgs, 0, out var lineColor, out var lineStyle, typeof(ChartDashStyle), out var lineThickness);
		foreach (ChartArea chartArea in chart.ChartAreas)
		{
			chartArea.BorderColor = lineColor;
			chartArea.BorderDashStyle = (ChartDashStyle)lineStyle;
			chartArea.BorderWidth = checked((int)lineThickness);
		}
	}

	private void SetChartAreaFill(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		AppearanceConverter.GetFillProperties(callBackArgs, 0, out var startColor, out var endColor, out var gradientStyle, typeof(GradientStyle), out var hatchingStyle, typeof(ChartHatchStyle));
		foreach (ChartArea chartArea in chart.ChartAreas)
		{
			chartArea.BackColor = startColor;
			chartArea.BackSecondaryColor = endColor;
			chartArea.BackGradientStyle = (GradientStyle)gradientStyle;
			chartArea.BackHatchStyle = (ChartHatchStyle)hatchingStyle;
		}
	}

	internal static int GetBorderSkinIndex(BorderSkinStyle borderSkin)
	{
		int num = 0;
		string[] names = Enum.GetNames(typeof(BorderSkinStyle));
		foreach (string text in names)
		{
			if (text == borderSkin.ToString())
			{
				return num;
			}
			num = checked(num + 1);
		}
		return -1;
	}

	protected virtual void OnPreview(EventArgs e)
	{
		if (this.Preview != null)
		{
			this.Preview(this, e);
		}
	}

	public static ChartPreview FindChartPreviewControl(Control container)
	{
		Verify.ArgumentNotNull(container, "container", 0u, ULSCat.msoulscat_mosschart);
		foreach (Control control in container.Controls)
		{
			if (control is WizardStepControl wizardStepControl && control.Visible)
			{
				return wizardStepControl.ChartPreview;
			}
			if (control.Controls.Count > 0)
			{
				ChartPreview chartPreview = FindChartPreviewControl(control);
				if (chartPreview != null)
				{
					return chartPreview;
				}
			}
		}
		return null;
	}

	public static Control FindControlByClientId(Control container, string clientId)
	{
		Verify.ArgumentNotNull(container, "container", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotEmpty(clientId, "clientId", 0u, ULSCat.msoulscat_mosschart);
		foreach (Control control3 in container.Controls)
		{
			if (control3.ClientID == clientId)
			{
				return control3;
			}
			if (control3.Controls.Count > 0)
			{
				Control control2 = FindControlByClientId(control3, clientId);
				if (control2 != null)
				{
					return control2;
				}
			}
		}
		return null;
	}
}
