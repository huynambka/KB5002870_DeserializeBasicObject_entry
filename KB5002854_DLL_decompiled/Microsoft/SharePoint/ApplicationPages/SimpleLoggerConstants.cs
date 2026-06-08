namespace Microsoft.SharePoint.ApplicationPages;

public static class SimpleLoggerConstants
{
	public const uint STREAM_ID = 1234u;

	public const uint EVENT_NAME_INDEX = 1u;

	public const uint CUSTOM_PROPERTIES_START_INDEX = 2u;

	internal const uint LogVersionIndex = 0u;

	public const uint RowLengthForObject = 2u;

	internal const uint MaxObjectSize = 15360u;

	internal const uint MaxNumOfRows = 10000u;

	internal const string DictVersion = "V1";

	internal const string JsonVersion = "V2";

	internal const uint MAX_CUSTOM_PROPERTIES_PER__ENTRY = 40u;

	internal const uint ENTRY_WIDTH = 82u;

	public const int DEFAULT_LOG_SESSION_MS = 30000;

	public const int DEFAULT_MAX_DATA_SIZE = 16384;
}
