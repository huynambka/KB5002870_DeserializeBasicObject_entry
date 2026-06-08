using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.NlpBase.Phonetic;

namespace Microsoft.Office.Server.Search.Query.PeopleNickNames;

internal static class Language
{
	private static readonly Dictionary<int, int> _surrogateToSupported;

	private static readonly object SyncRoot;

	private static readonly Dictionary<string, int> SupportedSurrogates;

	static Language()
	{
		SyncRoot = new object();
		SupportedSurrogates = new Dictionary<string, int>
		{
			{ "en-", 1033 },
			{ "de-", 1031 },
			{ "nl-", 1043 },
			{ "es-", 3082 }
		};
		lock (SyncRoot)
		{
			if (_surrogateToSupported != null)
			{
				return;
			}
			_surrogateToSupported = new Dictionary<int, int>();
			var enumerable = from ssl in Language.SurrogateToSupportedLocaleMapping
				where ssl.Key.Length > 2
				join ss in SupportedSurrogates on ssl.Key.Substring(0, 3) equals ss.Key
				select new
				{
					surrogateName = ssl.Key,
					mappedToLCID = ss.Value
				};
			foreach (var item in enumerable)
			{
				try
				{
					CultureInfo cultureInfo = new CultureInfo(item.surrogateName);
					if ((cultureInfo.CultureTypes & CultureTypes.UserCustomCulture) == 0)
					{
						_surrogateToSupported.Add(cultureInfo.LCID, item.mappedToLCID);
					}
				}
				catch (CultureNotFoundException)
				{
				}
				catch (ArgumentNullException)
				{
				}
			}
		}
	}

	public static bool ValidateLanguageAndFetchLcid(string queryLang, out int queryLCID, out string outMessage)
	{
		queryLCID = 0;
		outMessage = null;
		if (string.IsNullOrEmpty(queryLang))
		{
			outMessage = string.Format(CultureInfo.InvariantCulture, "Nickname expansion is not supported for query language: {0}.", new object[1] { queryLang });
			return false;
		}
		try
		{
			queryLCID = new CultureInfo(queryLang).LCID;
		}
		catch (Exception ex)
		{
			outMessage = string.Format(CultureInfo.InvariantCulture, "Nickname expansion is not supported for query language: {0}. Exception: {1}.", new object[2] { queryLang, ex.Message });
			return false;
		}
		return true;
	}

	public static bool MapSurrogateVariantsToSupportedLocale(ref int lcid)
	{
		if (!_surrogateToSupported.ContainsKey(lcid))
		{
			return false;
		}
		lcid = _surrogateToSupported[lcid];
		return true;
	}
}
