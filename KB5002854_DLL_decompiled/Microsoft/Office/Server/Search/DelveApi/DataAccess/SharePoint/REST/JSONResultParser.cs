using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST;

internal static class JSONResultParser
{
	public static DelveConfigData ParseDelveConfigDataFromRESTResponse(string result)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		try
		{
			JObject val = (JObject)JObject.Parse(result)["d"];
			DelveConfigData delveConfigData = new DelveConfigData();
			delveConfigData.UserDisplayName = ((object)val["DisplayName"]).ToString();
			delveConfigData.UserEmail = ((object)val["Email"]).ToString();
			delveConfigData.OneDriveUrl = ((object)val["PersonalUrl"]).ToString();
			Dictionary<string, string> dictionary = ((IEnumerable<JToken>)(JArray)val["UserProfileProperties"][(object)"results"]).ToDictionary((JToken p) => (string)p[(object)"Key"], (JToken p) => (string)p[(object)"Value"]);
			delveConfigData.UserId = dictionary["SID"];
			delveConfigData.UserAadObjectId = dictionary["msOnline-ObjectId"];
			delveConfigData.MUILanguages = ((dictionary["SPS-MUILanguages"] == null) ? new string[0] : dictionary["SPS-MUILanguages"].Split(','));
			delveConfigData.IsRegionalSettingsFollowWeb = GetNullableBoolean(dictionary, "SPS-RegionalSettings-FollowWeb");
			delveConfigData.Locale = GetNullableInt(dictionary, "SPS-Locale");
			delveConfigData.Calendar = GetNullableInt(dictionary, "SPS-CalendarType");
			delveConfigData.IsTime24 = GetNullableBoolean(dictionary, "SPS-Time24");
			delveConfigData.IsUserOptedOut = !string.IsNullOrEmpty(dictionary["OfficeGraphEnabled"]) && !Convert.ToBoolean(dictionary["OfficeGraphEnabled"]);
			delveConfigData.PulsePeopleMRU = dictionary["PulseMRUPeople"];
			delveConfigData.DelveFlags = GetNullableInt(dictionary, "DelveFlags");
			delveConfigData.UserProfilePictureUrl = dictionary["PictureURL"];
			return delveConfigData;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9304022u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Read Delve User ConfigData REST response stream failed with exception: {0}.", ex);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Failed to parse SharePoint User Delve User ConfigData.");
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
