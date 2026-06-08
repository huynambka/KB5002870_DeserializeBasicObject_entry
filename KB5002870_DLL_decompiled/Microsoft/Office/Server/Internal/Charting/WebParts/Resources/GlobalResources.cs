using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.WebParts.Resources;

[CompilerGenerated]
[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
internal class GlobalResources
{
	private const string temporaryGlobalString = "TODO_WebpartsGlobalString";

	private static SPResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static SPResourceManager ResourceManager
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected O, but got Unknown
			if (object.ReferenceEquals(resourceMan, null))
			{
				Assembly assembly = Assembly.Load(ResourceHelper.IntlAssemblyFullName);
				SPResourceManager val = new SPResourceManager("Microsoft.Office.Server.Chart.Strings", assembly);
				resourceMan = val;
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	internal static string AdvancedProperties => ((ResourceManager)(object)ResourceManager).GetString("AdvancedProperties", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string AutoPreview => ((ResourceManager)(object)ResourceManager).GetString("AutoPreview", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string Axes => ((ResourceManager)(object)ResourceManager).GetString("Axes", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string AxisName => ((ResourceManager)(object)ResourceManager).GetString("AxisName", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string AxisNameToolTip => ((ResourceManager)(object)ResourceManager).GetString("AxisNameToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string AxisNameHintUrl => ((ResourceManager)(object)ResourceManager).GetString("AxisNameHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string AxisTypePrimary => ((ResourceManager)(object)ResourceManager).GetString("AxisTypePrimary", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string AxisTypeSecondary => ((ResourceManager)(object)ResourceManager).GetString("AxisTypeSecondary", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ChartArea => ((ResourceManager)(object)ResourceManager).GetString("ChartArea", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ChartAreaToolTip => ((ResourceManager)(object)ResourceManager).GetString("ChartAreaToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ChartAreaHintUrl => ((ResourceManager)(object)ResourceManager).GetString("ChartAreaHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ChartErrorSummaryHeaderText => ((ResourceManager)(object)ResourceManager).GetString("ChartErrorSummaryHeaderText", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ChartParameterDescription => ((ResourceManager)(object)ResourceManager).GetString("ChartParameterDescription", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ChartWebPartParameterDescription => ((ResourceManager)(object)ResourceManager).GetString("ChartWebPartParameterDescription", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ChartTypeToolTip => ((ResourceManager)(object)ResourceManager).GetString("ChartTypeToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ChartTypeHintUrl => ((ResourceManager)(object)ResourceManager).GetString("ChartTypeHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ClusteredSeries => ((ResourceManager)(object)ResourceManager).GetString("ClusteredSeries", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ClusteredSeriesToolTip => ((ResourceManager)(object)ResourceManager).GetString("ClusteredSeriesToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ClusteredSeriesHintUrl => ((ResourceManager)(object)ResourceManager).GetString("ClusteredSeriesHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string CompilationErrorSummaryText => ((ResourceManager)(object)ResourceManager).GetString("CompilationErrorSummaryText", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ConnectToData => ((ResourceManager)(object)ResourceManager).GetString("ConnectToData", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string CustomizeYourChart => ((ResourceManager)(object)ResourceManager).GetString("CustomizeYourChart", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string DataBind => ((ResourceManager)(object)ResourceManager).GetString("DataBind", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string DataBindToolTip => ((ResourceManager)(object)ResourceManager).GetString("DataBindToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string DataBindHintUrl => ((ResourceManager)(object)ResourceManager).GetString("DataBindHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string DataBinding => ((ResourceManager)(object)ResourceManager).GetString("DataBinding", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string DataConnectivity => ((ResourceManager)(object)ResourceManager).GetString("DataConnectivity", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string Default => ((ResourceManager)(object)ResourceManager).GetString("Default", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string Docking => ((ResourceManager)(object)ResourceManager).GetString("Docking", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string DockingToolTip => ((ResourceManager)(object)ResourceManager).GetString("DockingToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string DockingHintUrl => ((ResourceManager)(object)ResourceManager).GetString("DockingHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string DockInsideChartArea => ((ResourceManager)(object)ResourceManager).GetString("DockInsideChartArea", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string DockInsideChartAreaToolTip => ((ResourceManager)(object)ResourceManager).GetString("DockInsideChartAreaToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string DockInsideChartAreaHintUrl => ((ResourceManager)(object)ResourceManager).GetString("DockInsideChartAreaHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string Enabled => ((ResourceManager)(object)ResourceManager).GetString("Enabled", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string EnabledToolTip => ((ResourceManager)(object)ResourceManager).GetString("EnabledToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string EnabledHintUrl => ((ResourceManager)(object)ResourceManager).GetString("EnabledHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string EventArgsParameterDescription => ((ResourceManager)(object)ResourceManager).GetString("EventArgsParameterDescription", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string FrameStyle => ((ResourceManager)(object)ResourceManager).GetString("FrameStyle", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string FrameStyleToolTip => ((ResourceManager)(object)ResourceManager).GetString("FrameStyleToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string FrameStyleHintUrl => ((ResourceManager)(object)ResourceManager).GetString("FrameStyleHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string General => ((ResourceManager)(object)ResourceManager).GetString("General", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string GridLines => ((ResourceManager)(object)ResourceManager).GetString("GridLines", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string GridLinesToolTip => ((ResourceManager)(object)ResourceManager).GetString("GridLinesToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string GridLinesHintUrl => ((ResourceManager)(object)ResourceManager).GetString("GridLinesHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string IndexParameterDescription => ((ResourceManager)(object)ResourceManager).GetString("IndexParameterDescription", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string Interlaced => ((ResourceManager)(object)ResourceManager).GetString("Interlaced", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string InterlacedToolTip => ((ResourceManager)(object)ResourceManager).GetString("InterlacedToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string InterlacedHintUrl => ((ResourceManager)(object)ResourceManager).GetString("InterlacedHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string Legend => ((ResourceManager)(object)ResourceManager).GetString("Legend", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string LegendChartArea => ((ResourceManager)(object)ResourceManager).GetString("LegendChartArea", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string LegendChartAreaToolTip => ((ResourceManager)(object)ResourceManager).GetString("LegendChartAreaToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string LegendChartAreaHintUrl => ((ResourceManager)(object)ResourceManager).GetString("LegendChartAreaHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string LegendEventArgsDescription => ((ResourceManager)(object)ResourceManager).GetString("LegendEventArgsDescription", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string LegendStyle => ((ResourceManager)(object)ResourceManager).GetString("LegendStyle", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string LegendStyleToolTip => ((ResourceManager)(object)ResourceManager).GetString("LegendStyleToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string LegendStyleHintUrl => ((ResourceManager)(object)ResourceManager).GetString("LegendStyleHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string Options => ((ResourceManager)(object)ResourceManager).GetString("Options", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string Perspective => ((ResourceManager)(object)ResourceManager).GetString("Perspective", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string PerspectiveToolTip => ((ResourceManager)(object)ResourceManager).GetString("PerspectiveToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string PerspectiveHintUrl => ((ResourceManager)(object)ResourceManager).GetString("PerspectiveHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string Preview => ((ResourceManager)(object)ResourceManager).GetString("Preview", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string RightAngle => ((ResourceManager)(object)ResourceManager).GetString("RightAngle", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string RightAngleToolTip => ((ResourceManager)(object)ResourceManager).GetString("RightAngleToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string RightAngleHintUrl => ((ResourceManager)(object)ResourceManager).GetString("RightAngleHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string RotationHorizontal => ((ResourceManager)(object)ResourceManager).GetString("RotationHorizontal", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string RotationHorizontalToolTip => ((ResourceManager)(object)ResourceManager).GetString("RotationHorizontalToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string RotationHorizontalHintUrl => ((ResourceManager)(object)ResourceManager).GetString("RotationHorizontalHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string RotationVertical => ((ResourceManager)(object)ResourceManager).GetString("RotationVertical", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string RotationVerticalToolTip => ((ResourceManager)(object)ResourceManager).GetString("RotationVerticalToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string RotationVerticalHintUrl => ((ResourceManager)(object)ResourceManager).GetString("RotationVerticalHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string SenderParameterDescription => ((ResourceManager)(object)ResourceManager).GetString("SenderParameterDescription", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string Series => ((ResourceManager)(object)ResourceManager).GetString("Series", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string SeriesBorderWidth => ((ResourceManager)(object)ResourceManager).GetString("SeriesBorderWidth", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string SeriesBorderWidthToolTip => ((ResourceManager)(object)ResourceManager).GetString("SeriesBorderWidthToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string SeriesBorderWidthHintUrl => ((ResourceManager)(object)ResourceManager).GetString("SeriesBorderWidthHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string SeriesChartArea => ((ResourceManager)(object)ResourceManager).GetString("SeriesChartArea", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string SeriesChartAreaToolTip => ((ResourceManager)(object)ResourceManager).GetString("SeriesChartAreaToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string SeriesChartAreaHintUrl => ((ResourceManager)(object)ResourceManager).GetString("SeriesChartAreaHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string SeriesColor => ((ResourceManager)(object)ResourceManager).GetString("SeriesColor", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string SeriesColorToolTip => ((ResourceManager)(object)ResourceManager).GetString("SeriesColorToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string SeriesColorHintUrl => ((ResourceManager)(object)ResourceManager).GetString("SeriesColorHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string SeriesNamePattern => ((ResourceManager)(object)ResourceManager).GetString("SeriesNamePattern", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string SeriesPalette => ((ResourceManager)(object)ResourceManager).GetString("SeriesPalette", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string SeriesParameterDescription => ((ResourceManager)(object)ResourceManager).GetString("SeriesParameterDescription", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string SeriesToolTip => ((ResourceManager)(object)ResourceManager).GetString("SeriesToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string SeriesHintUrl => ((ResourceManager)(object)ResourceManager).GetString("SeriesHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string SeriesType => ((ResourceManager)(object)ResourceManager).GetString("SeriesType", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ShowAxisLabel => ((ResourceManager)(object)ResourceManager).GetString("ShowAxisLabel", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ShowAxisLabelToolTip => ((ResourceManager)(object)ResourceManager).GetString("ShowAxisLabelToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ShowAxisLabelHintUrl => ((ResourceManager)(object)ResourceManager).GetString("ShowAxisLabelHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ShowDebugInfo => ((ResourceManager)(object)ResourceManager).GetString("ShowDebugInfo", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ShowDebugInfoToolTip => ((ResourceManager)(object)ResourceManager).GetString("ShowDebugInfoToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ShowDebugInfoHintUrl => ((ResourceManager)(object)ResourceManager).GetString("ShowDebugInfoHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ShowToolbar => ((ResourceManager)(object)ResourceManager).GetString("ShowToolbar", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string HideToolbar => ((ResourceManager)(object)ResourceManager).GetString("HideToolbar", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string SideMargin => ((ResourceManager)(object)ResourceManager).GetString("SideMargin", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string SideMarginToolTip => ((ResourceManager)(object)ResourceManager).GetString("SideMarginToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string SideMarginHintUrl => ((ResourceManager)(object)ResourceManager).GetString("SideMarginHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string StringGroupByPattern => ((ResourceManager)(object)ResourceManager).GetString("StringGroupByPattern", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string StringValuePattern => ((ResourceManager)(object)ResourceManager).GetString("StringValuePattern", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string StringXPattern => ((ResourceManager)(object)ResourceManager).GetString("StringXPattern", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string Theme => ((ResourceManager)(object)ResourceManager).GetString("Theme", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ThemeToolTip => ((ResourceManager)(object)ResourceManager).GetString("ThemeToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ThemeHintUrl => ((ResourceManager)(object)ResourceManager).GetString("ThemeHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ThreeD => ((ResourceManager)(object)ResourceManager).GetString("ThreeD", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string TickMarks => ((ResourceManager)(object)ResourceManager).GetString("TickMarks", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string TickMarksToolTip => ((ResourceManager)(object)ResourceManager).GetString("TickMarksToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string TickMarksHintUrl => ((ResourceManager)(object)ResourceManager).GetString("TickMarksHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string Title => ((ResourceManager)(object)ResourceManager).GetString("Title", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string TitleFont => ((ResourceManager)(object)ResourceManager).GetString("TitleFont", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string TitleFontToolTip => ((ResourceManager)(object)ResourceManager).GetString("TitleFontToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string TitleFontHintUrl => ((ResourceManager)(object)ResourceManager).GetString("TitleFontHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string TitleToolTip => ((ResourceManager)(object)ResourceManager).GetString("TitleToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string TitleHintUrl => ((ResourceManager)(object)ResourceManager).GetString("TitleHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string Value => ((ResourceManager)(object)ResourceManager).GetString("Value", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string WallThickness => ((ResourceManager)(object)ResourceManager).GetString("WallThickness", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string WallThicknessToolTip => ((ResourceManager)(object)ResourceManager).GetString("WallThicknessToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string WallThicknessHintUrl => ((ResourceManager)(object)ResourceManager).GetString("WallThicknessHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string WizardList => ((ResourceManager)(object)ResourceManager).GetString("WizardList", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string Wizards => ((ResourceManager)(object)ResourceManager).GetString("Wizards", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string XAxis => ((ResourceManager)(object)ResourceManager).GetString("XAxis", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string XAxisType => ((ResourceManager)(object)ResourceManager).GetString("XAxisType", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string XAxisTypeToolTip => ((ResourceManager)(object)ResourceManager).GetString("XAxisTypeToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string XAxisTypeHintUrl => ((ResourceManager)(object)ResourceManager).GetString("XAxisTypeHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string YAxis => ((ResourceManager)(object)ResourceManager).GetString("YAxis", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string YAxisType => ((ResourceManager)(object)ResourceManager).GetString("YAxisType", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string YAxisTypeToolTip => ((ResourceManager)(object)ResourceManager).GetString("YAxisTypeToolTip", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string YAxisTypeHintUrl => ((ResourceManager)(object)ResourceManager).GetString("YAxisTypeHintUrl", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string LobSystemInstanceNotFoundExceptionMessage => ((ResourceManager)(object)ResourceManager).GetString("LobSystemInstanceNotFoundExceptionMessage", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string UnknownappearancestyleExceptionMessage => ((ResourceManager)(object)ResourceManager).GetString("UnknownappearancestyleExceptionMessage", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal static string ChartHelperResourceFileNotEmbeddedExceptionMessage => ((ResourceManager)(object)ResourceManager).GetString("ChartHelperResourceFileNotEmbeddedExceptionMessage", resourceCulture) ?? "TODO_WebpartsGlobalString";

	internal GlobalResources()
	{
	}
}
