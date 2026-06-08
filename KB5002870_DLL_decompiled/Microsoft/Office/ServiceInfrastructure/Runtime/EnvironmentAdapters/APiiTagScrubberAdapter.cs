using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public abstract class APiiTagScrubberAdapter : PiiScrubberAdapterBase
{
	private const LogCategory DefaultLogCategory = (LogCategory)429;

	protected static readonly string PiiStartSentinel = "<PII:";

	protected static readonly string PiiEndSentinel = ">";

	protected static readonly string PiiObfuscationStartSentinel = PiiStartSentinel + "O(";

	protected static readonly string PiiObfuscationEndSentinel = ")" + PiiEndSentinel;

	protected static readonly string PiiHashStartSentinel = PiiStartSentinel + "H1(";

	protected static readonly string PiiHashEndSentinel = ")" + PiiEndSentinel;

	protected static readonly string PiiJsonStartSentinel = "(((";

	protected static readonly string PiiJsonEndSentinel = ")))";

	protected static readonly string PiiDeleteStartSentinel = PiiStartSentinel + "D(";

	protected static readonly string PiiDeleteEndSentinel = ")" + PiiEndSentinel;

	protected static readonly string PiiTableSentinel = "====== PII KEY LOOKUP TABLE ======";

	protected const int ShortHashSize = 4;

	protected const int ScanningThreshold = 1000;

	private static readonly string IPv4Pattern = "(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)";

	private static readonly string IPv6Pattern = "(?:[0-9a-fA-F]{1,4}:){7}[0-9a-fA-F]{1,4}";

	private static readonly string IPv6PatternHexCompressed = "((?:[0-9A-Fa-f]{1,4}(?::[0-9A-Fa-f]{1,4})*)?)::((?:[0-9A-Fa-f]{1,4}(?::[0-9A-Fa-f]{1,4})*)?)";

	private static readonly string IPv6Pattern6Hex4Dec = "((?:[0-9A-Fa-f]{1,4}:){6,6})(25[0-5]|2[0-4]\\d|[0-1]?\\d?\\d)(\\.(25[0-5]|2[0-4]\\d|[0-1]?\\d?\\d)){3}";

	private static readonly string IPv6PatternHex4DecCompressed = "((?:[0-9A-Fa-f]{1,4}(?::[0-9A-Fa-f]{1,4})*)?) ::((?:[0-9A-Fa-f]{1,4}:)*)(25[0-5]|2[0-4]\\d|[0-1]?\\d?\\d)(\\.(25[0-5]|2[0-4]\\d|[0-1]?\\d?\\d)){3}";

	private static readonly string SmtpAddressPattern = "[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\\.)+(?:com|org|net|edu|gov|mil|biz|info|mobi|name|aero|asia|jobs|museum|[A-Z|a-z]{2})";

	private static readonly string UrlPattern = "\\b(https?|ftp|file)://[-A-Za-z0-9+&@#/%?=~_|!:,.;]*[-A-Za-z0-9+&@#/%=~_|]";

	private static readonly Regex _findPiiRegex = new Regex(ComposePatterns(IPv4Pattern, IPv6Pattern, IPv6PatternHexCompressed, IPv6Pattern6Hex4Dec, IPv6PatternHex4DecCompressed, SmtpAddressPattern, UrlPattern), RegexOptions.Compiled);

	private static readonly Regex _emailRegex = new Regex("^" + SmtpAddressPattern + "$", RegexOptions.Compiled);

	private readonly ASCIIEncoding _asciiEncoding = new ASCIIEncoding();

	private readonly SHA256 _sha256 = new SHA256CryptoServiceProvider();

	protected string NewLine => Environment.NewLine;

	protected virtual ScrubbedPiiTag ScrubTag(PiiTag tag)
	{
		byte[] bytes = _asciiEncoding.GetBytes(tag.PiiData);
		string text = Convert.ToBase64String(_sha256.ComputeHash(bytes));
		string scrubbedPii = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3] { PiiHashStartSentinel, text, PiiHashEndSentinel });
		return new ScrubbedPiiTag(tag, scrubbedPii);
	}

	private ScrubbedPiiTag ScrubTagWithFallback(PiiTag tag)
	{
		ScrubbedPiiTag scrubbedPiiTag = ScrubTag(tag);
		if (!scrubbedPiiTag.IsTagScrubbed())
		{
			Log.TraceTag(7455070u, (LogCategory)429, Log.Level.Spam, "Tag cannot be scrubbed as {0}, will use generic scrubber.", tag.TagType);
			scrubbedPiiTag = ScrubTag(new PiiTag(PiiType.Generic, tag.PiiData));
		}
		return scrubbedPiiTag;
	}

	public sealed override string Scrub(string piiFormattedString, params object[] formatItems)
	{
		string text = null;
		if (formatItems == null || formatItems.Length == 0)
		{
			return piiFormattedString;
		}
		if (!IsPiiScrubberEnabled())
		{
			Log.TraceTag(4761570u, (LogCategory)429, Log.Level.Spam, "PII Scrubbing is disabled.");
			return string.Format(CultureInfo.InvariantCulture, piiFormattedString, formatItems);
		}
		try
		{
			ScrubbedPiiTag scrubbedPiiTag = ScrubInternal(piiFormattedString, formatItems);
			return scrubbedPiiTag.ScrubbedPii + CreatePiiTable(scrubbedPiiTag.ObfuscatedList);
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				Log.TraceTag(4761571u, (LogCategory)429, Log.Level.Error, "Fatal exception. Scrubbing failed, exception : {0}", ex);
				throw;
			}
			Log.TraceTag(4761600u, (LogCategory)429, Log.Level.Error, "Scrubbing failed, exception : {0}", ex);
			return string.Format(CultureInfo.InvariantCulture, piiFormattedString, formatItems.Select((object item) => (!(item is PiiTag)) ? item : string.Empty).ToArray());
		}
	}

	private ScrubbedPiiTag ScrubInternal(string piiFormattedString, params object[] formatItems)
	{
		List<string> list = new List<string>();
		object[] array = new object[formatItems.Length];
		if (!IsPiiScrubberEnabled())
		{
			Log.TraceTag(4761601u, (LogCategory)429, Log.Level.Spam, "PII Scrubbing is disabled.");
			return new ScrubbedPiiTag(string.Format(CultureInfo.InvariantCulture, piiFormattedString, formatItems));
		}
		int num = -1;
		foreach (object obj in formatItems)
		{
			num = checked(num + 1);
			if (obj is PiiTag piiTag && !string.IsNullOrEmpty(piiTag.PiiData))
			{
				ScrubbedPiiTag scrubbedPiiTag = ScrubTagWithFallback(piiTag);
				if (scrubbedPiiTag.TagType == PiiType.AutoGeneric || scrubbedPiiTag.TagType == PiiType.AutoJson || scrubbedPiiTag.TagType == PiiType.SurgicalUrl)
				{
					array[num] = scrubbedPiiTag.ScrubbedPii;
					list.AddRange(scrubbedPiiTag.ObfuscatedList);
				}
				else
				{
					array[num] = ConvertToShortHashTag(scrubbedPiiTag);
					list.Add(scrubbedPiiTag.ScrubbedPii);
				}
			}
			else
			{
				array[num] = obj;
			}
		}
		return new ScrubbedPiiTag(string.Format(CultureInfo.InvariantCulture, piiFormattedString, array), list);
	}

	protected ScrubbedPiiTag AutoScrubJson(AutoJsonPiiTag tag)
	{
		if (tag == null)
		{
			throw new ArgumentNullException("tag", "Cannot auto-scrub a null Json tag.");
		}
		string piiData = tag.PiiData;
		string[] tagsToScrub = tag.TagsToScrub;
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		Dictionary<string, object> dictionary;
		try
		{
			dictionary = (Dictionary<string, object>)javaScriptSerializer.DeserializeObject(piiData);
		}
		catch (Exception ex)
		{
			Log.TraceTag(4761602u, (LogCategory)429, Log.Level.Error, Pii.Scrub("Couldn't deserialize JSON object for scrubbing, stack trace: {0}", Pii.AutoGenericTag(ex.ToString())));
			return AutoScrubSelection(Pii.AutoGenericTag(tag.PiiData));
		}
		List<PiiTag> list = new List<PiiTag>();
		RecursiveScrubJsonObject(new Regex(ComposePatterns(tagsToScrub), RegexOptions.IgnoreCase | RegexOptions.Compiled), dictionary, list);
		StringBuilder stringBuilder = new StringBuilder(HttpUtility.JavaScriptStringEncode(javaScriptSerializer.Serialize(dictionary)));
		stringBuilder = stringBuilder.Replace("{", "{{");
		stringBuilder = stringBuilder.Replace("}", "}}");
		stringBuilder = stringBuilder.Replace(PiiJsonStartSentinel, "{");
		stringBuilder = stringBuilder.Replace(PiiJsonEndSentinel, "}");
		ScrubbedPiiTag scrubbedPiiTag = ScrubInternal(stringBuilder.ToString(), list.ToArray());
		return new ScrubbedPiiTag(tag, scrubbedPiiTag.ScrubbedPii, scrubbedPiiTag.ObfuscatedList);
	}

	protected ScrubbedPiiTag SurgicallyScrubUrl(SurgicalUrlPiiTag tag)
	{
		if (tag == null)
		{
			throw new ArgumentNullException("tag", "Cannot scrub a null UrlPiiTag tag.");
		}
		if (string.IsNullOrWhiteSpace(tag.PiiData))
		{
			return new ScrubbedPiiTag(string.Empty);
		}
		if (tag.QueryParamsToScrub == null || tag.QueryParamsToScrub.Count <= 0)
		{
			return new ScrubbedPiiTag(tag.PiiData);
		}
		List<PiiTag> list = new List<PiiTag>();
		UriBuilder uriBuilder;
		try
		{
			uriBuilder = new UriBuilder(tag.PiiData);
		}
		catch (UriFormatException ex)
		{
			Log.TraceTag(6898944u, (LogCategory)429, Log.Level.Error, "Couldn't convert given url into UriBuilder object, stack trace: {0}", ex);
			return AutoScrubSelection(Pii.AutoGenericTag(tag.PiiData));
		}
		catch (Exception ex2)
		{
			if (ExceptionUtils.IsFatalException(ex2))
			{
				Log.TraceTag(6898945u, (LogCategory)429, Log.Level.Error, "Fatal exception. Scrubbing failed, exception : {0}", ex2);
				throw;
			}
			Log.TraceTag(6898946u, (LogCategory)429, Log.Level.Error, Pii.Scrub("Exception encountered, stack trace: {0}", Pii.AutoGenericTag(ex2.ToString())));
			return AutoScrubSelection(Pii.AutoGenericTag(tag.PiiData));
		}
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uriBuilder.Query);
		int num = 0;
		string[] allKeys = nameValueCollection.AllKeys;
		foreach (string text in allKeys)
		{
			foreach (string item in tag.QueryParamsToScrub)
			{
				if (text.Equals(item, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(nameValueCollection[text]))
				{
					list.Add(Pii.GenericTag(nameValueCollection[text]));
					nameValueCollection[text] = string.Format(CultureInfo.InvariantCulture, "{{{0}}}", new object[1] { checked(num++) });
					break;
				}
			}
		}
		uriBuilder.Query = nameValueCollection.ToString();
		ScrubbedPiiTag scrubbedPiiTag = ScrubInternal(uriBuilder.Uri.ToString(), list.ToArray());
		return new ScrubbedPiiTag(tag, scrubbedPiiTag.ScrubbedPii, scrubbedPiiTag.ObfuscatedList);
	}

	private static void RecursiveScrubJsonObject(Regex jsonPropertiesToScrubRegex, Dictionary<string, object> jsonObject, List<PiiTag> piiTags)
	{
		string[] array = jsonObject.Keys.ToArray();
		foreach (string text in array)
		{
			object obj = jsonObject[text];
			object[] array2 = obj as object[];
			Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
			bool flag = jsonPropertiesToScrubRegex.IsMatch(text);
			Regex regex = (flag ? new Regex(".*", RegexOptions.Compiled) : jsonPropertiesToScrubRegex);
			if (array2 != null)
			{
				RecursiveScrubJsonArray(regex, array2, piiTags);
			}
			else if (dictionary != null)
			{
				RecursiveScrubJsonObject(regex, dictionary, piiTags);
			}
			else if (flag)
			{
				jsonObject[text] = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3] { PiiJsonStartSentinel, piiTags.Count, PiiJsonEndSentinel });
				piiTags.Add(Pii.GenericTag(Convert.ToString(obj, CultureInfo.InvariantCulture)));
			}
		}
	}

	private static void RecursiveScrubJsonArray(Regex tagsToScrubRegex, object[] jsonArray, List<PiiTag> piiTags)
	{
		int num = -1;
		foreach (object obj in jsonArray)
		{
			num = checked(num + 1);
			object[] array = obj as object[];
			Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
			if (array != null)
			{
				RecursiveScrubJsonArray(tagsToScrubRegex, array, piiTags);
				continue;
			}
			if (dictionary != null)
			{
				RecursiveScrubJsonObject(tagsToScrubRegex, dictionary, piiTags);
				continue;
			}
			jsonArray[num] = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3] { PiiJsonStartSentinel, piiTags.Count, PiiJsonEndSentinel });
			piiTags.Add(Pii.GenericTag(Convert.ToString(obj, CultureInfo.InvariantCulture)));
		}
	}

	protected ScrubbedPiiTag AutoScrubSelection(AutoGenericPiiTag tag)
	{
		if (tag == null)
		{
			throw new ArgumentNullException("tag", "Cannot auto-scrub a null string.");
		}
		string piiData = tag.PiiData;
		PiiSelectionType piiSelection = tag.PiiSelection;
		StringBuilder stringBuilder = new StringBuilder();
		List<string> obfuscatedList = new List<string>();
		int length = piiData.Length;
		checked
		{
			switch (piiSelection)
			{
			case PiiSelectionType.ScanAll:
				AutoScrub(piiData, stringBuilder, obfuscatedList);
				break;
			case PiiSelectionType.ScanFirstBlock:
				if (length >= 1000)
				{
					AutoScrub(piiData.Substring(0, 1000), stringBuilder, obfuscatedList);
					stringBuilder.Append((length > 1000) ? piiData.Substring(1000) : string.Empty);
				}
				else
				{
					AutoScrub(piiData, stringBuilder, obfuscatedList);
				}
				break;
			case PiiSelectionType.ScanFirstAndLastHalfBlock:
				if (length >= 1000)
				{
					AutoScrub(piiData.Substring(0, 500), stringBuilder, obfuscatedList);
					stringBuilder.Append(piiData.Substring(500, length - 1000));
					AutoScrub(piiData.Substring(length - 500), stringBuilder, obfuscatedList);
				}
				else
				{
					AutoScrub(piiData, stringBuilder, obfuscatedList);
				}
				break;
			default:
				throw new NotImplementedException("Unknown PiiSelectionType: " + piiSelection);
			}
			return new ScrubbedPiiTag(tag, stringBuilder.ToString(), obfuscatedList);
		}
	}

	private void AutoScrub(string dataToScrub, StringBuilder obfuscatedData, List<string> obfuscatedList)
	{
		int num = 0;
		checked
		{
			foreach (Match item in _findPiiRegex.Matches(dataToScrub))
			{
				int index = item.Index;
				int num2 = item.Index + item.Length - 1;
				Log.ShipAssertTag(4761603u, (LogCategory)429, index >= num, "Found an overlapping regex match.");
				obfuscatedData.Append(dataToScrub.Substring(num, index - num));
				PiiTag tag = new PiiTag(IsEmail(item.Value) ? PiiType.SmtpAddress : PiiType.Generic, item.Value);
				ScrubbedPiiTag scrubbedPiiTag = ScrubTagWithFallback(tag);
				obfuscatedList.Add(scrubbedPiiTag.ScrubbedPii);
				obfuscatedData.Append(ConvertToShortHashTag(scrubbedPiiTag));
				num = num2 + 1;
			}
			obfuscatedData.Append(dataToScrub.Substring(num));
		}
	}

	protected bool IsEmail(string data)
	{
		return _emailRegex.IsMatch(data);
	}

	protected string ConvertToShortHash(string obfuscated)
	{
		if (obfuscated == null)
		{
			throw new FormatException("Cannot obtain short hash from a null obfuscated string.");
		}
		int num = obfuscated.IndexOf(PiiHashStartSentinel);
		if (num == -1)
		{
			throw new FormatException("Cannot find hash in Pii Tag: " + obfuscated);
		}
		return obfuscated.Substring(checked(num + PiiHashStartSentinel.Length), 4);
	}

	private string ConvertToShortHashTag(ScrubbedPiiTag scrubbedPii)
	{
		string scrubbedPii2 = scrubbedPii.ScrubbedPii;
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", PiiObfuscationStartSentinel, ConvertToShortHash(scrubbedPii2), PiiObfuscationEndSentinel, (scrubbedPii.TagType == PiiType.SmtpAddress) ? scrubbedPii2.Substring(checked(scrubbedPii2.IndexOf(PiiEndSentinel) + 1)) : string.Empty);
	}

	private static string ComposePatterns(params string[] patterns)
	{
		StringBuilder stringBuilder = new StringBuilder("(");
		stringBuilder.Append(string.Join("|", patterns));
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	protected string CreatePiiTable(List<string> obfuscatedList)
	{
		if (obfuscatedList == null || obfuscatedList.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(NewLine);
		stringBuilder.Append(PiiTableSentinel + NewLine);
		foreach (string obfuscated in obfuscatedList)
		{
			stringBuilder.AppendFormat("{0}{1}{2} = {3}", PiiObfuscationStartSentinel, ConvertToShortHash(obfuscated), PiiObfuscationEndSentinel, obfuscated);
			stringBuilder.AppendLine();
		}
		return stringBuilder.ToString();
	}

	protected static bool IsPiiScrubberEnabled()
	{
		return Config.GetValue("PiiScrubberEnabled", defaultValue: true);
	}
}
