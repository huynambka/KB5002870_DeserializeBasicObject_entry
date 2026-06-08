using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Mime;

internal static class MimeUtility
{
	public static string GetBoundary(string contentType)
	{
		string result = null;
		if (!string.IsNullOrEmpty(contentType) && contentType.StartsWith("multipart/related", StringComparison.OrdinalIgnoreCase))
		{
			int num = contentType.IndexOf("boundary=", StringComparison.OrdinalIgnoreCase);
			if (num > 0)
			{
				num += "boundary=".Length;
				int num2 = contentType.IndexOf(';', num);
				if (num2 > 0)
				{
					result = contentType.Substring(num, num2 - num);
					result = result.Trim('"', ' ');
				}
			}
		}
		return result;
	}

	public static string CreateBoundary()
	{
		return Guid.NewGuid().ToString("D").ToUpper(CultureInfo.InvariantCulture) + "+id=1";
	}
}
