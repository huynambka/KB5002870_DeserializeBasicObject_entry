using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal class SPAppTitleInfo
{
	private const string DefaultKeyName = "Default";

	private string defaultTitle;

	private Dictionary<int, string> titleDictionary = new Dictionary<int, string>();

	internal IList<int> Languages => titleDictionary.Keys.ToList();

	internal SPAppTitleInfo(string defaultTitle)
	{
		if (string.IsNullOrWhiteSpace(defaultTitle))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(2421068u, ULSCat.msoulscat_WSS_AppMarketplace, "defaultTitle", typeof(ArgumentException));
		}
		this.defaultTitle = defaultTitle;
	}

	private SPAppTitleInfo()
	{
	}

	internal void SetTitle(int lcid, string title)
	{
		if (string.IsNullOrWhiteSpace(title))
		{
			title = defaultTitle;
		}
		if (titleDictionary.ContainsKey(lcid))
		{
			titleDictionary[lcid] = title;
		}
		else
		{
			titleDictionary.Add(lcid, title);
		}
	}

	internal string GetTitle(int lcid)
	{
		if (!titleDictionary.TryGetValue(lcid, out var value))
		{
			return defaultTitle;
		}
		return value;
	}

	internal void LoadFromJson(string jsonString)
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		Dictionary<string, string> dictionary = javaScriptSerializer.Deserialize<Dictionary<string, string>>(jsonString);
		titleDictionary = new Dictionary<int, string>();
		defaultTitle = string.Empty;
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			int result = 0;
			if (string.Equals(item.Key, "Default", StringComparison.Ordinal))
			{
				defaultTitle = item.Value;
				continue;
			}
			if (int.TryParse(item.Key, out result))
			{
				titleDictionary.Add(result, item.Value);
				continue;
			}
			ULS.SendTraceTag(2376737u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Encounter invalid LCID '{0}' while parsing app title info", item.Key);
		}
	}

	internal string ToJson()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("Default", defaultTitle);
		foreach (int key in titleDictionary.Keys)
		{
			dictionary.Add(key.ToString(CultureInfo.InvariantCulture), titleDictionary[key]);
		}
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		return javaScriptSerializer.Serialize(dictionary);
	}

	internal static SPAppTitleInfo CreateFromJson(string jsonString)
	{
		SPAppTitleInfo sPAppTitleInfo = new SPAppTitleInfo();
		sPAppTitleInfo.LoadFromJson(jsonString);
		return sPAppTitleInfo;
	}
}
