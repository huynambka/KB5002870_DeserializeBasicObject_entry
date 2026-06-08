using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020034A0 RID: 13472
	internal class SyncRestrictions
	{
		// Token: 0x1700A1FD RID: 41469
		// (get) Token: 0x0601F689 RID: 128649 RVA: 0x00ACAE89 File Offset: 0x00AC9089
		// (set) Token: 0x0601F68A RID: 128650 RVA: 0x00ACAE91 File Offset: 0x00AC9091
		public SyncRestrictedFeatures ReadOnlyFeatures { get; set; }

		// Token: 0x1700A1FE RID: 41470
		// (get) Token: 0x0601F68B RID: 128651 RVA: 0x00ACAE9A File Offset: 0x00AC909A
		// (set) Token: 0x0601F68C RID: 128652 RVA: 0x00ACAEA2 File Offset: 0x00AC90A2
		public SyncRestrictedFeatures BlockingFeatures { get; set; }

		// Token: 0x1700A1FF RID: 41471
		// (get) Token: 0x0601F68D RID: 128653 RVA: 0x00ACAEAB File Offset: 0x00AC90AB
		// (set) Token: 0x0601F68E RID: 128654 RVA: 0x00ACAEB3 File Offset: 0x00AC90B3
		public Exception Exception { get; set; }

		// Token: 0x0601F68F RID: 128655 RVA: 0x00ACAEBC File Offset: 0x00AC90BC
		public static SyncRestrictions GetSyncRestrictions(SPList list, SyncClientInfo clientInfo, SyncRestrictedFeatureCheckType types, bool includeException)
		{
			SyncRestrictions syncRestrictions = new SyncRestrictions();
			foreach (KeyValuePair<SyncRestrictedFeatures, RestrictedFeatureChecker> keyValuePair in SyncRestrictions.featureCheckerMap)
			{
				SyncRestrictedFeatures key = keyValuePair.Key;
				RestrictedFeatureChecker value = keyValuePair.Value;
				if (types.HasFlag(value.Type) && !clientInfo.WriteCapabilities.HasFlag(key) && value.IsFeatureActive(list, clientInfo))
				{
					bool flag = clientInfo.ReadCapabilities.HasFlag(key);
					ULS.SendTraceTag(18409482U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Restricted feature [{0}] is active. Client can read: {1}", new object[]
					{
						key.ToString(),
						flag
					});
					if (flag)
					{
						syncRestrictions.ReadOnlyFeatures |= key;
					}
					else
					{
						syncRestrictions.BlockingFeatures |= key;
						if (includeException && clientInfo != null)
						{
							syncRestrictions.Exception = (SyncUtils.IsMacBetaClient(clientInfo.Version, clientInfo.UserAgentType) ? value.MacBetaClientException : value.Exception);
							break;
						}
					}
				}
			}
			return syncRestrictions;
		}

		// Token: 0x0601F690 RID: 128656 RVA: 0x00ACB018 File Offset: 0x00AC9218
		internal static SyncRestrictedFeatures ParseCapabilities(SyncRequestContext requestContext, HeaderType header)
		{
			SyncRestrictedFeatures syncRestrictedFeatures = SyncRestrictedFeatures.None;
			string empty = string.Empty;
			if (requestContext.Headers.TryGetValue(header, out empty))
			{
				string[] array = empty.Split(SyncConstants.CommaDelimiter, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text in array)
				{
					SyncRestrictedFeatures syncRestrictedFeatures2 = SyncRestrictedFeatures.None;
					if (SyncRestrictions.featureNameMap.TryGetValue(text.Trim(), out syncRestrictedFeatures2))
					{
						syncRestrictedFeatures |= syncRestrictedFeatures2;
					}
					else
					{
						ULS.SendTraceTag(18409484U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "ParseCapabilities - Invalid capability string: {0}", new object[] { text });
					}
				}
			}
			ULS.SendTraceTag(18409485U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "ParseCapabilities - Parsed capabilities for header [{0}] from [{1}] are [{2}].", new object[]
			{
				header.ToString(),
				empty,
				syncRestrictedFeatures
			});
			return syncRestrictedFeatures;
		}

		// Token: 0x04019CC1 RID: 105665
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

		// Token: 0x04019CC2 RID: 105666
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
	}
}
