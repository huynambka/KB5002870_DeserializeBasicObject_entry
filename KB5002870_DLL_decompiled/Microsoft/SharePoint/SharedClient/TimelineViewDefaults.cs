namespace Microsoft.SharePoint.SharedClient;

internal class TimelineViewDefaults
{
	internal const string uidSrcProject = "0";

	internal const string uidSrcSPList = "1";

	private const string NullPalette = "00";

	private const string Light1 = "01";

	private const string Dark1 = "02";

	private const string Light2 = "03";

	private const string Dark2 = "04";

	private const string Accent1 = "05";

	private const string Accent2 = "06";

	private const string Accent3 = "07";

	private const string Accent4 = "08";

	private const string Accent5 = "09";

	private const string Accent6 = "0A";

	private const string SPTimelineDefaults = "FF";

	private const string Base = "00";

	private const string Lightest = "01";

	private const string Light = "02";

	private const string Medium = "03";

	private const string Darker = "04";

	private const string Darkest = "05";

	private const string NoTheme = "00";

	private const string DfltTheme = "01";

	private const string TLDefaultMilestoneBkgd = "00";

	private const string TLDefaultMilestoneText = "01";

	private const string TLDefaultTimescaleText = "02";

	private const string TLDefaultTodayMarker = "03";

	private const string TLDefaultMainArea = "04";

	private const string TLDefaultBarBkgd = "05";

	private const string TLDefaultBarText = "06";

	private const string TLDefaultCalloutBkgd = "07";

	private const string TLDefaultCalloutText = "08";

	private const string TLDefaultSelected = "09";

	internal const string NullTheme = "0000";

	internal const string DefaultTheme = "0001";

	internal const string MainAreaTheme = "FF04";

	internal const string BarTaskTheme = "FF05";

	internal const string BarTaskFontTheme = "FF06";

	internal const string MlstoneTheme = "FF00";

	internal const string MlstoneFontTheme = "FF01";

	internal const string CalloutTheme = "FF07";

	internal const string CalloutFontTheme = "FF08";

	internal const string TodayTheme = "FF03";

	internal const string TSFontTheme = "FF02";

	internal const string SelectedTheme = "FF09";

	internal const string DefaultCalloutPositionX = "0";

	internal const string DefaultCalloutPositionY = "4294967282";

	internal const string DefaultCalloutBracketHeight = "20";

	internal const string DefaultCalloutBracketOnTop = "1";

	internal const bool DefaultTypedCalloutBracketOnTop = true;

	internal const string DefaultARGBOthersComponentsColor = "FF999999";

	internal const string DefaultARGBFontColor = "FF787577";

	internal const string DefaultMainAreaHeight = "25";

	internal const string DefaultMilestonePositionX = "0";

	internal const string DefaultMilestonePositionY = "35";

	internal const string DefaultMilestoneOnTop = "0";

	internal const bool DefaultTypedMilestoneOnTop = false;

	internal const string DefaultFontFace = "Segoe UI";

	internal const string DefaultFontSize = "8";

	internal const string DefaultFontBold = "0";

	internal const bool DefaultTypedFontBold = false;

	internal const string DefaultFontItalic = "0";

	internal const bool DefaultTypedFontItalic = false;

	internal const string DefaultFontUnderline = "0";

	internal const bool DefaultTypedFontUnderline = false;

	internal const string DefaultFontStrikethrough = "0";

	internal const bool DefaultTypedFontStrikethrough = false;

	internal const bool DefaultUseCustomDates = false;

	internal const int DefaultXmlId = 0;

