using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST;

internal static class DelveCultureDataJsonParser
{
	public static DelveCultureData ParseDelveCultureDataFromRestResponse(string result)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		try
		{
			JObject val = (JObject)JObject.Parse(result)["d"];
			DelveCultureData delveCultureData = new DelveCultureData();
			Dictionary<string, string> dictionary = ((IEnumerable<JToken>)val["UserProfileProperties"][(object)"results"]).ToDictionary((JToken p) => (string)p[(object)"Key"], (JToken p) => (string)p[(object)"Value"]);
			delveCultureData.MUILanguages = ((dictionary["SPS-MUILanguages"] == null) ? new string[0] : dictionary["SPS-MUILanguages"].Split(','));
			delveCultureData.IsUsingCultureDefaultValues = GetNullableBoolean(dictionary, "SPS-RegionalSettings-FollowWeb");
			delveCultureData.Locale = GetNullableInt(dictionary, "SPS-Locale");
			delveCultureData.Calendar = GetNullableInt(dictionary, "SPS-CalendarType");
			delveCultureData.IsTime24 = GetNullableBoolean(dictionary, "SPS-Time24");
			return delveCultureData;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16848969u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Read Delve User CultureData REST response stream failed with exception: {0}.", ex);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Failed to parse SharePoint User Delve User CultureData.");
		}
	}

	private static bool? GetNullableBoolean(Dictionary<string, string> properties, string property)
	{
		if (!string.IsNullOrEmpty(properties[property]))
		{
			return Convert.ToBoolean(properties[property]);
		}
		return null;
	}

	private static int? GetNullableInt(Dictionary<string, string> properties, string property)
	{
		if (!string.IsNullOrEmpty(properties[property]))
		{
			return Convert.ToInt32(properties[property]);
		}
		return null;
	}
}
