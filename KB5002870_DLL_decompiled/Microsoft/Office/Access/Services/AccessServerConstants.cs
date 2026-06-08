namespace Microsoft.Office.Access.Services;

internal static class AccessServerConstants
{
	internal static class HelpTopic
	{
		internal const string Generic = "WSSEndUser_ASGeneric";
	}

	internal static class ReportServer
	{
		public const string PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736ad6e5f9586bac2d531eabc3acc666c2f8ec879fa94f8f7b0327d2ff2ed523448f83c3d5c5dd2dfc7bc99c5286b2c125117bf5cbe242b9d41750732b2bdffe649c6efb8e5526d526fdd130095ecdb7bf210809c6cdad8824faa9ac0310ac3cba2aa0523567b2dfa7fe250b30facbd62d4ec99b94ac47c7d3b28f1f6e4c8";
	}

	internal static class WebService
	{
		public const string PrivateInterfaceNamespace = "http://schemas.microsoft.com/office/Access/2010/11/Server/WebServices/AccessServerInternalService/";

		public const string PublicInterfaceNamespace = "http://schemas.microsoft.com/office/Access/2010/11/Server/WebServices/AccessServices/";
	}

	public const int MinimumTemplateVersion = 12;

	public const int AccessServerObjectNameFieldMaxLength = 64;

	public const int AccessServerSystemQueryNameMaxLength = 72;

	public const int AccessTableFieldNameMax = 64;

	public const int SessionNameMaxLength = 406;

	public const int MacroLimitNotSpecified = -1;

	public const int MacroRecursionLimit = 10;

	public const string MacroStartSettings = "__AccessServicesMacroStartSettings__";

	public const string ValidationExceptionSettingName = "__AccessServicesValidationException__";

	public const string MacroInitDataSettingName = "__AccessServicesMacroInitData__";

	public const int EditRecordRetryCount = 5;

	public const int MaxReturnValues = 255;

	public const int MaxDataMacroWorkflowActivityCount = 1000;

	public const int MaxThemes = 100;

	public const int DefaultMaximumCharacterLengthForPropertyValue = -1;

	public const int LogEventErrorNumber = 1;

	public const int BytesPerMegabyte = 1048576;

	public const int ReturnVarMaxLength = 2048;

	public const int MaxExpressionTreeNodes = 1024;

	public const int QuestionControlDefaultWidth = 432;

	public const int QuestionControlDefaultHeight = 10;

	public const int SurveyFormLayoutGridDefaultGutter = 5;

	public const int FilterBoxHeight = 45;

	public const int ImmediateOperationDuration = 500;

	public const string DefaultUnit = "px";

	public const int PivotElementPadding = 10;

	public const int PivotElementHeight = 35;

	public const string DefaultTileQueryStringParam = "_cdt";

	public const string DefaultViewQueryStringParam = "_cdv";

	public const int ScrollBarSize = 16;

	public const string RlidForAccessHelp = "rlidAccessHelp15";

	public const string RlidForAccessTrial = "rlidAccessTry15";

	public const string LookupDisplayFieldDelimiter = ":";

	public const int LookupsDepth = 2;

	public static readonly char[] AccessServerInvalidServerObjectNameChars = new char[52]
	{
		'\0', '\u0001', '\u0002', '\u0003', '\u0004', '\u0005', '\u0006', '\a', '\b', '\t',
		'\n', '\v', '\f', '\r', '\u000e', '\u000f', '\u0010', '\u0011', '\u0012', '\u0013',
		'\u0014', '\u0015', '\u0016', '\u0017', '\u0018', '\u0019', '\u001a', '\u001b', '\u001c', '\u001d',
		'\u001e', '\u001f', '!', '`', '[', ']', '.', '/', '\\', ':',
		'*', '?', '"', '<', '>', '|', '#', '{', '}', '%',
		'~', '&'
	};
}
