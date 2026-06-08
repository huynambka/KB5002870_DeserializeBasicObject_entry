using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Internal;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.Analytics;

internal static class SpoSignalToOlsEquivalentMapper
{
	internal const string ModifyActionType = "Modified";

	internal const string ViewedActionType = "Viewed";

	internal const string ModifyActionEntitySet = "ModifyActions";

	internal const string AccessActionEntitySet = "AccessActions";

	internal const string ResourcePropertyName = "Resource@odata.bind";

	internal const string ResourceTitlePropertyName = "ResourceTitle";

	internal const string AppUsedPropertyName = "AppUsed";

	internal const string DeviceTypePropertyName = "DeviceType";

	internal const string ClientTimestampPropertyName = "ClientTimestamp";

	internal const string IsUndoPropertyName = "IsUndo";

	internal const string ResourceTypePropertyName = "ResourceType";

	private static readonly Guid S2ODontUseEmailAddressWhenPostingKillSwitch = new Guid("2320200a-93fd-41e0-8e5c-2f5b2db8121b");

	internal static readonly string GraphApiSuffix = "/api/beta/me/";

	internal static readonly IDictionary<string, string> SignalActionTypeToOlsEntitySetMapping = new Dictionary<string, string>
	{
		{ "Modified", "ModifyActions" },
		{ "Viewed", "AccessActions" }
	};

	internal static bool TryConstructPostData(object value, out string jsonData)
	{
		jsonData = null;
		if (value != null)
		{
			try
			{
				jsonData = JsonConvert.SerializeObject(value);
				return true;
			}
			catch (JsonException)
			{
				return false;
			}
		}
		return false;
	}

	internal static string ConstructOlsOfficeGraphEntitySetUrl(string entitySet)
	{
		return GraphApiSuffix + entitySet;
	}

	internal static bool IsMappableSignalActionType(string actionType)
	{
		return SignalActionTypeToOlsEntitySetMapping.ContainsKey(actionType);
	}

	internal static bool TryConstructFileResourceUrl(Dictionary<string, string> dictionary, string smtpAddress, out Uri fileUrl)
	{
		fileUrl = null;
		if (dictionary == null)
		{
			return false;
		}
		if (!dictionary.TryGetValue("MailboxType", out var value) || string.IsNullOrEmpty(value) || (!string.Equals(value, "Users", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "Groups", StringComparison.OrdinalIgnoreCase)))
		{
			value = "Users";
		}
		if (!dictionary.TryGetValue("Mailbox", out var value2) || string.IsNullOrEmpty(value2))
		{
			value2 = smtpAddress;
		}
		if (dictionary.ContainsKey("SiteId") && dictionary.ContainsKey("ListId") && dictionary.ContainsKey("UniqueId") && dictionary.ContainsKey("WebId") && Guid.TryParse(dictionary["SiteId"], out var result) && Guid.TryParse(dictionary["WebId"], out var result2) && Guid.TryParse(dictionary["UniqueId"], out var result3) && Guid.TryParse(dictionary["ListId"], out var result4))
		{
			fileUrl = new Uri(string.Format("{0}('{1}')/Files('SPOID_{2}_{3}')", value, SPKillSwitch.IsActivated(S2ODontUseEmailAddressWhenPostingKillSwitch, "04/19/2018", "FAST_S2O_DontUseEmailAddressWhenPostingKillSwitch") ? value2 : "me", FileIdHelper.EncodeDriveId(result, result2, result4), FileIdHelper.EncodeFileId(result, result2, result3)), UriKind.Relative);
			return true;
		}
		return false;
	}

	internal static string ConstructOlsResourceString(Dictionary<string, string> dictionary, string smtpAddress, string id, out bool logicalIdConstructed)
	{
		Uri uri = ConstructOlsResourceUri(dictionary, smtpAddress, id, out logicalIdConstructed);
		if (!(uri == null))
		{
			return uri.ToString();
		}
		return null;
	}

	internal static Uri ConstructOlsResourceUri(Dictionary<string, string> dictionary, string smtpAddress, string id, out bool logicalIdConstructed)
	{
		logicalIdConstructed = false;
		if (TryConstructFileResourceUrl(dictionary, smtpAddress, out var fileUrl))
		{
			logicalIdConstructed = true;
			return fileUrl;
		}
		return new Uri($"Users('{smtpAddress}')/Files('SPOURL_{FileIdHelper.Base64UrlEncode(id)}')", UriKind.Relative);
	}

	internal static IDictionary<string, object> ConvertSignalToActionNodeData(AnalyticsSignal signal, string smtpAddress, out string entitySet, out bool logicalIdConstructed)
	{
		if (signal == null || signal.Action == null || signal.Action.ActionType == null || signal.Actor == null || signal.Actor.Id == null || !IsMappableSignalActionType(signal.Action.ActionType) || signal.Item == null || string.IsNullOrEmpty(signal.Item.Id))
		{
			entitySet = null;
			logicalIdConstructed = false;
			return null;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("AppUsed", signal.Source);
		dictionary.Add("ClientTimestamp", (DateTimeOffset)signal.Action.UserTime);
		dictionary.Add("IsUndo", false);
		dictionary.Add("ResourceTitle", signal.Item.Id);
		dictionary.Add("ResourceType", string.Empty);
		dictionary.Add("DeviceType", string.Empty);
		dictionary.Add("Resource@odata.bind", string.Empty);
		Dictionary<string, object> dictionary2 = dictionary;
		dictionary2["Resource@odata.bind"] = ConstructOlsResourceString(signal.Item.Properties, smtpAddress, signal.Item.Id, out logicalIdConstructed);
		entitySet = SignalActionTypeToOlsEntitySetMapping[signal.Action.ActionType];
		return dictionary2;
	}
}