	internal const string DefaultFormattingXml = "\r\n<TLViewData>\r\n  <fltSet>\r\n    <ft id=\"{00000000-0000-0000-0000-000000000000}\" uid=\"4294967295\" uidSrc=\"1\" onTL=\"0\" fmt=\"1\" \r\n        x=\"0\" \r\n        y=\"4294967282\" \r\n        h=\"20\" \r\n        top=\"1\" /> \r\n  </fltSet>\r\n  <fmtSet>\r\n    <fmt id=\"0\" type=\"0\" clr=\"FFEE2222\" thm=\"0001\" t1=\"0\" t2=\"1\" /> \r\n    <fmt id=\"1\" type=\"1\" clr=\"FFEE2222\" thm=\"0001\" t1=\"2\" t2=\"3\" /> \r\n    <fmt id=\"2\" type=\"2\" clr=\"FFEE2222\" thm=\"0001\" t1=\"4\" t2=\"5\" /> \r\n    <fmt id=\"3\" type=\"3\" clr=\"FFEE2222\" thm=\"0001\" t1=\"6\" t2=\"7\" />\r\n  </fmtSet>\r\n  <mlSet>\r\n    <m id=\"{00000000-0000-0000-0000-000000000000}\" uid=\"4294967295\" \r\n        uidSrc=\"1\" onTL=\"0\" fmt=\"2\"\r\n        x=\"0\" \r\n        y=\"35\" \r\n        top=\"0\" /> \r\n  </mlSet>\r\n  <options dateFormat=\"255\" \r\n           minMode=\"0\" \r\n           numTextLines=\"1\" \r\n           panZoomT=\"9\" \r\n           ProjSummFmt=\"3\" \r\n           round=\"1\"\r\n           showDates=\"1\" \r\n           showOverlaps=\"1\" \r\n           showPanZoom=\"0\"\r\n           showProjSummDates=\"0\" \r\n           showToday=\"1\"\r\n           showTS=\"1\" \r\n           timelineWidth=\"-1\"\r\n           timescaleT=\"8\" \r\n           todayT=\"10\" \r\n           zoom2Screen=\"1\"/> \r\n  <tskSet>\r\n    <t id=\"{00000000-0000-0000-0000-000000000000}\" uid=\"4294967295\" \r\n    uidSrc=\"1\" onTL=\"0\" fmt=\"0\" ch=\"4294967295\" /> \r\n  </tskSet>\r\n  <txtSet>\r\n    <style id=\"0\" shared=\"0\" type=\"0\" \r\n        clr=\"FFEE2222\"\r\n        thm=\"0001\" \r\n        sz=\"8\" \r\n        font=\"Segoe UI\" \r\n        bold=\"0\" \r\n        ital=\"0\" \r\n        und=\"0\" \r\n        strk=\"0\" /> \r\n    <style id=\"1\" shared=\"0\" type=\"1\" \r\n        clr=\"FFEE2222\"\r\n        thm=\"0001\" \r\n        sz=\"8\" \r\n        font=\"Segoe UI\" \r\n        bold=\"0\" \r\n        ital=\"0\" \r\n        und=\"0\" \r\n        strk=\"0\" /> \r\n    <style id=\"2\" shared=\"0\" type=\"2\" clr=\"FF999999\" thm=\"0001\" sz=\"8\" font=\"Segoe UI\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" /> \r\n    <style id=\"3\" shared=\"0\" type=\"3\" clr=\"FFB3B3B3\" thm=\"0001\" sz=\"8\" font=\"Segoe UI Light\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" />\r\n    <style id=\"4\" shared=\"0\" type=\"4\" clr=\"FF525051\" thm=\"0001\" sz=\"10\" font=\"Segoe UI\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" /> \r\n    <style id=\"5\" shared=\"0\" type=\"5\" clr=\"FFB3B3B3\" thm=\"0001\" sz=\"8\" font=\"Segoe UI Light\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" />\r\n    <style id=\"6\" shared=\"0\" type=\"6\" clr=\"FF999999\" thm=\"0001\" sz=\"9\" font=\"Segoe UI\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" /> \r\n    <style id=\"7\" shared=\"0\" type=\"7\" clr=\"FF999999\" thm=\"0001\" sz=\"8\" font=\"Segoe UI\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" />\r\n    <style id=\"8\" shared=\"0\" type=\"8\" clr=\"FF999999\" thm=\"0001\" sz=\"8\" font=\"Segoe UI\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" />\r\n    <style id=\"9\" shared=\"0\" type=\"9\" clr=\"FFFFA614\" thm=\"0001\" sz=\"8\" font=\"Segoe UI Semibold\" bold=\"1\" ital=\"0\" und=\"0\" strk=\"0\" />\r\n    <style id=\"10\" shared=\"0\" type=\"10\" clr=\"FFFFA72B\" thm=\"0001\" sz=\"10\" font=\"Segoe UI Semibold\" bold=\"0\" ital=\"0\" und=\"0\" strk=\"0\" />\r\n  </txtSet>\r\n</TLViewData>\r\n";

	internal static readonly int DefaultTypedCalloutPositionX = TimelineViewDefaultCalculations.ParseInvariant("0");

	internal static readonly int DefaultTypedCalloutPositionY = TimelineViewDefaultCalculations.IntFromUInt(TimelineViewDefaultCalculations.ParseInvariant("4294967282"), -14);

	internal static readonly int DefaultTypedCalloutBracketHeight = TimelineViewDefaultCalculations.ParseInvariant("20");

	internal static readonly string DefaultRGBOthersComponentsColor = TimelineViewDefaultCalculations.ARGBtoRGB("FF999999");

	internal static readonly string DefaultRGBFontColor = TimelineViewDefaultCalculations.ARGBtoRGB("FF787577");

	internal static readonly int DefaultTypedMainAreaHeight = TimelineViewDefaultCalculations.ParseInvariant("25");

	internal static readonly int DefaultTypedMilestonePositionX = TimelineViewDefaultCalculations.ParseInvariant("0");

	internal static readonly int DefaultTypedMilestonePositionY = TimelineViewDefaultCalculations.ParseInvariant("35");

	internal static readonly int DefaultTypedFontSize = TimelineViewDefaultCalculations.ParseInvariant("8");

	private TimelineViewDefaults()
	{
	}
}
