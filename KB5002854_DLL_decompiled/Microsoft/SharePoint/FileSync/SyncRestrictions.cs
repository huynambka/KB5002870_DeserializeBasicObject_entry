using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal class SyncRestrictions
{
	private static Dictionary<SyncRestrictedFeatures, RestrictedFeatureChecker> featureCheckerMap = new Dictionary<SyncRestrictedFeatures, RestrictedFeatureChecker>
	{
		{
			SyncRestrictedFeatures.ForceCheckOut,
			new ForceCheckOutChecker()
		},
		{
			SyncRestrictedFeatures.RequiredColumn,
			new RequiredColumnChecker()
		},
		{
			SyncRestrictedFeatures.ContentApproval,
			new ContentApprovalChecker()
		},
		{
			SyncRestrictedFeatures.Irm,
			new IrmChecker()
		},
		{
			SyncRestrictedFeatures.ExcludeFromOfflineClient,
			new ExcludeFromOfflineClientChecker()
		},
		{
			SyncRestrictedFeatures.DraftItemSecurity,
			new DraftItemSecurityChecker()
		},
		{
			SyncRestrictedFeatures.ItemLevelPermissions,
			new ItemLevelPermissionsChecker()
		}
	};

	private static Dictionary<string, SyncRestrictedFeatures> featureNameMap = new Dictionary<string, SyncRestrictedFeatures>
	{
		{
			SyncRestrictedFeatures.ForceCheckOut.ToString(),
			SyncRestrictedFeatures.ForceCheckOut
		},
		{
			SyncRestrictedFeatures.RequiredColumn.ToString(),
			SyncRestrictedFeatures.RequiredColumn
		},
		{
			SyncRestrictedFeatures.ContentApproval.ToString(),
			SyncRestrictedFeatures.ContentApproval
		},
		{
			SyncRestrictedFeatures.Irm.ToString(),
			SyncRestrictedFeatures.Irm
		},
		{
			SyncRestrictedFeatures.DraftItemSecurity.ToString(),
			SyncRestrictedFeatures.DraftItemSecurity
		},
		{
			SyncRestrictedFeatures.Permissions.ToString(),
			SyncRestrictedFeatures.Permissions
		}
	};

	public SyncRestrictedFeatures ReadOnlyFeatures { get; set; }

	public SyncRestrictedFeatures BlockingFeatures { get; set; }

	public Exception Exception { get; set; }

	public static SyncRestrictions GetSyncRestrictions(SPList list, SyncClientInfo clientInfo, SyncRestrictedFeatureCheckType types, bool includeException)
	{
		SyncRestrictions syncRestrictions = new SyncRestrictions();
		foreach (KeyValuePair<SyncRestrictedFeatures, RestrictedFeatureChecker> item in featureCheckerMap)
		{
			SyncRestrictedFeatures key = item.Key;
			RestrictedFeatureChecker value = item.Value;
			if (!types.HasFlag(value.Type) || clientInfo.WriteCapabilities.HasFlag(key) || !value.IsFeatureActive(list, clientInfo))
			{
				continue;
			}
			bool flag = clientInfo.ReadCapabilities.HasFlag(key);
			ULS.SendTraceTag(18409482u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Restricted feature [{0}] is active. Client can read: {1}", key.ToString(), flag);
			if (flag)
			{
				syncRestrictions.ReadOnlyFeatures |= key;
				continue;
			}
			syncRestrictions.BlockingFeatures |= key;
			if (!includeException || clientInfo == null)
			{
				continue;
			}
			syncRestrictions.Exception = (SyncUtils.IsMacBetaClient(clientInfo.Version, clientInfo.UserAgentType) ? value.MacBetaClientException : value.Exception);
			break;
		}
		return syncRestrictions;
	}

	internal static SyncRestrictedFeatures ParseCapabilities(SyncRequestContext requestContext, HeaderType header)
	{
		SyncRestrictedFeatures syncRestrictedFeatures = SyncRestrictedFeatures.None;
		string value = string.Empty;
		if (requestContext.Headers.TryGetValue(header, out value))
		{
			string[] array = value.Split(SyncConstants.CommaDelimiter, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string text in array2)
			{
				SyncRestrictedFeatures value2 = SyncRestrictedFeatures.None;
				if (featureNameMap.TryGetValue(text.Trim(), out value2))
				{
					syncRestrictedFeatures |= value2;
					continue;
				}
				ULS.SendTraceTag(18409484u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "ParseCapabilities - Invalid capability string: {0}", text);
			}
		}
		ULS.SendTraceTag(18409485u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "ParseCapabilities - Parsed capabilities for header [{0}] from [{1}] are [{2}].", header.ToString(), value, syncRestrictedFeatures);
		return syncRestrictedFeatures;
	}
}
