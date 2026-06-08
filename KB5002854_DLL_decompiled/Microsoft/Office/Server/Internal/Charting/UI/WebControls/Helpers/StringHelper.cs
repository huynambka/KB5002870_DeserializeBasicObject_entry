namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls.Helpers;

internal static class StringHelper
{
	public static bool IsEmpty(params string[] strings)
	{
		foreach (string text in strings)
		{
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text.Trim()))
			{
				return true;
			}
		}
		return false;
	}
}
