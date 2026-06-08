namespace Microsoft.Office.Server.Utilities;

internal sealed class DateUtility
{
	private DateUtility()
	{
	}

	internal static string BitsToString(short bits, int len)
	{
		string text = string.Empty;
		for (int i = 0; i < len; i = checked(i + 1))
		{
			text = ((((bits >> i) & 1) > 0) ? "1" : "0") + text;
		}
		return text;
	}
}
