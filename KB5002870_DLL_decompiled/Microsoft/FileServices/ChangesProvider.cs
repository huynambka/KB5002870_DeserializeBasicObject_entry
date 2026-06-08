using System;
using System.Linq;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileSync;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.FileServices;

internal class ChangesProvider
{
	private class FakeEarliestSyncToken
	{
		[JsonProperty(PropertyName = "n")]
		public string NormalToken { get; set; }

		[JsonProperty(PropertyName = "t")]
		public string TombstoneToken { get; set; }

		public static FakeEarliestSyncToken Deserialize(string token)
		{
			return JsonConvert.DeserializeObject<FakeEarliestSyncToken>(token);
		}

		public static string Serialize(FakeEarliestSyncToken token)
		{
			return JsonConvert.SerializeObject((object)token);
		}
	}

	private const string FakeEarliestModePrefix = "E";

	private static readonly ChangesProvider s_instance = new ChangesProvider(new SkySyncWrapper());

	private readonly ISkySync m_skySync;

	private static readonly Guid Base64EncodeDeltaTokenKillSwitch = Guid.Parse("cf95e75f-bd77-4767-9bf1-a0b42fbbdf4c");

	private static readonly Guid SupportDeltaEarliestKillSwitch = Guid.Parse("c7ebb760-18ef-4c64-b8b7-6c5eb9adc109");

	public static ChangesProvider Instance => s_instance;

	public ChangesProvider(ISkySync skySync)
	{
		if (skySync == null)
		{
			throw new ArgumentNullException("skySync");
		}
		m_skySync = skySync;
	}

	public string GetCurrentSyncToken(ISPListWrapper listWrapper, bool permissionMode = false)
	{
		string text = m_skySync.GetCurrentToken(listWrapper, permissionMode);
		if (!FeatureHelper.Instance.IsKilled(Base64EncodeDeltaTokenKillSwitch, "20180201", "Base64EncodeDeltaTokenKillSwitch"))
		{
			text = SPHttpUtility.Base64UrlEncode(text);
		}
		return text;
	}

	public SkySyncResult ExecuteSync(ISPListWrapper listWrapper, string token, int maxItemCount)
	{
		bool flag = FileServiceHelper.WasPreferenceSpecified("deltatraversepermissiongaps");
		if (flag && !FileServiceHelper.WasPreferenceSpecified("deltashowremovedasdeleted"))
		{
			throw new InvalidRequestFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Must also prefer deltashowremovedasdeleted when preferring deltatraversepermissiongaps");
		}
		FakeEarliestSyncToken fakeEarliestSyncToken = null;
		if (!string.IsNullOrEmpty(token))
		{
			if (token.Equals("latest", StringComparison.OrdinalIgnoreCase))
			{
				SkySyncResult skySyncResult = new SkySyncResult();
				skySyncResult.HasMoreResults = false;
				skySyncResult.Records = Enumerable.Empty<SyncRecordBase>();
				skySyncResult.Status = SkySyncStatus.Success;
				skySyncResult.Token = GetCurrentSyncToken(listWrapper, flag);
				return skySyncResult;
			}
			if (token.Equals("earliest", StringComparison.OrdinalIgnoreCase))
			{
				if (FeatureHelper.Instance.IsKilled(Base64EncodeDeltaTokenKillSwitch, "20180201", "Base64EncodeDeltaTokenKillSwitch") || FeatureHelper.Instance.IsKilled(SupportDeltaEarliestKillSwitch, "20180201", "SupportDeltaEarliestKillSwitch"))
				{
					throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "'earliest' is not supported on this endpoint");
				}
				fakeEarliestSyncToken = new FakeEarliestSyncToken();
				token = null;
			}
			else
			{
				if (!token.Contains(";"))
				{
					token = SPHttpUtility.Base64UrlDecode(token);
				}
				else
				{
					SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(35992281u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Received a token that was not base64 encoded");
				}
				if (token.StartsWith("E{"))
				{
					fakeEarliestSyncToken = FakeEarliestSyncToken.Deserialize(token.Substring("E".Length));
					token = fakeEarliestSyncToken.TombstoneToken ?? fakeEarliestSyncToken.NormalToken;
				}
			}
		}
		SkySyncResult skySyncResult2 = m_skySync.ExecuteSync(listWrapper, token, maxItemCount, flag);
		if (skySyncResult2.Status == SkySyncStatus.Success)
		{
			if (fakeEarliestSyncToken != null)
			{
				FakeEarliestSyncToken fakeEarliestSyncToken2 = null;
				if (fakeEarliestSyncToken.TombstoneToken != null)
				{
					if (skySyncResult2.HasMoreResults)
					{
						FakeEarliestSyncToken fakeEarliestSyncToken3 = new FakeEarliestSyncToken();
						fakeEarliestSyncToken3.NormalToken = fakeEarliestSyncToken.NormalToken;
						fakeEarliestSyncToken3.TombstoneToken = skySyncResult2.Token;
						fakeEarliestSyncToken2 = fakeEarliestSyncToken3;
					}
					else
					{
						skySyncResult2.Token = fakeEarliestSyncToken.NormalToken;
					}
				}
				else
				{
					FakeEarliestSyncToken fakeEarliestSyncToken4 = new FakeEarliestSyncToken();
					fakeEarliestSyncToken4.NormalToken = skySyncResult2.Token;
					fakeEarliestSyncToken2 = fakeEarliestSyncToken4;
					if (!skySyncResult2.HasMoreResults)
					{
						fakeEarliestSyncToken2.TombstoneToken = m_skySync.GetTombstoneToken(listWrapper, maxItemCount, flag);
					}
				}
				if (fakeEarliestSyncToken2 != null)
				{
					skySyncResult2.HasMoreResults = true;
					skySyncResult2.Token = "E" + FakeEarliestSyncToken.Serialize(fakeEarliestSyncToken2);
				}
			}
			if (!FeatureHelper.Instance.IsKilled(Base64EncodeDeltaTokenKillSwitch, "20180201", "Base64EncodeDeltaTokenKillSwitch"))
			{
				skySyncResult2.Token = SPHttpUtility.Base64UrlEncode(skySyncResult2.Token);
			}
		}
		return skySyncResult2;
	}
}
