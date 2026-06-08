using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.Signals;

internal static class SignalValidator
{
	public static void Validate(IEnumerable<RequestSignal> requestSignals)
	{
		foreach (RequestSignal requestSignal in requestSignals)
		{
			Validate(requestSignal);
		}
	}

	private static void Validate(RequestSignal requestSignal)
	{
		switch (requestSignal.Type)
		{
		case RequestSignalType.Clicked:
			VerifySignalProperties(new string[6] { requestSignal.ImpressionId, requestSignal.DocumentId, requestSignal.DocumentPosition, requestSignal.DocumentUrl, requestSignal.SourcePage, requestSignal.ClickType }, new string[6] { "ImpressionId", "DocumentId", "DocumentPosition", "DocumentUrl", "SourcePage", "ClickType" });
			break;
		case RequestSignalType.Shown:
			VerifySignalProperties(new string[2] { requestSignal.ImpressionId, requestSignal.SourcePage }, new string[2] { "ImpressionId", "SourcePage" }, new Dictionary<string, string>[1] { requestSignal.Items }, new string[1] { "Items" });
			break;
		case RequestSignalType.Elevated:
			VerifySignalProperties(new string[2] { requestSignal.Context, requestSignal.UserEmail }, new string[2] { "Context", "UserEmail" });
			break;
		case RequestSignalType.ProfileViewed:
			VerifySignalProperties(new string[1] { requestSignal.UserEmail }, new string[1] { "UserEmail" });
			break;
		case RequestSignalType.Tag:
		case RequestSignalType.Untag:
		{
			bool flag = !string.IsNullOrEmpty(requestSignal.DocumentUrl);
			bool flag2 = !string.IsNullOrEmpty(requestSignal.UserEmail);
			if (flag == flag2)
			{
				if (!flag)
				{
					ThrowMissingSignalPropertyException("DocumentUrl or UserEmail");
				}
				throw new MiddleTierBadRequestException(DelveApiErrorCode.SignalStorePostFailedInvalidParameter, "Signal type {0} can't have both DocumentUrl and UserEmail specified.", requestSignal.Type);
			}
			VerifySignalProperties(new string[1] { requestSignal.TagName }, new string[1] { "TagName" });
			break;
		}
		case RequestSignalType.Follow:
		case RequestSignalType.UnFollow:
			if (string.IsNullOrEmpty(requestSignal.DocumentUrl) && string.IsNullOrEmpty(requestSignal.TagName))
			{
				ThrowMissingSignalPropertyException("DocumentUrl or TagName");
			}
			break;
		case RequestSignalType.Unknown:
			throw new MiddleTierBadRequestException(DelveApiErrorCode.SignalStorePostFailedInvalidParameter, "Signal type {0} not supported.", requestSignal.Type);
		case RequestSignalType.FeedConsumed:
		case RequestSignalType.Like:
		case RequestSignalType.Unlike:
			break;
		}
	}

	private static void VerifySignalProperties(IList<string> stringProperties, IEnumerable<string> stringPropertiesNames, IList<Dictionary<string, string>> dictionaryProperties = null, IList<string> dictionaryPropertiesNames = null)
	{
		for (int i = 0; i < stringProperties.Count(); i++)
		{
			if (string.IsNullOrEmpty(stringProperties.ElementAt(i)))
			{
				ThrowMissingSignalPropertyException(stringPropertiesNames.ElementAt(i));
			}
		}
		if (dictionaryProperties == null || dictionaryPropertiesNames == null)
		{
			return;
		}
		for (int j = 0; j < dictionaryProperties.Count(); j++)
		{
			Dictionary<string, string> dictionary = dictionaryProperties.ElementAt(j);
			string dictionaryName = dictionaryPropertiesNames.ElementAt(j);
			if (dictionary == null || dictionary.Count == 0)
			{
				ThrowMissingSignalPropertyException(dictionaryName);
			}
			VerifySignalProperties(dictionary.Values.ToList(), dictionary.Keys.Select((string k) => $"{dictionaryName}.{k}"));
		}
	}

	private static void ThrowMissingSignalPropertyException(string propertyName)
	{
		throw new MiddleTierBadRequestException(DelveApiErrorCode.SignalStorePostFailedInvalidParameter, "Incomplete signal payload. {0} property that was expected to be set was not found.", propertyName);
	}
}
