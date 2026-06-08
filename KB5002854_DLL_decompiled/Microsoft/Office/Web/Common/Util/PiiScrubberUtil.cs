using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.Exchange.Management.DataMining;

namespace Microsoft.Office.Web.Common.Util;

public static class PiiScrubberUtil
{
	public delegate bool PiiSearcher(string message, int startIndex, out Substring matchedString, out Substring piiPart);

	private const string EncodedSlash = "%2F";

	private static readonly string[] wopiSrcQueryParams = new string[2] { "WOPIsrc=http%3A%2F%2F", "WOPIsrc=https%3A%2F%2F" };

	private static readonly string[] wopiFileTags = new string[2] { "/wopi/files/", "%2Fwopi%2Ffiles%2F" };

	internal static bool ScanAndScrub(string message, out string scrubbedMessage)
	{
		scrubbedMessage = null;
		if (!LogSanitizationSettings.ExchangePiiProcessingDllIsAvailable)
		{
			return false;
		}
		if (message == null)
		{
			return false;
		}
		if (Scan(message.Replace("{", "{{").Replace("}", "}}"), EmailSearcher, out var messageFormat, out var piiArgs))
		{
			scrubbedMessage = Pii.Scrub(messageFormat, piiArgs.Select((string x) => Pii.GenericTag(x)).ToArray());
		}
		if (Scan((scrubbedMessage ?? message).Replace("{", "{{").Replace("}", "}}"), WopiUrlSearcher, out messageFormat, out piiArgs))
		{
			piiArgs = piiArgs.Select((string x) => EraseString(x)).ToArray();
			scrubbedMessage = string.Format(CultureInfo.InvariantCulture, messageFormat, piiArgs);
		}
		return scrubbedMessage != null;
	}

