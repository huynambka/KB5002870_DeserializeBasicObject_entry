namespace Microsoft.Office.Access.Services;

internal static class WebServiceConstants
{
	internal const int IgnoreStateId = -1;

	internal const string DynamicImageSessionId = "sid";

	internal const string DynamicImageTransientEditSessionToken = "sidt";

	internal const string DynamicImageStateId = "stid";

	internal const string DynamicImageImageId = "iid";

	internal const string DynamicImageImageName = "nm";

	internal const string DynamicImageImageWidth = "wd";

	internal const string DynamicImageImageHeight = "he";

	internal const string DynamicImageImageType = "it";

	internal const string DynamicImageImageTypeChart = "Chart";

	internal const string DynamicImageImageTypeSparkline = "Sparkline";

	internal const string DynamicImageSparklineSheetName = "slsn";

	internal const string DynamicImageSparklineFirstRow = "slfr";

	internal const string DynamicImageSparklineLastRow = "sllr";

	internal const string DynamicImageSparklineFirstCol = "slfc";

	internal const string DynamicImageSparklineLastCol = "sllc";

	internal const string DynamicImageImageScale = "scl";

	internal const string DynamicImageClientScreenClipped = "csc";

	internal const string DynamicImageClientScreenClippedEnabled = "1";

	internal const string DynamicImagePath = "{0}/DynamicImageProvider.aspx?sid={1}&sidt={2}&stid={3}&iid={4}&it={5}";

	internal const string DynamicImagePathByName = "{0}/DynamicImageProvider.aspx?sid={1}&sidt={2}&stid={3}&nm={4}&it={5}";

	internal const string DynamicImagePathByNameSizeParameters = "&wd={0}&he={1}";

	internal const string EwaClientId = "ms-ewa";

	internal const string RestClientId = "ms-rest";

	internal const string WebServiceClientId = "ms-soap";
}
