namespace Microsoft.Office.Server.Search.Analytics;

internal class SignalLogField
{
	public string LogFieldName;

	public bool IsEngagementNameModifier;

	public SignalFieldType FieldType;

	public string PropertyName;

	public bool IsPII;

	public SignalFieldTrim TrimType;

	public int TrimLength;

	public SignalLogField()
	{
		TrimType = SignalFieldTrim.None;
	}
}
