using System;
using System.Web;

namespace Microsoft.Office.Web.Common;

public static class DataUriParser
{
	public static bool TryParseDataUriAsString(string dataUri, out string mimeType, out string parameters, out bool isBase64, out string data)
	{
		mimeType = "";
		parameters = "";
		isBase64 = false;
		data = "";
		if (string.IsNullOrEmpty(dataUri))
		{
			return false;
		}
		if (!dataUri.StartsWith("data:", StringComparison.InvariantCultureIgnoreCase))
		{
			return false;
		}
		if (!dataUri.Contains(","))
		{
			return false;
		}
		if (!TryGetMimeTypeAndParameters(dataUri, out mimeType, out parameters))
		{
			return false;
		}
		if (!TryGetDataAsString(dataUri, out data))
		{
			mimeType = "";
			parameters = "";
			return false;
		}
		isBase64 = IsBase64(dataUri);
		if (isBase64)
		{
			data = data.Replace("+", "%2b");
			data = HttpUtility.UrlDecode(data);
		}
		return true;
	}

	public static bool TryParseBase64DataUriAsBytes(string dataUri, out string mimeType, out string parameters, out byte[] data)
	{
		data = null;
		if (!TryParseDataUriAsString(dataUri, out mimeType, out parameters, out var isBase, out var data2))
		{
			return false;
		}
		if (!isBase)
		{
			mimeType = "";
			parameters = "";
			return false;
		}
		try
		{
			data = Convert.FromBase64String(data2);
		}
		catch (FormatException)
		{
			mimeType = "";
			parameters = "";
			data = null;
			return false;
		}
		return true;
	}

	private static bool TryGetDataAsString(string dataUri, out string data)
	{
		data = "";
		if (!dataUri.Contains(","))
		{
			return false;
		}
		checked
		{
			if (dataUri.IndexOf(",", StringComparison.InvariantCulture) == dataUri.Length - 1)
			{
				return false;
			}
			data = dataUri.Substring(dataUri.IndexOf(",", StringComparison.InvariantCulture) + 1);
			return true;
		}
	}

	private static bool IsBase64(string dataUri)
	{
		return dataUri.ToUpperInvariant().Contains("BASE64");
	}

	private static bool TryGetMimeTypeAndParameters(string dataUri, out string mimeType, out string parameters)
	{
		parameters = "";
		dataUri = dataUri.Remove(0, 5);
		mimeType = (dataUri.Contains(";") ? dataUri.Substring(0, dataUri.IndexOf(";", StringComparison.InvariantCulture)) : dataUri.Substring(0, dataUri.IndexOf(",", StringComparison.InvariantCulture)));
		if (mimeType == "")
		{
			mimeType = "text/plain";
			if (!dataUri.Contains(";"))
			{
				parameters = "charset=US-ASCII";
				return true;
			}
		}
		if (!mimeType.Contains("/"))
		{
			mimeType = "";
			return false;
		}
		if (!dataUri.Contains(";"))
		{
			return true;
		}
		dataUri = dataUri.Substring(checked(dataUri.IndexOf(";", StringComparison.InvariantCulture) + 1));
		if (dataUri.IndexOf(";", StringComparison.InvariantCulture) != dataUri.LastIndexOf(";", StringComparison.InvariantCulture))
		{
			mimeType = "";
			return false;
		}
		if (dataUri.Contains(";"))
		{
			parameters = dataUri.Substring(0, dataUri.IndexOf(";", StringComparison.InvariantCulture));
		}
		else
		{
			if (!dataUri.Contains(","))
			{
				mimeType = "";
				parameters = "";
				return false;
			}
			parameters = dataUri.Substring(0, dataUri.IndexOf(",", StringComparison.InvariantCulture));
		}
		if (parameters.Equals("base64", StringComparison.InvariantCultureIgnoreCase))
		{
			parameters = "";
		}
		return true;
	}

	public static string GetTruncatedPrintUri(string dataUri)
	{
		if (dataUri.Length <= 150)
		{
			return dataUri;
		}
		return dataUri.Substring(0, 150) + "...";
	}
}