	public static string RedactQueryString(string url, ICollection<string> piiParams)
	{
		checked
		{
			try
			{
				int num = url.IndexOf('?');
				if (num < 0 || num == url.Length - 1)
				{
					return url;
				}
				NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(url.Substring(num + 1));
				if (nameValueCollection != null && nameValueCollection.Count > 0)
				{
					StringBuilder stringBuilder = new StringBuilder();
					bool flag = false;
					for (int i = 0; i < nameValueCollection.Count; i++)
					{
						string key = nameValueCollection.GetKey(i);
						string message = nameValueCollection[i];
						if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(message))
						{
							if (piiParams.Contains(key))
							{
								message = EraseString(message);
								flag = true;
							}
							else if (LogSanitizationSettings.ExchangePiiProcessingDllIsAvailable)
							{
								flag |= ScanAndErase(ref message, EmailSearcher);
								flag |= ScanAndErase(ref message, WopiUrlSearcher);
							}
							stringBuilder.AppendFormat("{0}={1}&", WebUtility.UrlEncode(key), WebUtility.UrlEncode(message));
						}
					}
					if (flag)
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Length--;
						}
						return new UriBuilder(url.Substring(0, num))
						{
							Query = stringBuilder.ToString()
						}.ToString();
					}
				}
			}
			catch (ThreadAbortException)
			{
			}
			catch (Exception ex2)
			{
				LogSanitizationExceptionRecorder.Instance.ReportException(ex2, 0u, "Failed to sanitize the url");
			}
			return url;
		}
	}

	public static bool EmailSearcher(string message, int startIndex, out Substring address, out Substring localPart)
	{
		address = null;
		localPart = null;
		SmtpAddressData val = SmtpAddressData.Find(message, startIndex, (ParseOption)0);
		if (val != null)
		{
			address = val.Address;
			localPart = val.LocalPart;
			return true;
		}
		return false;
	}

	public static bool WopiUrlSearcher(string message, int startIndex, out Substring wopiUrl, out Substring piiPart)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		int wopiRelatedUrlStart;
		int wopiRelatedUrlEnd;
		int wopiUrlPiiPartStart;
		int wopiUrlPiiPartEnd;
		bool num = WopiUrlSearcher(message, startIndex, out wopiRelatedUrlStart, out wopiRelatedUrlEnd, out wopiUrlPiiPartStart, out wopiUrlPiiPartEnd);
		checked
		{
			if (num)
			{
				wopiUrl = new Substring(message, wopiRelatedUrlStart, wopiRelatedUrlEnd - wopiRelatedUrlStart);
				piiPart = new Substring(message, wopiUrlPiiPartStart, wopiUrlPiiPartEnd - wopiUrlPiiPartStart);
				return num;
			}
			wopiUrl = null;
			piiPart = null;
			return num;
		}
	}

	public static bool WopiUrlSearcher(string message, int startIndex, out int wopiRelatedUrlStart, out int wopiRelatedUrlEnd, out int wopiUrlPiiPartStart, out int wopiUrlPiiPartEnd)
	{
		wopiRelatedUrlStart = -1;
		wopiRelatedUrlEnd = -1;
		wopiUrlPiiPartStart = -1;
		wopiUrlPiiPartEnd = -1;
		int num = -1;
		int num2 = -1;
		string[] array = wopiFileTags;
		checked
		{
			foreach (string text in array)
			{
				num = message.IndexOf(text, startIndex, StringComparison.InvariantCultureIgnoreCase);
				if (num >= 0)
				{
					num2 = num + text.Length;
					break;
				}
			}
			if (num2 < 0)
			{
				array = wopiSrcQueryParams;
				foreach (string text2 in array)
				{
					num = message.IndexOf(text2, startIndex, StringComparison.InvariantCultureIgnoreCase);
					if (num >= 0)
					{
						num2 = message.IndexOf("%2F", num + text2.Length, StringComparison.InvariantCultureIgnoreCase);
						if (num2 > 0)
						{
							num2 += "%2F".Length;
						}
						break;
					}
				}
			}
			int j = -1;
			if (num2 > 0)
			{
				for (j = num2; j < message.Length && IsValidUrlChar(message[j]); j++)
				{
				}
			}
			if (num >= 0 && j > num && num2 > num && j > num2)
			{
				wopiRelatedUrlStart = num;
				wopiRelatedUrlEnd = j;
				wopiUrlPiiPartStart = num2;
				wopiUrlPiiPartEnd = j;
				return true;
			}
			return false;
		}
	}

	internal static bool Scan(string message, PiiSearcher searcher, out string messageFormat, out string[] piiArgs)
	{
		messageFormat = null;
		piiArgs = null;
		if (string.IsNullOrEmpty(message))
		{
			return false;
		}
		int num = 0;
		StringBuilder stringBuilder = null;
		Substring matchedString = null;
		Substring piiPart = null;
		List<string> list = null;
		checked
		{
			while (num < message.Length)
			{
				if (!searcher(message, num, out matchedString, out piiPart))
				{
					stringBuilder?.Append(message.Substring(num));
					break;
				}
				if (matchedString == null || piiPart == null || matchedString.Length <= 0)
				{
					stringBuilder = null;
					break;
				}
				if (stringBuilder == null)
				{
					stringBuilder = new StringBuilder();
					list = new List<string>();
				}
				stringBuilder.Append(message.Substring(num, piiPart.Start - num));
				stringBuilder.AppendFormat("{{{0}}}", list.Count);
				list.Add(((object)piiPart).ToString());
				stringBuilder.Append(message.Substring(piiPart.Start + piiPart.Length, matchedString.Start + matchedString.Length - piiPart.Start - piiPart.Length));
				num = matchedString.Start + matchedString.Length;
			}
			if (stringBuilder != null)
			{
				messageFormat = stringBuilder.ToString();
				piiArgs = list.ToArray();
			}
			return stringBuilder != null;
		}
	}

	private static bool IsValidUrlChar(char ch)
	{
		if (MsoSpHttpUtility.IsValidQueryParamChar(ch))
		{
			return true;
		}
		switch (ch)
		{
		case '!':
		case '(':
		case ')':
		case '*':
		case '/':
			return true;
		default:
			return false;
		}
	}

	private static bool ScanAndErase(ref string message, PiiSearcher searcher)
	{
		if (message == null)
		{
			return false;
		}
		if (Scan(message.Replace("{", "{{").Replace("}", "}}"), searcher, out var messageFormat, out var piiArgs))
		{
			piiArgs = piiArgs.Select((string x) => EraseString(x)).ToArray();
			message = string.Format(CultureInfo.InvariantCulture, messageFormat, piiArgs);
			return true;
		}
		return false;
	}

	private static string EraseString(string s)
	{
		return string.Format(CultureInfo.InvariantCulture, "REDACTED_{0}", new object[1] { s.Length });
	}
}
