namespace Microsoft.Office.Server.Search.WebControls;

internal class SearchResultsConstants
{
	public const int DefaultResultsPerPage = 10;

	public const int DefaultTopAnswerResultsPerPage = 1;

	public const int DefaultSummaryResultsPerPage = 3;

	public const int DefaultQuerySuggestionsResultsPerPage = 5;

	public const int DefaultCoreResultsPerPage = 10;

	public const int DefaultCharactersInUrl = 90;

	public const int DefaultCharactersInSummary = 185;

	public const int DefaultSummaryResultsCharactersInUrl = 25;

	public const int DefaultSummaryResultsCharactersInSummary = 100;

	public const int DefaultQuerySuggestionsResultsCharactersInUrl = 25;

	public const int DefaultQuerySuggestionsResultsCharactersInSummary = 100;

	public const bool RemoveDuplicatesDefaultValue = true;

	public const bool EnableStemmingDefaultValue = false;

	public const bool EnablePhoneticDefaultValue = false;

	public const bool EnableNicknamesDefaultValue = false;

	public const bool IgnoreNoiseDefaultValue = true;

	public const bool UseLocationVisualisationDefaultValue = true;

	public const string LocationSeperator = ";";

	public const int MaximumCharactersInUrl = 2048;

	public const int MaximumCharactersPerUrlQueryStringParam = 255;

	public const int MaximumCharactersInSummary = 10000;

	public const int MaximumRefinementAccuracyIndex = 500;

	public const string UrlMaxLengthParameterName = "UrlMaxLength";

	public const string SummaryMaxLengthParameterName = "SummaryMaxLength";

	public const string IsDesignModeParmeterName = "IsDesignMode";

	public const string ShowMoreLinkParameterName = "ShowMoreLink";

	public const string MoreLinkParameterName = "MoreLink";

	public const string MoreLinkLabelParameterName = "MoreLinkLabel";

	public const string IdPrefixParameterName = "IdPrefix";

	public const string WebpartTitleParameterName = "WebpartTitle";

	public const string ResultsPerPageParameterName = "ResultsPerPage";

	public const string DefaultIconDescriptionParameterName = "DefaultIconDescription";

	public const string IsFirstPageParameterName = "IsFirstPage";

	public static int[] EnableStemmingLanguages = new int[60]
	{
		1045, 1055, 1038, 1029, 1035, 1032, 1026, 1062, 1063, 1048,
		2072, 2074, 3098, 1051, 1060, 1058, 1049, 1031, 3079, 5127,
		4103, 2055, 1036, 2060, 11276, 3084, 9228, 12300, 15372, 5132,
		13324, 6156, 14348, 58380, 8204, 10252, 4108, 7180, 3082, 1034,
		11274, 16394, 13322, 9226, 5130, 7178, 12298, 17418, 4106, 18442,
		58378, 2058, 19466, 6154, 15370, 10250, 20490, 21514, 14346, 8202
	};
}
