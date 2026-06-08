using System.Linq;

namespace Microsoft.Office.Server.Search.Analytics.AzureClient;

internal class StateFile
{
	internal static string ParseLatest(string json)
	{
		if (string.IsNullOrWhiteSpace(json))
		{
			return string.Empty;
		}
		foreach (string item in json.Replace("\"", "").Split(',').ToList())
		{
			string[] array = item.Split('=');
			if (array.Length == 2)
			{
				string text = array[0];
				string result = array[1];
				if (text == "ReadTo")
				{
					return result;
				}
			}
		}
		return string.Empty;
	}
}
