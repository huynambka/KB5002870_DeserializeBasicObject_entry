using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Ceres.Common.Utils.Net;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

internal static class AnalyticsUtils
{
	internal static string CanonicalizeUri(string itemId)
	{
		try
		{
			return UrlNormalizationUtils.NormalizeUrl(itemId);
		}
		catch (UriFormatException)
		{
			return itemId;
		}
	}

	internal static string GenerateUserHash(string userId)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(userId);
		using SHA256 sHA = new SHA256Managed();
		byte[] array = sHA.ComputeHash(bytes);
		return BitConverter.ToString(array).Replace("-", "");
	}

	internal static string RemapUrl(Guid siteId, string strItemId)
	{
		return SPAnalyticsUsageEntry.RemapEventToDefaultZone(siteId, strItemId);
	}

	public static string GetRequestEntryUrl(SPRequestUsageEntry entry)
	{
		if (entry == null)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (entry.ServerUrl != null)
		{
			string text = entry.ServerUrl.TrimEnd('/');
			stringBuilder.Append(text);
			if (text.Length > 0)
			{
				stringBuilder.Append('/');
			}
		}
		if (entry.SiteUrl != null)
		{
			string text2 = entry.SiteUrl.Trim('/');
			stringBuilder.Append(text2);
			if (text2.Length > 0)
			{
				stringBuilder.Append('/');
			}
		}
		if (entry.WebUrl != null)
		{
			string text3 = entry.WebUrl.Trim('/');
			stringBuilder.Append(text3);
			if (text3.Length > 0)
			{
				stringBuilder.Append('/');
			}
		}
		if (entry.DocNameAndPath != null)
		{
			stringBuilder.Append(entry.DocNameAndPath.TrimStart('/'));
			if (!string.IsNullOrEmpty(entry.QueryString) && entry.DocNameAndPath.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
			{
				char[] separator = new char[2] { '?', '&' };
				string[] array = entry.QueryString.Split(separator, StringSplitOptions.RemoveEmptyEntries);
				string[] array2 = array;
				foreach (string text4 in array2)
				{
					if (text4.StartsWith("ID=", StringComparison.OrdinalIgnoreCase))
					{
						stringBuilder.Append('?');
						stringBuilder.Append(text4);
						break;
					}
				}
			}
		}
		return stringBuilder.ToString();
	}

	internal static string RewriteItemId(string itemId)
	{
		string text = CanonicalizeUri(itemId);
		if (text.IndexOf("/item/displayifs.aspx?", StringComparison.Ordinal) >= 0)
		{
			text = text.Replace("/item/displayifs.aspx?", "/dispform.aspx?");
		}
		return text;
	}
}
