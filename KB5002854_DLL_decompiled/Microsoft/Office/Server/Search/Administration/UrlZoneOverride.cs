using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

public sealed class UrlZoneOverride
{
	private Dictionary<SPUrlZone, Dictionary<string, string>> UrlZoneMap { get; set; }

	private Dictionary<SPUrlZone, Dictionary<string, string>> ReverseUrlZoneMap { get; set; }

	internal event EventHandler UrlZoneMapUpdated;

	internal UrlZoneOverride(EventHandler notify)
	{
		UrlZoneMap = new Dictionary<SPUrlZone, Dictionary<string, string>>();
		ReverseUrlZoneMap = new Dictionary<SPUrlZone, Dictionary<string, string>>();
		UrlZoneMapUpdated += notify;
	}

	internal UrlZoneOverride(Dictionary<SPUrlZone, Dictionary<string, string>> urlZoneOverrideMap, EventHandler notify)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		UrlZoneMapUpdated += notify;
		if (urlZoneOverrideMap == null)
		{
			string output = "UrlZoneOverride: Url zone override map is null on init.";
			ULS.SendTraceTag(9000091u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, output);
			throw new NullReferenceException();
		}
		UrlZoneMap = urlZoneOverrideMap;
		ReverseUrlZoneMap = new Dictionary<SPUrlZone, Dictionary<string, string>>();
		foreach (KeyValuePair<SPUrlZone, Dictionary<string, string>> item in UrlZoneMap)
		{
			SPUrlZone key = item.Key;
			Dictionary<string, string> value = item.Value;
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (KeyValuePair<string, string> item2 in value)
			{
				string key2 = item2.Key;
				string value2 = item2.Value;
				dictionary.Add(value2, key2);
			}
			ReverseUrlZoneMap.Add(key, dictionary);
		}
	}

	public bool IsActive()
	{
		if (UrlZoneMap != null && UrlZoneMap.Count > 0)
		{
			return true;
		}
		return false;
	}

	public void Add(SPUrlZone zone, string publicUrl, string internalUrl)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (!ValidateUrl(publicUrl, out var uriString))
		{
			throw new UrlZoneOverrideValidationFailure("UrlZoneOverride -- Invalid 'PublicUrl'.");
		}
		publicUrl = uriString;
		if (!ValidateUrl(internalUrl, out uriString))
		{
			throw new UrlZoneOverrideValidationFailure("UrlZoneOverride -- Invalid 'InternalUrl'.");
		}
		internalUrl = uriString;
		Dictionary<string, string> value = null;
		Dictionary<string, string> value2 = null;
		if (UrlZoneMap.TryGetValue(zone, out value) && ReverseUrlZoneMap.TryGetValue(zone, out value2))
		{
			if (value.ContainsKey(publicUrl))
			{
				string text = $"UrlZoneOverride -- Given 'PublicUrl' - {publicUrl} for 'SPZone' - {zone} is already present, and mapped to 'InternalUrl' - {value[publicUrl]}.";
				ULS.SendTraceTag(9000092u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, text);
				throw new UrlZoneOverrideDuplicateEntry(text);
			}
			if (value2.ContainsKey(internalUrl))
			{
				string text2 = $"UrlZoneOverride -- Given 'InternalUrl' - {internalUrl} for 'SPZone' - {zone} is already present, and mapped to 'PublicUrl' - {value2[internalUrl]}.";
				ULS.SendTraceTag(9000093u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, text2);
				throw new UrlZoneOverrideDuplicateEntry(text2);
			}
			UrlZoneMap[zone].Add(publicUrl, internalUrl);
			ReverseUrlZoneMap[zone].Add(internalUrl, publicUrl);
			string output = $"UrlZoneOverride -- Added mapping for 'SPZone' - {zone}, 'PublicUrl' - {publicUrl}, 'InternalURL' - {internalUrl}.";
			ULS.SendTraceTag(9000094u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, output);
		}
		else
		{
			UrlZoneMap.Add(zone, new Dictionary<string, string> { { publicUrl, internalUrl } });
			ReverseUrlZoneMap.Add(zone, new Dictionary<string, string> { { internalUrl, publicUrl } });
			string output2 = $"UrlZoneOverride -- Added mapping for 'SPZone' - {zone}, 'PublicUrl' - {publicUrl}, 'InternalUrl' - {internalUrl}.";
			ULS.SendTraceTag(9000095u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, output2);
		}
		this.UrlZoneMapUpdated(this, null);
	}

	public void Remove(SPUrlZone zone)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (UrlZoneMap.ContainsKey(zone))
		{
			UrlZoneMap.Remove(zone);
			if (ReverseUrlZoneMap.ContainsKey(zone))
			{
				ReverseUrlZoneMap.Remove(zone);
			}
			else
			{
				string output = $"UrlZoneOverride -- Could not find override inverted mapping for 'SPZone' - {zone}.";
				ULS.SendTraceTag(9000096u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, output);
			}
			string output2 = $"UrlZoneOverride -- Removed all mappings for 'SPZone' - {zone}.";
			ULS.SendTraceTag(9000097u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, output2);
			this.UrlZoneMapUpdated(this, null);
			return;
		}
		string text = $"UrlZoneOverride -- No mappings defined for 'SPZone' - {zone}.";
		ULS.SendTraceTag(9000098u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, text);
		throw new UrlZoneOverrideMappingNotFound(text);
	}

	public void Remove(SPUrlZone zone, string publicUrl)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		if (!ValidateUrl(publicUrl, out var uriString))
		{
			throw new UrlZoneOverrideValidationFailure("UrlZoneOverride - Invalid 'PublicUrl' detected.");
		}
		publicUrl = uriString;
		if (UrlZoneMap.ContainsKey(zone))
		{
			if (UrlZoneMap[zone].ContainsKey(publicUrl))
			{
				string text = UrlZoneMap[zone][publicUrl];
				UrlZoneMap[zone].Remove(publicUrl);
				if (ReverseUrlZoneMap.ContainsKey(zone) && ReverseUrlZoneMap[zone].ContainsKey(text))
				{
					ReverseUrlZoneMap[zone].Remove(text);
				}
				else
				{
					string output = $"UrlZoneOverride - Could not find override inverted mapping for 'SPZone' - {zone}, 'Url' - {text}";
					ULS.SendTraceTag(9000099u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, output);
				}
				string output2 = $"UrlZoneOverride - Removed mapping for 'SPZone' - {zone} 'PublicUrl' - {publicUrl}.";
				ULS.SendTraceTag(9000129u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, output2);
				if (UrlZoneMap[zone].Count == 0)
				{
					UrlZoneMap.Remove(zone);
					if (ReverseUrlZoneMap[zone].Count == 0)
					{
						ReverseUrlZoneMap.Remove(zone);
					}
					else
					{
						string output3 = $"UrlZoneOverride - Attempt to clean non-empty collection for inverted map for 'SPZone' - {zone}";
						ULS.SendTraceTag(9000130u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, output3);
					}
					output2 = $"UrlZoneOverride - Cleaned up 'SPZone' - {zone}.";
					ULS.SendTraceTag(9000131u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, output2);
				}
				this.UrlZoneMapUpdated(this, null);
				return;
			}
			string text2 = $"UrlZoneOverride - Could not find 'PublicUrl' - {publicUrl} in 'SPZone' - {zone}";
			ULS.SendTraceTag(9000128u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, text2);
			throw new UrlZoneOverrideMappingNotFound(text2);
		}
		string text3 = $"UrlZoneOverride - Provided 'SPZone' - {zone} does not exist in the override mapping.";
		ULS.SendTraceTag(9000132u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, text3);
		throw new UrlZoneOverrideMappingNotFound(text3);
	}

	public IDictionary<SPUrlZone, Dictionary<string, string>> Get()
	{
		return UrlZoneMap;
	}

	public IDictionary<string, string> Get(SPUrlZone zone)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (UrlZoneMap.ContainsKey(zone))
		{
			return UrlZoneMap[zone];
		}
		return null;
	}

	public void Clear()
	{
		if (IsActive())
		{
			UrlZoneMap.Clear();
			ReverseUrlZoneMap.Clear();
			this.UrlZoneMapUpdated(this, null);
		}
	}

	internal IDictionary<string, string> GetReverse(SPUrlZone zone)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (ReverseUrlZoneMap.ContainsKey(zone))
		{
			return ReverseUrlZoneMap[zone];
		}
		return null;
	}

	internal IDictionary<SPUrlZone, Dictionary<string, string>> GetReverse()
	{
		return ReverseUrlZoneMap;
	}

	internal void OnUrlZoneMapUpdated(EventArgs e)
	{
		this.UrlZoneMapUpdated?.Invoke(this, e);
	}

	private bool ValidateUrl(string url, out string uriString)
	{
		Uri result = null;
		if (string.IsNullOrEmpty(url) || !Uri.TryCreate(url, UriKind.Absolute, out result))
		{
			uriString = string.Empty;
			return false;
		}
		if (result == null)
		{
			uriString = null;
			return false;
		}
		uriString = result.ToString();
		uriString = uriString.TrimEnd('/');
		return true;
	}
}
