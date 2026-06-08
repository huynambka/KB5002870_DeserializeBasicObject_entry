using System;
using Microsoft.SharePoint.Diagnostics.ULSEventTemplates;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002C54 RID: 11348
	internal class ULSEvent : ULSEventBase
	{
		// Token: 0x0601B7B7 RID: 112567 RVA: 0x00966CE5 File Offset: 0x00964EE5
		protected ULSEvent(uint value)
			: base(value)
		{
		}

		// Token: 0x17008D45 RID: 36165
		// (get) Token: 0x0601B7B8 RID: 112568 RVA: 0x00966CEE File Offset: 0x00964EEE
		public static ULSEvent_s eventSearchServiceStarted
		{
			get
			{
				if (ULSEvent._eventSearchServiceStarted == null)
				{
					ULSEvent._eventSearchServiceStarted = new ULSEvent_s(29626368U);
				}
				return ULSEvent._eventSearchServiceStarted;
			}
		}

		// Token: 0x17008D46 RID: 36166
		// (get) Token: 0x0601B7B9 RID: 112569 RVA: 0x00966D0B File Offset: 0x00964F0B
		public static ULSEvent_s eventSearchServiceStopped
		{
			get
			{
				if (ULSEvent._eventSearchServiceStopped == null)
				{
					ULSEvent._eventSearchServiceStopped = new ULSEvent_s(29626369U);
				}
				return ULSEvent._eventSearchServiceStopped;
			}
		}

		// Token: 0x17008D47 RID: 36167
		// (get) Token: 0x0601B7BA RID: 112570 RVA: 0x00966D28 File Offset: 0x00964F28
		public static ULSEvent_s eventSearchGathererOutOfMemory
		{
			get
			{
				if (ULSEvent._eventSearchGathererOutOfMemory == null)
				{
					ULSEvent._eventSearchGathererOutOfMemory = new ULSEvent_s(29626370U);
				}
				return ULSEvent._eventSearchGathererOutOfMemory;
			}
		}

		// Token: 0x17008D48 RID: 36168
		// (get) Token: 0x0601B7BB RID: 112571 RVA: 0x00966D45 File Offset: 0x00964F45
		public static ULSEvent_ss eventSearchSystemException
		{
			get
			{
				if (ULSEvent._eventSearchSystemException == null)
				{
					ULSEvent._eventSearchSystemException = new ULSEvent_ss(29626371U);
				}
				return ULSEvent._eventSearchSystemException;
			}
		}

		// Token: 0x17008D49 RID: 36169
		// (get) Token: 0x0601B7BC RID: 112572 RVA: 0x00966D62 File Offset: 0x00964F62
		public static ULSEvent_s eventSearchGathererConfigError
		{
			get
			{
				if (ULSEvent._eventSearchGathererConfigError == null)
				{
					ULSEvent._eventSearchGathererConfigError = new ULSEvent_s(29626372U);
				}
				return ULSEvent._eventSearchGathererConfigError;
			}
		}

		// Token: 0x17008D4A RID: 36170
		// (get) Token: 0x0601B7BD RID: 112573 RVA: 0x00966D7F File Offset: 0x00964F7F
		public static ULSEvent_s eventSearchGathererTransactionCreateError
		{
			get
			{
				if (ULSEvent._eventSearchGathererTransactionCreateError == null)
				{
					ULSEvent._eventSearchGathererTransactionCreateError = new ULSEvent_s(29626373U);
				}
				return ULSEvent._eventSearchGathererTransactionCreateError;
			}
		}

		// Token: 0x17008D4B RID: 36171
		// (get) Token: 0x0601B7BE RID: 112574 RVA: 0x00966D9C File Offset: 0x00964F9C
		public static ULSEvent_ss eventSearchGathererCrawlNotStarted
		{
			get
			{
				if (ULSEvent._eventSearchGathererCrawlNotStarted == null)
				{
					ULSEvent._eventSearchGathererCrawlNotStarted = new ULSEvent_ss(29626374U);
				}
				return ULSEvent._eventSearchGathererCrawlNotStarted;
			}
		}

		// Token: 0x17008D4C RID: 36172
		// (get) Token: 0x0601B7BF RID: 112575 RVA: 0x00966DB9 File Offset: 0x00964FB9
		public static ULSEvent_ss eventSearchGathererAdviseFailed
		{
			get
			{
				if (ULSEvent._eventSearchGathererAdviseFailed == null)
				{
					ULSEvent._eventSearchGathererAdviseFailed = new ULSEvent_ss(29626375U);
				}
				return ULSEvent._eventSearchGathererAdviseFailed;
			}
		}

		// Token: 0x17008D4D RID: 36173
		// (get) Token: 0x0601B7C0 RID: 112576 RVA: 0x00966DD6 File Offset: 0x00964FD6
		public static ULSEvent_ss eventSearchGathererTransactionFailed
		{
			get
			{
				if (ULSEvent._eventSearchGathererTransactionFailed == null)
				{
					ULSEvent._eventSearchGathererTransactionFailed = new ULSEvent_ss(29626376U);
				}
				return ULSEvent._eventSearchGathererTransactionFailed;
			}
		}

		// Token: 0x17008D4E RID: 36174
		// (get) Token: 0x0601B7C1 RID: 112577 RVA: 0x00966DF3 File Offset: 0x00964FF3
		public static ULSEvent_s eventSearchGathererObjectInitFailed
		{
			get
			{
				if (ULSEvent._eventSearchGathererObjectInitFailed == null)
				{
					ULSEvent._eventSearchGathererObjectInitFailed = new ULSEvent_s(29626377U);
				}
				return ULSEvent._eventSearchGathererObjectInitFailed;
			}
		}

		// Token: 0x17008D4F RID: 36175
		// (get) Token: 0x0601B7C2 RID: 112578 RVA: 0x00966E10 File Offset: 0x00965010
		public static ULSEvent_ss eventSearchGathererPluginInitFailed
		{
			get
			{
				if (ULSEvent._eventSearchGathererPluginInitFailed == null)
				{
					ULSEvent._eventSearchGathererPluginInitFailed = new ULSEvent_ss(29626378U);
				}
				return ULSEvent._eventSearchGathererPluginInitFailed;
			}
		}

		// Token: 0x17008D50 RID: 36176
		// (get) Token: 0x0601B7C3 RID: 112579 RVA: 0x00966E2D File Offset: 0x0096502D
		public static ULSEvent_s eventSearchGathererServiceInitFailed
		{
			get
			{
				if (ULSEvent._eventSearchGathererServiceInitFailed == null)
				{
					ULSEvent._eventSearchGathererServiceInitFailed = new ULSEvent_s(29626379U);
				}
				return ULSEvent._eventSearchGathererServiceInitFailed;
			}
		}

		// Token: 0x17008D51 RID: 36177
		// (get) Token: 0x0601B7C4 RID: 112580 RVA: 0x00966E4A File Offset: 0x0096504A
		public static ULSEvent_ss eventSearchGathererCrawlSeedFailed
		{
			get
			{
				if (ULSEvent._eventSearchGathererCrawlSeedFailed == null)
				{
					ULSEvent._eventSearchGathererCrawlSeedFailed = new ULSEvent_ss(29626380U);
				}
				return ULSEvent._eventSearchGathererCrawlSeedFailed;
			}
		}

		// Token: 0x17008D52 RID: 36178
		// (get) Token: 0x0601B7C5 RID: 112581 RVA: 0x00966E67 File Offset: 0x00965067
		public static ULSEvent_ss eventSearchGathererRegistryValueMissing
		{
			get
			{
				if (ULSEvent._eventSearchGathererRegistryValueMissing == null)
				{
					ULSEvent._eventSearchGathererRegistryValueMissing = new ULSEvent_ss(29626381U);
				}
				return ULSEvent._eventSearchGathererRegistryValueMissing;
			}
		}

		// Token: 0x17008D53 RID: 36179
		// (get) Token: 0x0601B7C6 RID: 112582 RVA: 0x00966E84 File Offset: 0x00965084
		public static ULSEvent_ss eventSearchGathererStatusChangeFailed
		{
			get
			{
				if (ULSEvent._eventSearchGathererStatusChangeFailed == null)
				{
					ULSEvent._eventSearchGathererStatusChangeFailed = new ULSEvent_ss(29626382U);
				}
				return ULSEvent._eventSearchGathererStatusChangeFailed;
			}
		}

		// Token: 0x17008D54 RID: 36180
		// (get) Token: 0x0601B7C7 RID: 112583 RVA: 0x00966EA1 File Offset: 0x009650A1
		public static ULSEvent_s eventSearchGathererResetStart
		{
			get
			{
				if (ULSEvent._eventSearchGathererResetStart == null)
				{
					ULSEvent._eventSearchGathererResetStart = new ULSEvent_s(29626383U);
				}
				return ULSEvent._eventSearchGathererResetStart;
			}
		}

		// Token: 0x17008D55 RID: 36181
		// (get) Token: 0x0601B7C8 RID: 112584 RVA: 0x00966EBE File Offset: 0x009650BE
		public static ULSEvent_s eventSearchGathererPauseStart
		{
			get
			{
				if (ULSEvent._eventSearchGathererPauseStart == null)
				{
					ULSEvent._eventSearchGathererPauseStart = new ULSEvent_s(29626384U);
				}
				return ULSEvent._eventSearchGathererPauseStart;
			}
		}

		// Token: 0x17008D56 RID: 36182
		// (get) Token: 0x0601B7C9 RID: 112585 RVA: 0x00966EDB File Offset: 0x009650DB
		public static ULSEvent_s eventSearchGathererResumed
		{
			get
			{
				if (ULSEvent._eventSearchGathererResumed == null)
				{
					ULSEvent._eventSearchGathererResumed = new ULSEvent_s(29626385U);
				}
				return ULSEvent._eventSearchGathererResumed;
			}
		}

		// Token: 0x17008D57 RID: 36183
		// (get) Token: 0x0601B7CA RID: 112586 RVA: 0x00966EF8 File Offset: 0x009650F8
		public static ULSEvent_ss eventSearchGathererNoCrawlSeeds
		{
			get
			{
				if (ULSEvent._eventSearchGathererNoCrawlSeeds == null)
				{
					ULSEvent._eventSearchGathererNoCrawlSeeds = new ULSEvent_ss(29626386U);
				}
				return ULSEvent._eventSearchGathererNoCrawlSeeds;
			}
		}

		// Token: 0x17008D58 RID: 36184
		// (get) Token: 0x0601B7CB RID: 112587 RVA: 0x00966F15 File Offset: 0x00965115
		public static ULSEvent_s eventSearchGathererFromNotSet
		{
			get
			{
				if (ULSEvent._eventSearchGathererFromNotSet == null)
				{
					ULSEvent._eventSearchGathererFromNotSet = new ULSEvent_s(29626387U);
				}
				return ULSEvent._eventSearchGathererFromNotSet;
			}
		}

		// Token: 0x17008D59 RID: 36185
		// (get) Token: 0x0601B7CC RID: 112588 RVA: 0x00966F32 File Offset: 0x00965132
		public static ULSEvent_s eventSearchGathererStopStart
		{
			get
			{
				if (ULSEvent._eventSearchGathererStopStart == null)
				{
					ULSEvent._eventSearchGathererStopStart = new ULSEvent_s(29626388U);
				}
				return ULSEvent._eventSearchGathererStopStart;
			}
		}

		// Token: 0x17008D5A RID: 36186
		// (get) Token: 0x0601B7CD RID: 112589 RVA: 0x00966F4F File Offset: 0x0096514F
		public static ULSEvent_s eventSearchGathererDiskFull
		{
			get
			{
				if (ULSEvent._eventSearchGathererDiskFull == null)
				{
					ULSEvent._eventSearchGathererDiskFull = new ULSEvent_s(29626389U);
				}
				return ULSEvent._eventSearchGathererDiskFull;
			}
		}

		// Token: 0x17008D5B RID: 36187
		// (get) Token: 0x0601B7CE RID: 112590 RVA: 0x00966F6C File Offset: 0x0096516C
		public static ULSEvent_ss eventSearchGathererPluginManagerInitFailed
		{
			get
			{
				if (ULSEvent._eventSearchGathererPluginManagerInitFailed == null)
				{
					ULSEvent._eventSearchGathererPluginManagerInitFailed = new ULSEvent_ss(29626390U);
				}
				return ULSEvent._eventSearchGathererPluginManagerInitFailed;
			}
		}

		// Token: 0x17008D5C RID: 36188
		// (get) Token: 0x0601B7CF RID: 112591 RVA: 0x00966F89 File Offset: 0x00965189
		public static ULSEvent_s eventSearchGathererAppInitFailed
		{
			get
			{
				if (ULSEvent._eventSearchGathererAppInitFailed == null)
				{
					ULSEvent._eventSearchGathererAppInitFailed = new ULSEvent_s(29626391U);
				}
				return ULSEvent._eventSearchGathererAppInitFailed;
			}
		}

		// Token: 0x17008D5D RID: 36189
		// (get) Token: 0x0601B7D0 RID: 112592 RVA: 0x00966FA6 File Offset: 0x009651A6
		public static ULSEvent_s eventSearchGathererDaemonTerminated
		{
			get
			{
				if (ULSEvent._eventSearchGathererDaemonTerminated == null)
				{
					ULSEvent._eventSearchGathererDaemonTerminated = new ULSEvent_s(29626392U);
				}
				return ULSEvent._eventSearchGathererDaemonTerminated;
			}
		}

		// Token: 0x17008D5E RID: 36190
		// (get) Token: 0x0601B7D1 RID: 112593 RVA: 0x00966FC3 File Offset: 0x009651C3
		public static ULSEvent_sss eventSearchGathererProtocolHandlerLoadFailed
		{
			get
			{
				if (ULSEvent._eventSearchGathererProtocolHandlerLoadFailed == null)
				{
					ULSEvent._eventSearchGathererProtocolHandlerLoadFailed = new ULSEvent_sss(29626393U);
				}
				return ULSEvent._eventSearchGathererProtocolHandlerLoadFailed;
			}
		}

		// Token: 0x17008D5F RID: 36191
		// (get) Token: 0x0601B7D2 RID: 112594 RVA: 0x00966FE0 File Offset: 0x009651E0
		public static ULSEvent_sss eventSearchGathererProtocolHandlerInitFailed
		{
			get
			{
				if (ULSEvent._eventSearchGathererProtocolHandlerInitFailed == null)
				{
					ULSEvent._eventSearchGathererProtocolHandlerInitFailed = new ULSEvent_sss(29626394U);
				}
				return ULSEvent._eventSearchGathererProtocolHandlerInitFailed;
			}
		}

		// Token: 0x17008D60 RID: 36192
		// (get) Token: 0x0601B7D3 RID: 112595 RVA: 0x00966FFD File Offset: 0x009651FD
		public static ULSEvent_s eventSearchGathererInvalidNetworkAccessAccount
		{
			get
			{
				if (ULSEvent._eventSearchGathererInvalidNetworkAccessAccount == null)
				{
					ULSEvent._eventSearchGathererInvalidNetworkAccessAccount = new ULSEvent_s(29626395U);
				}
				return ULSEvent._eventSearchGathererInvalidNetworkAccessAccount;
			}
		}

		// Token: 0x17008D61 RID: 36193
		// (get) Token: 0x0601B7D4 RID: 112596 RVA: 0x0096701A File Offset: 0x0096521A
		public static ULSEvent_sssss eventSearchGathererLocalGroupNotExpanded
		{
			get
			{
				if (ULSEvent._eventSearchGathererLocalGroupNotExpanded == null)
				{
					ULSEvent._eventSearchGathererLocalGroupNotExpanded = new ULSEvent_sssss(29626396U);
				}
				return ULSEvent._eventSearchGathererLocalGroupNotExpanded;
			}
		}

		// Token: 0x17008D62 RID: 36194
		// (get) Token: 0x0601B7D5 RID: 112597 RVA: 0x00967037 File Offset: 0x00965237
		public static ULSEvent_ss eventSearchGathererLocalGroupsCacheFlushed
		{
			get
			{
				if (ULSEvent._eventSearchGathererLocalGroupsCacheFlushed == null)
				{
					ULSEvent._eventSearchGathererLocalGroupsCacheFlushed = new ULSEvent_ss(29626397U);
				}
				return ULSEvent._eventSearchGathererLocalGroupsCacheFlushed;
			}
		}

		// Token: 0x17008D63 RID: 36195
		// (get) Token: 0x0601B7D6 RID: 112598 RVA: 0x00967054 File Offset: 0x00965254
		public static ULSEvent_ss eventSearchGathererPausedForDiskFull
		{
			get
			{
				if (ULSEvent._eventSearchGathererPausedForDiskFull == null)
				{
					ULSEvent._eventSearchGathererPausedForDiskFull = new ULSEvent_ss(29626398U);
				}
				return ULSEvent._eventSearchGathererPausedForDiskFull;
			}
		}

		// Token: 0x17008D64 RID: 36196
		// (get) Token: 0x0601B7D7 RID: 112599 RVA: 0x00967071 File Offset: 0x00965271
		public static ULSEvent_s eventSearchIndexerLoadFail
		{
			get
			{
				if (ULSEvent._eventSearchIndexerLoadFail == null)
				{
					ULSEvent._eventSearchIndexerLoadFail = new ULSEvent_s(29626399U);
				}
				return ULSEvent._eventSearchIndexerLoadFail;
			}
		}

		// Token: 0x17008D65 RID: 36197
		// (get) Token: 0x0601B7D8 RID: 112600 RVA: 0x0096708E File Offset: 0x0096528E
		public static ULSEvent_ss eventSearchPluginException
		{
			get
			{
				if (ULSEvent._eventSearchPluginException == null)
				{
					ULSEvent._eventSearchPluginException = new ULSEvent_ss(29626400U);
				}
				return ULSEvent._eventSearchPluginException;
			}
		}

		// Token: 0x17008D66 RID: 36198
		// (get) Token: 0x0601B7D9 RID: 112601 RVA: 0x009670AB File Offset: 0x009652AB
		public static ULSEvent_s eventSearchPluginDatasourceError
		{
			get
			{
				if (ULSEvent._eventSearchPluginDatasourceError == null)
				{
					ULSEvent._eventSearchPluginDatasourceError = new ULSEvent_s(29626401U);
				}
				return ULSEvent._eventSearchPluginDatasourceError;
			}
		}

		// Token: 0x17008D67 RID: 36199
		// (get) Token: 0x0601B7DA RID: 112602 RVA: 0x009670C8 File Offset: 0x009652C8
		public static ULSEvent_s eventSearchPluginDatabaseError
		{
			get
			{
				if (ULSEvent._eventSearchPluginDatabaseError == null)
				{
					ULSEvent._eventSearchPluginDatabaseError = new ULSEvent_s(29626402U);
				}
				return ULSEvent._eventSearchPluginDatabaseError;
			}
		}

		// Token: 0x17008D68 RID: 36200
		// (get) Token: 0x0601B7DB RID: 112603 RVA: 0x009670E5 File Offset: 0x009652E5
		public static ULSEvent_ssss eventSearchPerfCountersNotLoaded
		{
			get
			{
				if (ULSEvent._eventSearchPerfCountersNotLoaded == null)
				{
					ULSEvent._eventSearchPerfCountersNotLoaded = new ULSEvent_ssss(29626403U);
				}
				return ULSEvent._eventSearchPerfCountersNotLoaded;
			}
		}

		// Token: 0x17008D69 RID: 36201
		// (get) Token: 0x0601B7DC RID: 112604 RVA: 0x00967102 File Offset: 0x00965302
		public static ULSEvent_ssss eventSearchPerfCountersRegistryFailure
		{
			get
			{
				if (ULSEvent._eventSearchPerfCountersRegistryFailure == null)
				{
					ULSEvent._eventSearchPerfCountersRegistryFailure = new ULSEvent_ssss(29626404U);
				}
				return ULSEvent._eventSearchPerfCountersRegistryFailure;
			}
		}

		// Token: 0x17008D6A RID: 36202
		// (get) Token: 0x0601B7DD RID: 112605 RVA: 0x0096711F File Offset: 0x0096531F
		public static ULSEvent_sss eventSearchPerfCountersAlreadyExist
		{
			get
			{
				if (ULSEvent._eventSearchPerfCountersAlreadyExist == null)
				{
					ULSEvent._eventSearchPerfCountersAlreadyExist = new ULSEvent_sss(29626405U);
				}
				return ULSEvent._eventSearchPerfCountersAlreadyExist;
			}
		}

		// Token: 0x17008D6B RID: 36203
		// (get) Token: 0x0601B7DE RID: 112606 RVA: 0x0096713C File Offset: 0x0096533C
		public static ULSEvent_s eventSearchSqlDumperError
		{
			get
			{
				if (ULSEvent._eventSearchSqlDumperError == null)
				{
					ULSEvent._eventSearchSqlDumperError = new ULSEvent_s(29626406U);
				}
				return ULSEvent._eventSearchSqlDumperError;
			}
		}

		// Token: 0x17008D6C RID: 36204
		// (get) Token: 0x0601B7DF RID: 112607 RVA: 0x00967159 File Offset: 0x00965359
		public static ULSEvent_sssss eventSearchDatabaseOutOfSpace
		{
			get
			{
				if (ULSEvent._eventSearchDatabaseOutOfSpace == null)
				{
					ULSEvent._eventSearchDatabaseOutOfSpace = new ULSEvent_sssss(29626407U);
				}
				return ULSEvent._eventSearchDatabaseOutOfSpace;
			}
		}

		// Token: 0x17008D6D RID: 36205
		// (get) Token: 0x0601B7E0 RID: 112608 RVA: 0x00967176 File Offset: 0x00965376
		public static ULSEvent_s eventSearchDatabaseSessionError
		{
			get
			{
				if (ULSEvent._eventSearchDatabaseSessionError == null)
				{
					ULSEvent._eventSearchDatabaseSessionError = new ULSEvent_s(29626408U);
				}
				return ULSEvent._eventSearchDatabaseSessionError;
			}
		}

		// Token: 0x17008D6E RID: 36206
		// (get) Token: 0x0601B7E1 RID: 112609 RVA: 0x00967193 File Offset: 0x00965393
		public static ULSEvent_sssss eventSearchDatabaseError
		{
			get
			{
				if (ULSEvent._eventSearchDatabaseError == null)
				{
					ULSEvent._eventSearchDatabaseError = new ULSEvent_sssss(29626409U);
				}
				return ULSEvent._eventSearchDatabaseError;
			}
		}

		// Token: 0x17008D6F RID: 36207
		// (get) Token: 0x0601B7E2 RID: 112610 RVA: 0x009671B0 File Offset: 0x009653B0
		public static ULSEvent_sss eventRelegateQueryComponent
		{
			get
			{
				if (ULSEvent._eventRelegateQueryComponent == null)
				{
					ULSEvent._eventRelegateQueryComponent = new ULSEvent_sss(29626410U);
				}
				return ULSEvent._eventRelegateQueryComponent;
			}
		}

		// Token: 0x17008D70 RID: 36208
		// (get) Token: 0x0601B7E3 RID: 112611 RVA: 0x009671CD File Offset: 0x009653CD
		public static ULSEvent_sss eventQueryRetryFailed
		{
			get
			{
				if (ULSEvent._eventQueryRetryFailed == null)
				{
					ULSEvent._eventQueryRetryFailed = new ULSEvent_sss(29626411U);
				}
				return ULSEvent._eventQueryRetryFailed;
			}
		}

		// Token: 0x17008D71 RID: 36209
		// (get) Token: 0x0601B7E4 RID: 112612 RVA: 0x009671EA File Offset: 0x009653EA
		public static ULSEvent_s eventCannotRelegateLastQueryComponent
		{
			get
			{
				if (ULSEvent._eventCannotRelegateLastQueryComponent == null)
				{
					ULSEvent._eventCannotRelegateLastQueryComponent = new ULSEvent_s(29626412U);
				}
				return ULSEvent._eventCannotRelegateLastQueryComponent;
			}
		}

		// Token: 0x17008D72 RID: 36210
		// (get) Token: 0x0601B7E5 RID: 112613 RVA: 0x00967207 File Offset: 0x00965407
		public static ULSEvent_ss eventRestoreQueryComponent
		{
			get
			{
				if (ULSEvent._eventRestoreQueryComponent == null)
				{
					ULSEvent._eventRestoreQueryComponent = new ULSEvent_ss(29626413U);
				}
				return ULSEvent._eventRestoreQueryComponent;
			}
		}

		// Token: 0x17008D73 RID: 36211
		// (get) Token: 0x0601B7E6 RID: 112614 RVA: 0x00967224 File Offset: 0x00965424
		public static ULSEvent_s eventSearchGathererDatabaseConnectionStringNotAvailable
		{
			get
			{
				if (ULSEvent._eventSearchGathererDatabaseConnectionStringNotAvailable == null)
				{
					ULSEvent._eventSearchGathererDatabaseConnectionStringNotAvailable = new ULSEvent_s(29626414U);
				}
				return ULSEvent._eventSearchGathererDatabaseConnectionStringNotAvailable;
			}
		}

		// Token: 0x17008D74 RID: 36212
		// (get) Token: 0x0601B7E7 RID: 112615 RVA: 0x00967241 File Offset: 0x00965441
		public static ULSEvent_s eventSearchGathererMetadataDBSchemaVersionError
		{
			get
			{
				if (ULSEvent._eventSearchGathererMetadataDBSchemaVersionError == null)
				{
					ULSEvent._eventSearchGathererMetadataDBSchemaVersionError = new ULSEvent_s(29626415U);
				}
				return ULSEvent._eventSearchGathererMetadataDBSchemaVersionError;
			}
		}

		// Token: 0x17008D75 RID: 36213
		// (get) Token: 0x0601B7E8 RID: 112616 RVA: 0x0096725E File Offset: 0x0096545E
		public static ULSEvent_s eventSearchGathererMetadataDBAccessError
		{
			get
			{
				if (ULSEvent._eventSearchGathererMetadataDBAccessError == null)
				{
					ULSEvent._eventSearchGathererMetadataDBAccessError = new ULSEvent_s(29626416U);
				}
				return ULSEvent._eventSearchGathererMetadataDBAccessError;
			}
		}

		// Token: 0x17008D76 RID: 36214
		// (get) Token: 0x0601B7E9 RID: 112617 RVA: 0x0096727B File Offset: 0x0096547B
		public static ULSEvent_s eventSearchGathererDBSchemaVersionError
		{
			get
			{
				if (ULSEvent._eventSearchGathererDBSchemaVersionError == null)
				{
					ULSEvent._eventSearchGathererDBSchemaVersionError = new ULSEvent_s(29626417U);
				}
				return ULSEvent._eventSearchGathererDBSchemaVersionError;
			}
		}

		// Token: 0x17008D77 RID: 36215
		// (get) Token: 0x0601B7EA RID: 112618 RVA: 0x00967298 File Offset: 0x00965498
		public static ULSEvent_s eventSearchGathererAdminDBSchemaVersionError
		{
			get
			{
				if (ULSEvent._eventSearchGathererAdminDBSchemaVersionError == null)
				{
					ULSEvent._eventSearchGathererAdminDBSchemaVersionError = new ULSEvent_s(29626418U);
				}
				return ULSEvent._eventSearchGathererAdminDBSchemaVersionError;
			}
		}

		// Token: 0x17008D78 RID: 36216
		// (get) Token: 0x0601B7EB RID: 112619 RVA: 0x009672B5 File Offset: 0x009654B5
		public static ULSEvent_sss eventSearchIndexerInitIndexDownlevelFailed
		{
			get
			{
				if (ULSEvent._eventSearchIndexerInitIndexDownlevelFailed == null)
				{
					ULSEvent._eventSearchIndexerInitIndexDownlevelFailed = new ULSEvent_sss(29626419U);
				}
				return ULSEvent._eventSearchIndexerInitIndexDownlevelFailed;
			}
		}

		// Token: 0x17008D79 RID: 36217
		// (get) Token: 0x0601B7EC RID: 112620 RVA: 0x009672D2 File Offset: 0x009654D2
		public static ULSEvent_ss eventSearchIndexerForceMergeFailedForRankingInfo
		{
			get
			{
				if (ULSEvent._eventSearchIndexerForceMergeFailedForRankingInfo == null)
				{
					ULSEvent._eventSearchIndexerForceMergeFailedForRankingInfo = new ULSEvent_ss(29626420U);
				}
				return ULSEvent._eventSearchIndexerForceMergeFailedForRankingInfo;
			}
		}

		// Token: 0x17008D7A RID: 36218
		// (get) Token: 0x0601B7ED RID: 112621 RVA: 0x009672EF File Offset: 0x009654EF
		public static ULSEvent_ss eventSearchIndexerLocalPropagationFailedForRankingInfo
		{
			get
			{
				if (ULSEvent._eventSearchIndexerLocalPropagationFailedForRankingInfo == null)
				{
					ULSEvent._eventSearchIndexerLocalPropagationFailedForRankingInfo = new ULSEvent_ss(29626421U);
				}
				return ULSEvent._eventSearchIndexerLocalPropagationFailedForRankingInfo;
			}
		}

		// Token: 0x17008D7B RID: 36219
		// (get) Token: 0x0601B7EE RID: 112622 RVA: 0x0096730C File Offset: 0x0096550C
		public static ULSEvent_ssss eventSearchIndexerCorruptIndexComponent
		{
			get
			{
				if (ULSEvent._eventSearchIndexerCorruptIndexComponent == null)
				{
					ULSEvent._eventSearchIndexerCorruptIndexComponent = new ULSEvent_ssss(29626422U);
				}
				return ULSEvent._eventSearchIndexerCorruptIndexComponent;
			}
		}

		// Token: 0x17008D7C RID: 36220
		// (get) Token: 0x0601B7EF RID: 112623 RVA: 0x00967329 File Offset: 0x00965529
		public static ULSEvent_ss eventSearchIndexerMasterMergeReasonExternal
		{
			get
			{
				if (ULSEvent._eventSearchIndexerMasterMergeReasonExternal == null)
				{
					ULSEvent._eventSearchIndexerMasterMergeReasonExternal = new ULSEvent_ss(29626423U);
				}
				return ULSEvent._eventSearchIndexerMasterMergeReasonExternal;
			}
		}

		// Token: 0x17008D7D RID: 36221
		// (get) Token: 0x0601B7F0 RID: 112624 RVA: 0x00967346 File Offset: 0x00965546
		public static ULSEvent_sss eventSearchIndexerMasterMergeReasonIndexLimit
		{
			get
			{
				if (ULSEvent._eventSearchIndexerMasterMergeReasonIndexLimit == null)
				{
					ULSEvent._eventSearchIndexerMasterMergeReasonIndexLimit = new ULSEvent_sss(29626424U);
				}
				return ULSEvent._eventSearchIndexerMasterMergeReasonIndexLimit;
			}
		}

		// Token: 0x17008D7E RID: 36222
		// (get) Token: 0x0601B7F1 RID: 112625 RVA: 0x00967363 File Offset: 0x00965563
		public static ULSEvent_sss eventSearchIndexerMasterMergeReasonExpectedDocs
		{
			get
			{
				if (ULSEvent._eventSearchIndexerMasterMergeReasonExpectedDocs == null)
				{
					ULSEvent._eventSearchIndexerMasterMergeReasonExpectedDocs = new ULSEvent_sss(29626425U);
				}
				return ULSEvent._eventSearchIndexerMasterMergeReasonExpectedDocs;
			}
		}

		// Token: 0x17008D7F RID: 36223
		// (get) Token: 0x0601B7F2 RID: 112626 RVA: 0x00967380 File Offset: 0x00965580
		public static ULSEvent_sss eventSearchIndexerMasterMergeReasonNumber
		{
			get
			{
				if (ULSEvent._eventSearchIndexerMasterMergeReasonNumber == null)
				{
					ULSEvent._eventSearchIndexerMasterMergeReasonNumber = new ULSEvent_sss(29626426U);
				}
				return ULSEvent._eventSearchIndexerMasterMergeReasonNumber;
			}
		}

		// Token: 0x17008D80 RID: 36224
		// (get) Token: 0x0601B7F3 RID: 112627 RVA: 0x0096739D File Offset: 0x0096559D
		public static ULSEvent_ss eventSearchIndexerMasterMergeRestarted
		{
			get
			{
				if (ULSEvent._eventSearchIndexerMasterMergeRestarted == null)
				{
					ULSEvent._eventSearchIndexerMasterMergeRestarted = new ULSEvent_ss(29626427U);
				}
				return ULSEvent._eventSearchIndexerMasterMergeRestarted;
			}
		}

		// Token: 0x17008D81 RID: 36225
		// (get) Token: 0x0601B7F4 RID: 112628 RVA: 0x009673BA File Offset: 0x009655BA
		public static ULSEvent_ss eventSearchIndexerLowDiskSpace
		{
			get
			{
				if (ULSEvent._eventSearchIndexerLowDiskSpace == null)
				{
					ULSEvent._eventSearchIndexerLowDiskSpace = new ULSEvent_ss(29626428U);
				}
				return ULSEvent._eventSearchIndexerLowDiskSpace;
			}
		}

		// Token: 0x17008D82 RID: 36226
		// (get) Token: 0x0601B7F5 RID: 112629 RVA: 0x009673D7 File Offset: 0x009655D7
		public static ULSEvent_sss eventSearchIndexerMasterMergeCantRestart
		{
			get
			{
				if (ULSEvent._eventSearchIndexerMasterMergeCantRestart == null)
				{
					ULSEvent._eventSearchIndexerMasterMergeCantRestart = new ULSEvent_sss(29626429U);
				}
				return ULSEvent._eventSearchIndexerMasterMergeCantRestart;
			}
		}

		// Token: 0x17008D83 RID: 36227
		// (get) Token: 0x0601B7F6 RID: 112630 RVA: 0x009673F4 File Offset: 0x009655F4
		public static ULSEvent_sss eventSearchIndexerMasterMergeCantStart
		{
			get
			{
				if (ULSEvent._eventSearchIndexerMasterMergeCantStart == null)
				{
					ULSEvent._eventSearchIndexerMasterMergeCantStart = new ULSEvent_sss(29626430U);
				}
				return ULSEvent._eventSearchIndexerMasterMergeCantStart;
			}
		}

		// Token: 0x17008D84 RID: 36228
		// (get) Token: 0x0601B7F7 RID: 112631 RVA: 0x00967411 File Offset: 0x00965611
		public static ULSEvent_ss eventSearchIndexerMasterMergeAbortedLowDisk
		{
			get
			{
				if (ULSEvent._eventSearchIndexerMasterMergeAbortedLowDisk == null)
				{
					ULSEvent._eventSearchIndexerMasterMergeAbortedLowDisk = new ULSEvent_ss(29626431U);
				}
				return ULSEvent._eventSearchIndexerMasterMergeAbortedLowDisk;
			}
		}

		// Token: 0x17008D85 RID: 36229
		// (get) Token: 0x0601B7F8 RID: 112632 RVA: 0x0096742E File Offset: 0x0096562E
		public static ULSEvent_sss eventSearchIndexerMasterMergeAborted
		{
			get
			{
				if (ULSEvent._eventSearchIndexerMasterMergeAborted == null)
				{
					ULSEvent._eventSearchIndexerMasterMergeAborted = new ULSEvent_sss(29626432U);
				}
				return ULSEvent._eventSearchIndexerMasterMergeAborted;
			}
		}

		// Token: 0x17008D86 RID: 36230
		// (get) Token: 0x0601B7F9 RID: 112633 RVA: 0x0096744B File Offset: 0x0096564B
		public static ULSEvent_ss eventSearchIndexerMasterMergeCompleted
		{
			get
			{
				if (ULSEvent._eventSearchIndexerMasterMergeCompleted == null)
				{
					ULSEvent._eventSearchIndexerMasterMergeCompleted = new ULSEvent_ss(29626433U);
				}
				return ULSEvent._eventSearchIndexerMasterMergeCompleted;
			}
		}

		// Token: 0x17008D87 RID: 36231
		// (get) Token: 0x0601B7FA RID: 112634 RVA: 0x00967468 File Offset: 0x00965668
		public static ULSEvent_sss eventSearchIndexerUnableToLoadThesaurus
		{
			get
			{
				if (ULSEvent._eventSearchIndexerUnableToLoadThesaurus == null)
				{
					ULSEvent._eventSearchIndexerUnableToLoadThesaurus = new ULSEvent_sss(29626434U);
				}
				return ULSEvent._eventSearchIndexerUnableToLoadThesaurus;
			}
		}

		// Token: 0x17008D88 RID: 36232
		// (get) Token: 0x0601B7FB RID: 112635 RVA: 0x00967485 File Offset: 0x00965685
		public static ULSEvent_ss eventSearchIndexerThesaurusBOMMissing
		{
			get
			{
				if (ULSEvent._eventSearchIndexerThesaurusBOMMissing == null)
				{
					ULSEvent._eventSearchIndexerThesaurusBOMMissing = new ULSEvent_ss(29626435U);
				}
				return ULSEvent._eventSearchIndexerThesaurusBOMMissing;
			}
		}

		// Token: 0x17008D89 RID: 36233
		// (get) Token: 0x0601B7FC RID: 112636 RVA: 0x009674A2 File Offset: 0x009656A2
		public static ULSEvent_sss eventSearchIndexerThesaurusBadFileFormat
		{
			get
			{
				if (ULSEvent._eventSearchIndexerThesaurusBadFileFormat == null)
				{
					ULSEvent._eventSearchIndexerThesaurusBadFileFormat = new ULSEvent_sss(29626436U);
				}
				return ULSEvent._eventSearchIndexerThesaurusBadFileFormat;
			}
		}

		// Token: 0x17008D8A RID: 36234
		// (get) Token: 0x0601B7FD RID: 112637 RVA: 0x009674BF File Offset: 0x009656BF
		public static ULSEvent_ss eventSearchIndexerThesaurusBadFileFormatGlobal
		{
			get
			{
				if (ULSEvent._eventSearchIndexerThesaurusBadFileFormatGlobal == null)
				{
					ULSEvent._eventSearchIndexerThesaurusBadFileFormatGlobal = new ULSEvent_ss(29626437U);
				}
				return ULSEvent._eventSearchIndexerThesaurusBadFileFormatGlobal;
			}
		}

		// Token: 0x17008D8B RID: 36235
		// (get) Token: 0x0601B7FE RID: 112638 RVA: 0x009674DC File Offset: 0x009656DC
		public static ULSEvent_ss eventSearchIndexerThesaurusUnableToLoadGlobal
		{
			get
			{
				if (ULSEvent._eventSearchIndexerThesaurusUnableToLoadGlobal == null)
				{
					ULSEvent._eventSearchIndexerThesaurusUnableToLoadGlobal = new ULSEvent_ss(29626438U);
				}
				return ULSEvent._eventSearchIndexerThesaurusUnableToLoadGlobal;
			}
		}

		// Token: 0x17008D8C RID: 36236
		// (get) Token: 0x0601B7FF RID: 112639 RVA: 0x009674F9 File Offset: 0x009656F9
		public static ULSEvent_ss eventSearchQueryUnableToCreateItem
		{
			get
			{
				if (ULSEvent._eventSearchQueryUnableToCreateItem == null)
				{
					ULSEvent._eventSearchQueryUnableToCreateItem = new ULSEvent_ss(29626439U);
				}
				return ULSEvent._eventSearchQueryUnableToCreateItem;
			}
		}

		// Token: 0x17008D8D RID: 36237
		// (get) Token: 0x0601B800 RID: 112640 RVA: 0x00967516 File Offset: 0x00965716
		public static ULSEvent_sss eventSearchPropagationCommunicatonError
		{
			get
			{
				if (ULSEvent._eventSearchPropagationCommunicatonError == null)
				{
					ULSEvent._eventSearchPropagationCommunicatonError = new ULSEvent_sss(29626440U);
				}
				return ULSEvent._eventSearchPropagationCommunicatonError;
			}
		}

		// Token: 0x17008D8E RID: 36238
		// (get) Token: 0x0601B801 RID: 112641 RVA: 0x00967533 File Offset: 0x00965733
		public static ULSEvent_s eventSearchIndexerIndexCorruptionAfterRestart
		{
			get
			{
				if (ULSEvent._eventSearchIndexerIndexCorruptionAfterRestart == null)
				{
					ULSEvent._eventSearchIndexerIndexCorruptionAfterRestart = new ULSEvent_s(29626441U);
				}
				return ULSEvent._eventSearchIndexerIndexCorruptionAfterRestart;
			}
		}

		// Token: 0x17008D8F RID: 36239
		// (get) Token: 0x0601B802 RID: 112642 RVA: 0x00967550 File Offset: 0x00965750
		public static ULSEvent_ss eventAdminAudit_FullCrawlStarted
		{
			get
			{
				if (ULSEvent._eventAdminAudit_FullCrawlStarted == null)
				{
					ULSEvent._eventAdminAudit_FullCrawlStarted = new ULSEvent_ss(29626442U);
				}
				return ULSEvent._eventAdminAudit_FullCrawlStarted;
			}
		}

		// Token: 0x17008D90 RID: 36240
		// (get) Token: 0x0601B803 RID: 112643 RVA: 0x0096756D File Offset: 0x0096576D
		public static ULSEvent_ss eventAdminAudit_IncCrawlStarted
		{
			get
			{
				if (ULSEvent._eventAdminAudit_IncCrawlStarted == null)
				{
					ULSEvent._eventAdminAudit_IncCrawlStarted = new ULSEvent_ss(29626443U);
				}
				return ULSEvent._eventAdminAudit_IncCrawlStarted;
			}
		}

		// Token: 0x17008D91 RID: 36241
		// (get) Token: 0x0601B804 RID: 112644 RVA: 0x0096758A File Offset: 0x0096578A
		public static ULSEvent_ss eventAdminAudit_CrawlPaused
		{
			get
			{
				if (ULSEvent._eventAdminAudit_CrawlPaused == null)
				{
					ULSEvent._eventAdminAudit_CrawlPaused = new ULSEvent_ss(29626444U);
				}
				return ULSEvent._eventAdminAudit_CrawlPaused;
			}
		}

		// Token: 0x17008D92 RID: 36242
		// (get) Token: 0x0601B805 RID: 112645 RVA: 0x009675A7 File Offset: 0x009657A7
		public static ULSEvent_ss eventAdminAudit_CrawlStopped
		{
			get
			{
				if (ULSEvent._eventAdminAudit_CrawlStopped == null)
				{
					ULSEvent._eventAdminAudit_CrawlStopped = new ULSEvent_ss(29626445U);
				}
				return ULSEvent._eventAdminAudit_CrawlStopped;
			}
		}

		// Token: 0x17008D93 RID: 36243
		// (get) Token: 0x0601B806 RID: 112646 RVA: 0x009675C4 File Offset: 0x009657C4
		public static ULSEvent_ss eventAdminAudit_CrawlResumed
		{
			get
			{
				if (ULSEvent._eventAdminAudit_CrawlResumed == null)
				{
					ULSEvent._eventAdminAudit_CrawlResumed = new ULSEvent_ss(29626446U);
				}
				return ULSEvent._eventAdminAudit_CrawlResumed;
			}
		}

		// Token: 0x17008D94 RID: 36244
		// (get) Token: 0x0601B807 RID: 112647 RVA: 0x009675E1 File Offset: 0x009657E1
		public static ULSEvent_ss eventAdminAudit_StartAddressAdded
		{
			get
			{
				if (ULSEvent._eventAdminAudit_StartAddressAdded == null)
				{
					ULSEvent._eventAdminAudit_StartAddressAdded = new ULSEvent_ss(29626447U);
				}
				return ULSEvent._eventAdminAudit_StartAddressAdded;
			}
		}

		// Token: 0x17008D95 RID: 36245
		// (get) Token: 0x0601B808 RID: 112648 RVA: 0x009675FE File Offset: 0x009657FE
		public static ULSEvent_ss eventAdminAudit_StartAddressRemoved
		{
			get
			{
				if (ULSEvent._eventAdminAudit_StartAddressRemoved == null)
				{
					ULSEvent._eventAdminAudit_StartAddressRemoved = new ULSEvent_ss(29626448U);
				}
				return ULSEvent._eventAdminAudit_StartAddressRemoved;
			}
		}

		// Token: 0x17008D96 RID: 36246
		// (get) Token: 0x0601B809 RID: 112649 RVA: 0x0096761B File Offset: 0x0096581B
		public static ULSEvent_ss eventAdminAudit_ScheduleModified
		{
			get
			{
				if (ULSEvent._eventAdminAudit_ScheduleModified == null)
				{
					ULSEvent._eventAdminAudit_ScheduleModified = new ULSEvent_ss(29626449U);
				}
				return ULSEvent._eventAdminAudit_ScheduleModified;
			}
		}

		// Token: 0x17008D97 RID: 36247
		// (get) Token: 0x0601B80A RID: 112650 RVA: 0x00967638 File Offset: 0x00965838
		public static ULSEvent_ss eventAdminAudit_ContentSourceSettingsModified
		{
			get
			{
				if (ULSEvent._eventAdminAudit_ContentSourceSettingsModified == null)
				{
					ULSEvent._eventAdminAudit_ContentSourceSettingsModified = new ULSEvent_ss(29626450U);
				}
				return ULSEvent._eventAdminAudit_ContentSourceSettingsModified;
			}
		}

		// Token: 0x17008D98 RID: 36248
		// (get) Token: 0x0601B80B RID: 112651 RVA: 0x00967655 File Offset: 0x00965855
		public static ULSEvent_ss eventAdminAudit_ContentSourceAdded
		{
			get
			{
				if (ULSEvent._eventAdminAudit_ContentSourceAdded == null)
				{
					ULSEvent._eventAdminAudit_ContentSourceAdded = new ULSEvent_ss(29626451U);
				}
				return ULSEvent._eventAdminAudit_ContentSourceAdded;
			}
		}

		// Token: 0x17008D99 RID: 36249
		// (get) Token: 0x0601B80C RID: 112652 RVA: 0x00967672 File Offset: 0x00965872
		public static ULSEvent_ss eventAdminAudit_ContentSourceRemoved
		{
			get
			{
				if (ULSEvent._eventAdminAudit_ContentSourceRemoved == null)
				{
					ULSEvent._eventAdminAudit_ContentSourceRemoved = new ULSEvent_ss(29626452U);
				}
				return ULSEvent._eventAdminAudit_ContentSourceRemoved;
			}
		}

		// Token: 0x17008D9A RID: 36250
		// (get) Token: 0x0601B80D RID: 112653 RVA: 0x0096768F File Offset: 0x0096588F
		public static ULSEvent_ss eventAdminAudit_RuleAdded
		{
			get
			{
				if (ULSEvent._eventAdminAudit_RuleAdded == null)
				{
					ULSEvent._eventAdminAudit_RuleAdded = new ULSEvent_ss(29626453U);
				}
				return ULSEvent._eventAdminAudit_RuleAdded;
			}
		}

		// Token: 0x17008D9B RID: 36251
		// (get) Token: 0x0601B80E RID: 112654 RVA: 0x009676AC File Offset: 0x009658AC
		public static ULSEvent_ss eventAdminAudit_RuleRemoved
		{
			get
			{
				if (ULSEvent._eventAdminAudit_RuleRemoved == null)
				{
					ULSEvent._eventAdminAudit_RuleRemoved = new ULSEvent_ss(29626454U);
				}
				return ULSEvent._eventAdminAudit_RuleRemoved;
			}
		}

		// Token: 0x17008D9C RID: 36252
		// (get) Token: 0x0601B80F RID: 112655 RVA: 0x009676C9 File Offset: 0x009658C9
		public static ULSEvent_ss eventAdminAudit_RuleModified
		{
			get
			{
				if (ULSEvent._eventAdminAudit_RuleModified == null)
				{
					ULSEvent._eventAdminAudit_RuleModified = new ULSEvent_ss(29626455U);
				}
				return ULSEvent._eventAdminAudit_RuleModified;
			}
		}

		// Token: 0x17008D9D RID: 36253
		// (get) Token: 0x0601B810 RID: 112656 RVA: 0x009676E6 File Offset: 0x009658E6
		public static ULSEvent_siis eventAdminAudit_RuleOrderChanged
		{
			get
			{
				if (ULSEvent._eventAdminAudit_RuleOrderChanged == null)
				{
					ULSEvent._eventAdminAudit_RuleOrderChanged = new ULSEvent_siis(29626456U);
				}
				return ULSEvent._eventAdminAudit_RuleOrderChanged;
			}
		}

		// Token: 0x17008D9E RID: 36254
		// (get) Token: 0x0601B811 RID: 112657 RVA: 0x00967703 File Offset: 0x00965903
		public static ULSEvent_ssss eventSearchGathererHostUnavailable
		{
			get
			{
				if (ULSEvent._eventSearchGathererHostUnavailable == null)
				{
					ULSEvent._eventSearchGathererHostUnavailable = new ULSEvent_ssss(29626457U);
				}
				return ULSEvent._eventSearchGathererHostUnavailable;
			}
		}

		// Token: 0x17008D9F RID: 36255
		// (get) Token: 0x0601B812 RID: 112658 RVA: 0x00967720 File Offset: 0x00965920
		public static ULSEvent_ss eventQueryComponentAbandoned
		{
			get
			{
				if (ULSEvent._eventQueryComponentAbandoned == null)
				{
					ULSEvent._eventQueryComponentAbandoned = new ULSEvent_ss(29626458U);
				}
				return ULSEvent._eventQueryComponentAbandoned;
			}
		}

		// Token: 0x17008DA0 RID: 36256
		// (get) Token: 0x0601B813 RID: 112659 RVA: 0x0096773D File Offset: 0x0096593D
		public static ULSEvent_s eventSearchDefaultIndexLocationNotFound
		{
			get
			{
				if (ULSEvent._eventSearchDefaultIndexLocationNotFound == null)
				{
					ULSEvent._eventSearchDefaultIndexLocationNotFound = new ULSEvent_s(29626459U);
				}
				return ULSEvent._eventSearchDefaultIndexLocationNotFound;
			}
		}

		// Token: 0x17008DA1 RID: 36257
		// (get) Token: 0x0601B814 RID: 112660 RVA: 0x0096775A File Offset: 0x0096595A
		public static ULSEvent_ssss eventSearchGathererDeletesPending
		{
			get
			{
				if (ULSEvent._eventSearchGathererDeletesPending == null)
				{
					ULSEvent._eventSearchGathererDeletesPending = new ULSEvent_ssss(29626460U);
				}
				return ULSEvent._eventSearchGathererDeletesPending;
			}
		}

		// Token: 0x17008DA2 RID: 36258
		// (get) Token: 0x0601B815 RID: 112661 RVA: 0x00967777 File Offset: 0x00965977
		public static ULSEvent_sss eventSearchIndexerMasterMergeTooManyRetries
		{
			get
			{
				if (ULSEvent._eventSearchIndexerMasterMergeTooManyRetries == null)
				{
					ULSEvent._eventSearchIndexerMasterMergeTooManyRetries = new ULSEvent_sss(29626461U);
				}
				return ULSEvent._eventSearchIndexerMasterMergeTooManyRetries;
			}
		}

		// Token: 0x17008DA3 RID: 36259
		// (get) Token: 0x0601B816 RID: 112662 RVA: 0x00967794 File Offset: 0x00965994
		public static ULSEvent_ssss eventSearchGathererRecrawlsPending
		{
			get
			{
				if (ULSEvent._eventSearchGathererRecrawlsPending == null)
				{
					ULSEvent._eventSearchGathererRecrawlsPending = new ULSEvent_ssss(29626462U);
				}
				return ULSEvent._eventSearchGathererRecrawlsPending;
			}
		}

		// Token: 0x17008DA4 RID: 36260
		// (get) Token: 0x0601B817 RID: 112663 RVA: 0x009677B1 File Offset: 0x009659B1
		public static ULSEvent_ss eventSearchAdminComponentFailed
		{
			get
			{
				if (ULSEvent._eventSearchAdminComponentFailed == null)
				{
					ULSEvent._eventSearchAdminComponentFailed = new ULSEvent_ss(29626463U);
				}
				return ULSEvent._eventSearchAdminComponentFailed;
			}
		}

		// Token: 0x17008DA5 RID: 36261
		// (get) Token: 0x0601B818 RID: 112664 RVA: 0x009677CE File Offset: 0x009659CE
		public static ULSEvent_s eventGathererCSSConnector_FailedToConnectToCSS
		{
			get
			{
				if (ULSEvent._eventGathererCSSConnector_FailedToConnectToCSS == null)
				{
					ULSEvent._eventGathererCSSConnector_FailedToConnectToCSS = new ULSEvent_s(29626464U);
				}
				return ULSEvent._eventGathererCSSConnector_FailedToConnectToCSS;
			}
		}

		// Token: 0x17008DA6 RID: 36262
		// (get) Token: 0x0601B819 RID: 112665 RVA: 0x009677EB File Offset: 0x009659EB
		public static ULSEvent_s eventGathererCSSConnector_ConnectedToCSS
		{
			get
			{
				if (ULSEvent._eventGathererCSSConnector_ConnectedToCSS == null)
				{
					ULSEvent._eventGathererCSSConnector_ConnectedToCSS = new ULSEvent_s(29626465U);
				}
				return ULSEvent._eventGathererCSSConnector_ConnectedToCSS;
			}
		}

		// Token: 0x17008DA7 RID: 36263
		// (get) Token: 0x0601B81A RID: 112666 RVA: 0x00967808 File Offset: 0x00965A08
		public static ULSEvent_s eventQueryStart
		{
			get
			{
				if (ULSEvent._eventQueryStart == null)
				{
					ULSEvent._eventQueryStart = new ULSEvent_s(29626466U);
				}
				return ULSEvent._eventQueryStart;
			}
		}

		// Token: 0x17008DA8 RID: 36264
		// (get) Token: 0x0601B81B RID: 112667 RVA: 0x00967825 File Offset: 0x00965A25
		public static ULSEvent_ssiiiiiiiiiiiiiis eventQueryStop
		{
			get
			{
				if (ULSEvent._eventQueryStop == null)
				{
					ULSEvent._eventQueryStop = new ULSEvent_ssiiiiiiiiiiiiiis(29626467U);
				}
				return ULSEvent._eventQueryStop;
			}
		}

		// Token: 0x17008DA9 RID: 36265
		// (get) Token: 0x0601B81C RID: 112668 RVA: 0x00967842 File Offset: 0x00965A42
		public static ULSEvent_ eventTripoliQueryStart
		{
			get
			{
				if (ULSEvent._eventTripoliQueryStart == null)
				{
					ULSEvent._eventTripoliQueryStart = new ULSEvent_(29626468U);
				}
				return ULSEvent._eventTripoliQueryStart;
			}
		}

		// Token: 0x17008DAA RID: 36266
		// (get) Token: 0x0601B81D RID: 112669 RVA: 0x0096785F File Offset: 0x00965A5F
		public static ULSEvent_ eventTripoliQueryStop
		{
			get
			{
				if (ULSEvent._eventTripoliQueryStop == null)
				{
					ULSEvent._eventTripoliQueryStop = new ULSEvent_(29626469U);
				}
				return ULSEvent._eventTripoliQueryStop;
			}
		}

		// Token: 0x17008DAB RID: 36267
		// (get) Token: 0x0601B81E RID: 112670 RVA: 0x0096787C File Offset: 0x00965A7C
		public static ULSEvent_ eventPropertyStoreQueryStart
		{
			get
			{
				if (ULSEvent._eventPropertyStoreQueryStart == null)
				{
					ULSEvent._eventPropertyStoreQueryStart = new ULSEvent_(29626470U);
				}
				return ULSEvent._eventPropertyStoreQueryStart;
			}
		}

		// Token: 0x17008DAC RID: 36268
		// (get) Token: 0x0601B81F RID: 112671 RVA: 0x00967899 File Offset: 0x00965A99
		public static ULSEvent_ eventPropertyStoreQueryStop
		{
			get
			{
				if (ULSEvent._eventPropertyStoreQueryStop == null)
				{
					ULSEvent._eventPropertyStoreQueryStop = new ULSEvent_(29626471U);
				}
				return ULSEvent._eventPropertyStoreQueryStop;
			}
		}

		// Token: 0x17008DAD RID: 36269
		// (get) Token: 0x0601B820 RID: 112672 RVA: 0x009678B6 File Offset: 0x00965AB6
		public static ULSEvent_ eventDuplicatesRemovalStart
		{
			get
			{
				if (ULSEvent._eventDuplicatesRemovalStart == null)
				{
					ULSEvent._eventDuplicatesRemovalStart = new ULSEvent_(29626472U);
				}
				return ULSEvent._eventDuplicatesRemovalStart;
			}
		}

		// Token: 0x17008DAE RID: 36270
		// (get) Token: 0x0601B821 RID: 112673 RVA: 0x009678D3 File Offset: 0x00965AD3
		public static ULSEvent_ eventDuplicatesRemovalStop
		{
			get
			{
				if (ULSEvent._eventDuplicatesRemovalStop == null)
				{
					ULSEvent._eventDuplicatesRemovalStop = new ULSEvent_(29626473U);
				}
				return ULSEvent._eventDuplicatesRemovalStop;
			}
		}

		// Token: 0x17008DAF RID: 36271
		// (get) Token: 0x0601B822 RID: 112674 RVA: 0x009678F0 File Offset: 0x00965AF0
		public static ULSEvent_ eventSecurityTrimmingStart
		{
			get
			{
				if (ULSEvent._eventSecurityTrimmingStart == null)
				{
					ULSEvent._eventSecurityTrimmingStart = new ULSEvent_(29626474U);
				}
				return ULSEvent._eventSecurityTrimmingStart;
			}
		}

		// Token: 0x17008DB0 RID: 36272
		// (get) Token: 0x0601B823 RID: 112675 RVA: 0x0096790D File Offset: 0x00965B0D
		public static ULSEvent_ eventSecurityTrimmingStop
		{
			get
			{
				if (ULSEvent._eventSecurityTrimmingStop == null)
				{
					ULSEvent._eventSecurityTrimmingStop = new ULSEvent_(29626475U);
				}
				return ULSEvent._eventSecurityTrimmingStop;
			}
		}

		// Token: 0x17008DB1 RID: 36273
		// (get) Token: 0x0601B824 RID: 112676 RVA: 0x0096792A File Offset: 0x00965B2A
		public static ULSEvent_ssiiiiii eventCrawlProgress
		{
			get
			{
				if (ULSEvent._eventCrawlProgress == null)
				{
					ULSEvent._eventCrawlProgress = new ULSEvent_ssiiiiii(29626476U);
				}
				return ULSEvent._eventCrawlProgress;
			}
		}

		// Token: 0x17008DB2 RID: 36274
		// (get) Token: 0x0601B825 RID: 112677 RVA: 0x00967947 File Offset: 0x00965B47
		public static ULSEvent_siiiiiiiiiiiiiiisiiii eventCrawledDocumentStats
		{
			get
			{
				if (ULSEvent._eventCrawledDocumentStats == null)
				{
					ULSEvent._eventCrawledDocumentStats = new ULSEvent_siiiiiiiiiiiiiiisiiii(29626477U);
				}
				return ULSEvent._eventCrawledDocumentStats;
			}
		}

		// Token: 0x17008DB3 RID: 36275
		// (get) Token: 0x0601B826 RID: 112678 RVA: 0x00967964 File Offset: 0x00965B64
		public static ULSEvent_siiiii eventCrawlerPing
		{
			get
			{
				if (ULSEvent._eventCrawlerPing == null)
				{
					ULSEvent._eventCrawlerPing = new ULSEvent_siiiii(29626478U);
				}
				return ULSEvent._eventCrawlerPing;
			}
		}

		// Token: 0x17008DB4 RID: 36276
		// (get) Token: 0x0601B827 RID: 112679 RVA: 0x00967981 File Offset: 0x00965B81
		public static ULSEvent_s eventQueryComponentRelegated
		{
			get
			{
				if (ULSEvent._eventQueryComponentRelegated == null)
				{
					ULSEvent._eventQueryComponentRelegated = new ULSEvent_s(29626479U);
				}
				return ULSEvent._eventQueryComponentRelegated;
			}
		}

		// Token: 0x17008DB5 RID: 36277
		// (get) Token: 0x0601B828 RID: 112680 RVA: 0x0096799E File Offset: 0x00965B9E
		public static ULSEvent_s eventQueryComponentUnrelegated
		{
			get
			{
				if (ULSEvent._eventQueryComponentUnrelegated == null)
				{
					ULSEvent._eventQueryComponentUnrelegated = new ULSEvent_s(29626480U);
				}
				return ULSEvent._eventQueryComponentUnrelegated;
			}
		}

		// Token: 0x17008DB6 RID: 36278
		// (get) Token: 0x0601B829 RID: 112681 RVA: 0x009679BB File Offset: 0x00965BBB
		public static ULSEvent_si eventQueryComponentError
		{
			get
			{
				if (ULSEvent._eventQueryComponentError == null)
				{
					ULSEvent._eventQueryComponentError = new ULSEvent_si(29626481U);
				}
				return ULSEvent._eventQueryComponentError;
			}
		}

		// Token: 0x17008DB7 RID: 36279
		// (get) Token: 0x0601B82A RID: 112682 RVA: 0x009679D8 File Offset: 0x00965BD8
		public static ULSEvent_s eventQueryComponentSuccess
		{
			get
			{
				if (ULSEvent._eventQueryComponentSuccess == null)
				{
					ULSEvent._eventQueryComponentSuccess = new ULSEvent_s(29626482U);
				}
				return ULSEvent._eventQueryComponentSuccess;
			}
		}

		// Token: 0x17008DB8 RID: 36280
		// (get) Token: 0x0601B82B RID: 112683 RVA: 0x009679F5 File Offset: 0x00965BF5
		public static ULSEvent_s eventQueryComponentUnrelegationRetry
		{
			get
			{
				if (ULSEvent._eventQueryComponentUnrelegationRetry == null)
				{
					ULSEvent._eventQueryComponentUnrelegationRetry = new ULSEvent_s(29626483U);
				}
				return ULSEvent._eventQueryComponentUnrelegationRetry;
			}
		}

		// Token: 0x17008DB9 RID: 36281
		// (get) Token: 0x0601B82C RID: 112684 RVA: 0x00967A12 File Offset: 0x00965C12
		public static ULSEvent_s eventQueryProcessorTopologyViewTrace
		{
			get
			{
				if (ULSEvent._eventQueryProcessorTopologyViewTrace == null)
				{
					ULSEvent._eventQueryProcessorTopologyViewTrace = new ULSEvent_s(29626484U);
				}
				return ULSEvent._eventQueryProcessorTopologyViewTrace;
			}
		}

		// Token: 0x17008DBA RID: 36282
		// (get) Token: 0x0601B82D RID: 112685 RVA: 0x00967A2F File Offset: 0x00965C2F
		public static ULSEvent_sssiiiiiiiiiiiiiiiiiiiiiiiiiii eventFTQueryDone
		{
			get
			{
				if (ULSEvent._eventFTQueryDone == null)
				{
					ULSEvent._eventFTQueryDone = new ULSEvent_sssiiiiiiiiiiiiiiiiiiiiiiiiiii(29626485U);
				}
				return ULSEvent._eventFTQueryDone;
			}
		}

		// Token: 0x17008DBB RID: 36283
		// (get) Token: 0x0601B82E RID: 112686 RVA: 0x00967A4C File Offset: 0x00965C4C
		public static ULSEvent_s eventSearchContentPluginInit_CSSAddressesNotSet
		{
			get
			{
				if (ULSEvent._eventSearchContentPluginInit_CSSAddressesNotSet == null)
				{
					ULSEvent._eventSearchContentPluginInit_CSSAddressesNotSet = new ULSEvent_s(29626486U);
				}
				return ULSEvent._eventSearchContentPluginInit_CSSAddressesNotSet;
			}
		}

		// Token: 0x17008DBC RID: 36284
		// (get) Token: 0x0601B82F RID: 112687 RVA: 0x00967A69 File Offset: 0x00965C69
		public static ULSEvent_s eventSearchContentPluginInit_DefaultFlowNotSet
		{
			get
			{
				if (ULSEvent._eventSearchContentPluginInit_DefaultFlowNotSet == null)
				{
					ULSEvent._eventSearchContentPluginInit_DefaultFlowNotSet = new ULSEvent_s(29626487U);
				}
				return ULSEvent._eventSearchContentPluginInit_DefaultFlowNotSet;
			}
		}

		// Token: 0x17008DBD RID: 36285
		// (get) Token: 0x0601B830 RID: 112688 RVA: 0x00967A86 File Offset: 0x00965C86
		public static ULSEvent_s eventSearchContentPluginInit_TempDataLocationNotSet
		{
			get
			{
				if (ULSEvent._eventSearchContentPluginInit_TempDataLocationNotSet == null)
				{
					ULSEvent._eventSearchContentPluginInit_TempDataLocationNotSet = new ULSEvent_s(29626488U);
				}
				return ULSEvent._eventSearchContentPluginInit_TempDataLocationNotSet;
			}
		}

		// Token: 0x17008DBE RID: 36286
		// (get) Token: 0x0601B831 RID: 112689 RVA: 0x00967AA3 File Offset: 0x00965CA3
		public static ULSEvent_ssssiii eventUIQueryDone
		{
			get
			{
				if (ULSEvent._eventUIQueryDone == null)
				{
					ULSEvent._eventUIQueryDone = new ULSEvent_ssssiii(29626489U);
				}
				return ULSEvent._eventUIQueryDone;
			}
		}

		// Token: 0x17008DBF RID: 36287
		// (get) Token: 0x0601B832 RID: 112690 RVA: 0x00967AC0 File Offset: 0x00965CC0
		public static ULSEvent_Dssiiiisssss eventUIQueryTimingsReceived
		{
			get
			{
				if (ULSEvent._eventUIQueryTimingsReceived == null)
				{
					ULSEvent._eventUIQueryTimingsReceived = new ULSEvent_Dssiiiisssss(29626490U);
				}
				return ULSEvent._eventUIQueryTimingsReceived;
			}
		}

		// Token: 0x17008DC0 RID: 36288
		// (get) Token: 0x0601B833 RID: 112691 RVA: 0x00967ADD File Offset: 0x00965CDD
		public static ULSEvent_Dsssssiii eventUIQueryVerboseTimingsReceived
		{
			get
			{
				if (ULSEvent._eventUIQueryVerboseTimingsReceived == null)
				{
					ULSEvent._eventUIQueryVerboseTimingsReceived = new ULSEvent_Dsssssiii(29626491U);
				}
				return ULSEvent._eventUIQueryVerboseTimingsReceived;
			}
		}

		// Token: 0x17008DC1 RID: 36289
		// (get) Token: 0x0601B834 RID: 112692 RVA: 0x00967AFA File Offset: 0x00965CFA
		public static ULSEvent_ssssii eventWebPartQueryDone
		{
			get
			{
				if (ULSEvent._eventWebPartQueryDone == null)
				{
					ULSEvent._eventWebPartQueryDone = new ULSEvent_ssssii(29626492U);
				}
				return ULSEvent._eventWebPartQueryDone;
			}
		}

		// Token: 0x17008DC2 RID: 36290
		// (get) Token: 0x0601B835 RID: 112693 RVA: 0x00967B17 File Offset: 0x00965D17
		public static ULSEvent_Dsssssii eventWebPartQueryTimingsReceived
		{
			get
			{
				if (ULSEvent._eventWebPartQueryTimingsReceived == null)
				{
					ULSEvent._eventWebPartQueryTimingsReceived = new ULSEvent_Dsssssii(29626493U);
				}
				return ULSEvent._eventWebPartQueryTimingsReceived;
			}
		}

		// Token: 0x17008DC3 RID: 36291
		// (get) Token: 0x0601B836 RID: 112694 RVA: 0x00967B34 File Offset: 0x00965D34
		public static ULSEvent_sssiiisis eventOMQueryDone
		{
			get
			{
				if (ULSEvent._eventOMQueryDone == null)
				{
					ULSEvent._eventOMQueryDone = new ULSEvent_sssiiisis(29626494U);
				}
				return ULSEvent._eventOMQueryDone;
			}
		}

		// Token: 0x17008DC4 RID: 36292
		// (get) Token: 0x0601B837 RID: 112695 RVA: 0x00967B51 File Offset: 0x00965D51
		public static ULSEvent_Dssiiiissssss eventOMQueryTimingsReceived
		{
			get
			{
				if (ULSEvent._eventOMQueryTimingsReceived == null)
				{
					ULSEvent._eventOMQueryTimingsReceived = new ULSEvent_Dssiiiissssss(29626495U);
				}
				return ULSEvent._eventOMQueryTimingsReceived;
			}
		}

		// Token: 0x17008DC5 RID: 36293
		// (get) Token: 0x0601B838 RID: 112696 RVA: 0x00967B6E File Offset: 0x00965D6E
		public static ULSEvent_Dssssiiisis eventOMQueryVerboseTimingsReceived
		{
			get
			{
				if (ULSEvent._eventOMQueryVerboseTimingsReceived == null)
				{
					ULSEvent._eventOMQueryVerboseTimingsReceived = new ULSEvent_Dssssiiisis(29626496U);
				}
				return ULSEvent._eventOMQueryVerboseTimingsReceived;
			}
		}

		// Token: 0x17008DC6 RID: 36294
		// (get) Token: 0x0601B839 RID: 112697 RVA: 0x00967B8B File Offset: 0x00965D8B
		public static ULSEvent_ssss eventQueryError
		{
			get
			{
				if (ULSEvent._eventQueryError == null)
				{
					ULSEvent._eventQueryError = new ULSEvent_ssss(29626497U);
				}
				return ULSEvent._eventQueryError;
			}
		}

		// Token: 0x17008DC7 RID: 36295
		// (get) Token: 0x0601B83A RID: 112698 RVA: 0x00967BA8 File Offset: 0x00965DA8
		public static ULSEvent_Dsssss eventQueryErrorReceived
		{
			get
			{
				if (ULSEvent._eventQueryErrorReceived == null)
				{
					ULSEvent._eventQueryErrorReceived = new ULSEvent_Dsssss(29626498U);
				}
				return ULSEvent._eventQueryErrorReceived;
			}
		}

		// Token: 0x17008DC8 RID: 36296
		// (get) Token: 0x0601B83B RID: 112699 RVA: 0x00967BC5 File Offset: 0x00965DC5
		public static ULSEvent_si eventSearchPluginInternalError
		{
			get
			{
				if (ULSEvent._eventSearchPluginInternalError == null)
				{
					ULSEvent._eventSearchPluginInternalError = new ULSEvent_si(29626499U);
				}
				return ULSEvent._eventSearchPluginInternalError;
			}
		}

		// Token: 0x17008DC9 RID: 36297
		// (get) Token: 0x0601B83C RID: 112700 RVA: 0x00967BE2 File Offset: 0x00965DE2
		public static ULSEvent_s eventSearchPluginConfigReadError
		{
			get
			{
				if (ULSEvent._eventSearchPluginConfigReadError == null)
				{
					ULSEvent._eventSearchPluginConfigReadError = new ULSEvent_s(29626500U);
				}
				return ULSEvent._eventSearchPluginConfigReadError;
			}
		}

		// Token: 0x17008DCA RID: 36298
		// (get) Token: 0x0601B83D RID: 112701 RVA: 0x00967BFF File Offset: 0x00965DFF
		public static ULSEvent_ss eventSearchPluginConnectError
		{
			get
			{
				if (ULSEvent._eventSearchPluginConnectError == null)
				{
					ULSEvent._eventSearchPluginConnectError = new ULSEvent_ss(29626501U);
				}
				return ULSEvent._eventSearchPluginConnectError;
			}
		}

		// Token: 0x17008DCB RID: 36299
		// (get) Token: 0x0601B83E RID: 112702 RVA: 0x00967C1C File Offset: 0x00965E1C
		public static ULSEvent_s eventSearchPluginWorkerThreadError
		{
			get
			{
				if (ULSEvent._eventSearchPluginWorkerThreadError == null)
				{
					ULSEvent._eventSearchPluginWorkerThreadError = new ULSEvent_s(29626502U);
				}
				return ULSEvent._eventSearchPluginWorkerThreadError;
			}
		}

		// Token: 0x17008DCC RID: 36300
		// (get) Token: 0x0601B83F RID: 112703 RVA: 0x00967C39 File Offset: 0x00965E39
		public static ULSEvent_s eventSearchPluginPerfMonError
		{
			get
			{
				if (ULSEvent._eventSearchPluginPerfMonError == null)
				{
					ULSEvent._eventSearchPluginPerfMonError = new ULSEvent_s(29626503U);
				}
				return ULSEvent._eventSearchPluginPerfMonError;
			}
		}

		// Token: 0x17008DCD RID: 36301
		// (get) Token: 0x0601B840 RID: 112704 RVA: 0x00967C56 File Offset: 0x00965E56
		public static ULSEvent_sss eventSearchWordBreakerFailedToLoad
		{
			get
			{
				if (ULSEvent._eventSearchWordBreakerFailedToLoad == null)
				{
					ULSEvent._eventSearchWordBreakerFailedToLoad = new ULSEvent_sss(29626504U);
				}
				return ULSEvent._eventSearchWordBreakerFailedToLoad;
			}
		}

		// Token: 0x17008DCE RID: 36302
		// (get) Token: 0x0601B841 RID: 112705 RVA: 0x00967C73 File Offset: 0x00965E73
		public static ULSEvent_sss eventSearchStemmerFailedToLoad
		{
			get
			{
				if (ULSEvent._eventSearchStemmerFailedToLoad == null)
				{
					ULSEvent._eventSearchStemmerFailedToLoad = new ULSEvent_sss(29626505U);
				}
				return ULSEvent._eventSearchStemmerFailedToLoad;
			}
		}

		// Token: 0x17008DCF RID: 36303
		// (get) Token: 0x0601B842 RID: 112706 RVA: 0x00967C90 File Offset: 0x00965E90
		public static ULSEvent_sss eventSearchDYMSuggestedFailedToLoad
		{
			get
			{
				if (ULSEvent._eventSearchDYMSuggestedFailedToLoad == null)
				{
					ULSEvent._eventSearchDYMSuggestedFailedToLoad = new ULSEvent_sss(29626506U);
				}
				return ULSEvent._eventSearchDYMSuggestedFailedToLoad;
			}
		}

		// Token: 0x17008DD0 RID: 36304
		// (get) Token: 0x0601B843 RID: 112707 RVA: 0x00967CAD File Offset: 0x00965EAD
		public static ULSEvent_sss eventSearchSpellingAlterationStemmerFailedToLoad
		{
			get
			{
				if (ULSEvent._eventSearchSpellingAlterationStemmerFailedToLoad == null)
				{
					ULSEvent._eventSearchSpellingAlterationStemmerFailedToLoad = new ULSEvent_sss(29626507U);
				}
				return ULSEvent._eventSearchSpellingAlterationStemmerFailedToLoad;
			}
		}

		// Token: 0x17008DD1 RID: 36305
		// (get) Token: 0x0601B844 RID: 112708 RVA: 0x00967CCA File Offset: 0x00965ECA
		public static ULSEvent_sss eventSearchSpeechRecognizerFailedToLoad
		{
			get
			{
				if (ULSEvent._eventSearchSpeechRecognizerFailedToLoad == null)
				{
					ULSEvent._eventSearchSpeechRecognizerFailedToLoad = new ULSEvent_sss(29626508U);
				}
				return ULSEvent._eventSearchSpeechRecognizerFailedToLoad;
			}
		}

		// Token: 0x17008DD2 RID: 36306
		// (get) Token: 0x0601B845 RID: 112709 RVA: 0x00967CE7 File Offset: 0x00965EE7
		public static ULSEvent_sss eventSearchComponentTransitionBegun
		{
			get
			{
				if (ULSEvent._eventSearchComponentTransitionBegun == null)
				{
					ULSEvent._eventSearchComponentTransitionBegun = new ULSEvent_sss(29626509U);
				}
				return ULSEvent._eventSearchComponentTransitionBegun;
			}
		}

		// Token: 0x17008DD3 RID: 36307
		// (get) Token: 0x0601B846 RID: 112710 RVA: 0x00967D04 File Offset: 0x00965F04
		public static ULSEvent_ssss eventSearchComponentTransitionCompleted
		{
			get
			{
				if (ULSEvent._eventSearchComponentTransitionCompleted == null)
				{
					ULSEvent._eventSearchComponentTransitionCompleted = new ULSEvent_ssss(29626510U);
				}
				return ULSEvent._eventSearchComponentTransitionCompleted;
			}
		}

		// Token: 0x17008DD4 RID: 36308
		// (get) Token: 0x0601B847 RID: 112711 RVA: 0x00967D21 File Offset: 0x00965F21
		public static ULSEvent_ssss eventSearchComponentTransitionCancelled
		{
			get
			{
				if (ULSEvent._eventSearchComponentTransitionCancelled == null)
				{
					ULSEvent._eventSearchComponentTransitionCancelled = new ULSEvent_ssss(29626511U);
				}
				return ULSEvent._eventSearchComponentTransitionCancelled;
			}
		}

		// Token: 0x17008DD5 RID: 36309
		// (get) Token: 0x0601B848 RID: 112712 RVA: 0x00967D3E File Offset: 0x00965F3E
		public static ULSEvent_sssss eventSearchComponentTransitionWarning
		{
			get
			{
				if (ULSEvent._eventSearchComponentTransitionWarning == null)
				{
					ULSEvent._eventSearchComponentTransitionWarning = new ULSEvent_sssss(29626512U);
				}
				return ULSEvent._eventSearchComponentTransitionWarning;
			}
		}

		// Token: 0x17008DD6 RID: 36310
		// (get) Token: 0x0601B849 RID: 112713 RVA: 0x00967D5B File Offset: 0x00965F5B
		public static ULSEvent_sssss eventSearchComponentTransitionFailed
		{
			get
			{
				if (ULSEvent._eventSearchComponentTransitionFailed == null)
				{
					ULSEvent._eventSearchComponentTransitionFailed = new ULSEvent_sssss(29626513U);
				}
				return ULSEvent._eventSearchComponentTransitionFailed;
			}
		}

		// Token: 0x17008DD7 RID: 36311
		// (get) Token: 0x0601B84A RID: 112714 RVA: 0x00967D78 File Offset: 0x00965F78
		public static ULSEvent_s eventSearchInternalDeadlockDetected
		{
			get
			{
				if (ULSEvent._eventSearchInternalDeadlockDetected == null)
				{
					ULSEvent._eventSearchInternalDeadlockDetected = new ULSEvent_s(29626514U);
				}
				return ULSEvent._eventSearchInternalDeadlockDetected;
			}
		}

		// Token: 0x17008DD8 RID: 36312
		// (get) Token: 0x0601B84B RID: 112715 RVA: 0x00967D95 File Offset: 0x00965F95
		public static ULSEvent_s eventSearchApplicationNeedsRemount
		{
			get
			{
				if (ULSEvent._eventSearchApplicationNeedsRemount == null)
				{
					ULSEvent._eventSearchApplicationNeedsRemount = new ULSEvent_s(29626515U);
				}
				return ULSEvent._eventSearchApplicationNeedsRemount;
			}
		}

		// Token: 0x17008DD9 RID: 36313
		// (get) Token: 0x0601B84C RID: 112716 RVA: 0x00967DB2 File Offset: 0x00965FB2
		public static ULSEvent_sssss eventLowDownTimeOSSUpgradeFailed
		{
			get
			{
				if (ULSEvent._eventLowDownTimeOSSUpgradeFailed == null)
				{
					ULSEvent._eventLowDownTimeOSSUpgradeFailed = new ULSEvent_sssss(29626516U);
				}
				return ULSEvent._eventLowDownTimeOSSUpgradeFailed;
			}
		}

		// Token: 0x17008DDA RID: 36314
		// (get) Token: 0x0601B84D RID: 112717 RVA: 0x00967DCF File Offset: 0x00965FCF
		public static ULSEvent_ssssss eventLowDownTimeOSSSynchronizationFailed
		{
			get
			{
				if (ULSEvent._eventLowDownTimeOSSSynchronizationFailed == null)
				{
					ULSEvent._eventLowDownTimeOSSSynchronizationFailed = new ULSEvent_ssssss(29626517U);
				}
				return ULSEvent._eventLowDownTimeOSSSynchronizationFailed;
			}
		}

		// Token: 0x17008DDB RID: 36315
		// (get) Token: 0x0601B84E RID: 112718 RVA: 0x00967DEC File Offset: 0x00965FEC
		public static ULSEvent_s eventSearchGathererAdminDBSchemaVersionPatchError
		{
			get
			{
				if (ULSEvent._eventSearchGathererAdminDBSchemaVersionPatchError == null)
				{
					ULSEvent._eventSearchGathererAdminDBSchemaVersionPatchError = new ULSEvent_s(29626518U);
				}
				return ULSEvent._eventSearchGathererAdminDBSchemaVersionPatchError;
			}
		}

		// Token: 0x17008DDC RID: 36316
		// (get) Token: 0x0601B84F RID: 112719 RVA: 0x00967E09 File Offset: 0x00966009
		public static ULSEvent_s eventSearchGathererMetadataDBSchemaVersionPatchError
		{
			get
			{
				if (ULSEvent._eventSearchGathererMetadataDBSchemaVersionPatchError == null)
				{
					ULSEvent._eventSearchGathererMetadataDBSchemaVersionPatchError = new ULSEvent_s(29626519U);
				}
				return ULSEvent._eventSearchGathererMetadataDBSchemaVersionPatchError;
			}
		}

		// Token: 0x17008DDD RID: 36317
		// (get) Token: 0x0601B850 RID: 112720 RVA: 0x00967E26 File Offset: 0x00966026
		public static ULSEvent_s eventSearchGathererDBSchemaVersionPatchError
		{
			get
			{
				if (ULSEvent._eventSearchGathererDBSchemaVersionPatchError == null)
				{
					ULSEvent._eventSearchGathererDBSchemaVersionPatchError = new ULSEvent_s(29626520U);
				}
				return ULSEvent._eventSearchGathererDBSchemaVersionPatchError;
			}
		}

		// Token: 0x17008DDE RID: 36318
		// (get) Token: 0x0601B851 RID: 112721 RVA: 0x00967E43 File Offset: 0x00966043
		public static ULSEvent_ss eventSearchServerPropagationWarningReport
		{
			get
			{
				if (ULSEvent._eventSearchServerPropagationWarningReport == null)
				{
					ULSEvent._eventSearchServerPropagationWarningReport = new ULSEvent_ss(29626521U);
				}
				return ULSEvent._eventSearchServerPropagationWarningReport;
			}
		}

		// Token: 0x17008DDF RID: 36319
		// (get) Token: 0x0601B852 RID: 112722 RVA: 0x00967E60 File Offset: 0x00966060
		public static ULSEvent_sss eventSearchComponentInvalidIndexPath
		{
			get
			{
				if (ULSEvent._eventSearchComponentInvalidIndexPath == null)
				{
					ULSEvent._eventSearchComponentInvalidIndexPath = new ULSEvent_sss(29626522U);
				}
				return ULSEvent._eventSearchComponentInvalidIndexPath;
			}
		}

		// Token: 0x17008DE0 RID: 36320
		// (get) Token: 0x0601B853 RID: 112723 RVA: 0x00967E7D File Offset: 0x0096607D
		public static ULSEvent_sss eventSearchComponentIndexPathUnauthorized
		{
			get
			{
				if (ULSEvent._eventSearchComponentIndexPathUnauthorized == null)
				{
					ULSEvent._eventSearchComponentIndexPathUnauthorized = new ULSEvent_sss(29626523U);
				}
				return ULSEvent._eventSearchComponentIndexPathUnauthorized;
			}
		}

		// Token: 0x17008DE1 RID: 36321
		// (get) Token: 0x0601B854 RID: 112724 RVA: 0x00967E9A File Offset: 0x0096609A
		public static ULSEvent_s eventSearchDBSizeCloseToLimit
		{
			get
			{
				if (ULSEvent._eventSearchDBSizeCloseToLimit == null)
				{
					ULSEvent._eventSearchDBSizeCloseToLimit = new ULSEvent_s(29626524U);
				}
				return ULSEvent._eventSearchDBSizeCloseToLimit;
			}
		}

		// Token: 0x17008DE2 RID: 36322
		// (get) Token: 0x0601B855 RID: 112725 RVA: 0x00967EB7 File Offset: 0x009660B7
		public static ULSEvent_ss eventAdminAudit_SiteHitRuleAdded
		{
			get
			{
				if (ULSEvent._eventAdminAudit_SiteHitRuleAdded == null)
				{
					ULSEvent._eventAdminAudit_SiteHitRuleAdded = new ULSEvent_ss(29626525U);
				}
				return ULSEvent._eventAdminAudit_SiteHitRuleAdded;
			}
		}

		// Token: 0x17008DE3 RID: 36323
		// (get) Token: 0x0601B856 RID: 112726 RVA: 0x00967ED4 File Offset: 0x009660D4
		public static ULSEvent_ss eventAdminAudit_SiteHitRuleModified
		{
			get
			{
				if (ULSEvent._eventAdminAudit_SiteHitRuleModified == null)
				{
					ULSEvent._eventAdminAudit_SiteHitRuleModified = new ULSEvent_ss(29626526U);
				}
				return ULSEvent._eventAdminAudit_SiteHitRuleModified;
			}
		}

		// Token: 0x17008DE4 RID: 36324
		// (get) Token: 0x0601B857 RID: 112727 RVA: 0x00967EF1 File Offset: 0x009660F1
		public static ULSEvent_ss eventAdminAudit_SiteHitRuleRemoved
		{
			get
			{
				if (ULSEvent._eventAdminAudit_SiteHitRuleRemoved == null)
				{
					ULSEvent._eventAdminAudit_SiteHitRuleRemoved = new ULSEvent_ss(29626527U);
				}
				return ULSEvent._eventAdminAudit_SiteHitRuleRemoved;
			}
		}

		// Token: 0x17008DE5 RID: 36325
		// (get) Token: 0x0601B858 RID: 112728 RVA: 0x00967F0E File Offset: 0x0096610E
		public static ULSEvent_siis eventAdminAudit_SiteHitRulePriorityModified
		{
			get
			{
				if (ULSEvent._eventAdminAudit_SiteHitRulePriorityModified == null)
				{
					ULSEvent._eventAdminAudit_SiteHitRulePriorityModified = new ULSEvent_siis(29626528U);
				}
				return ULSEvent._eventAdminAudit_SiteHitRulePriorityModified;
			}
		}

		// Token: 0x17008DE6 RID: 36326
		// (get) Token: 0x0601B859 RID: 112729 RVA: 0x00967F2B File Offset: 0x0096612B
		public static ULSEvent_ss eventAdminAudit_FederatedLocationAdded
		{
			get
			{
				if (ULSEvent._eventAdminAudit_FederatedLocationAdded == null)
				{
					ULSEvent._eventAdminAudit_FederatedLocationAdded = new ULSEvent_ss(29626529U);
				}
				return ULSEvent._eventAdminAudit_FederatedLocationAdded;
			}
		}

		// Token: 0x17008DE7 RID: 36327
		// (get) Token: 0x0601B85A RID: 112730 RVA: 0x00967F48 File Offset: 0x00966148
		public static ULSEvent_ss eventAdminAudit_FederatedLocationModified
		{
			get
			{
				if (ULSEvent._eventAdminAudit_FederatedLocationModified == null)
				{
					ULSEvent._eventAdminAudit_FederatedLocationModified = new ULSEvent_ss(29626530U);
				}
				return ULSEvent._eventAdminAudit_FederatedLocationModified;
			}
		}

		// Token: 0x17008DE8 RID: 36328
		// (get) Token: 0x0601B85B RID: 112731 RVA: 0x00967F65 File Offset: 0x00966165
		public static ULSEvent_ss eventAdminAudit_FederatedLocationRemoved
		{
			get
			{
				if (ULSEvent._eventAdminAudit_FederatedLocationRemoved == null)
				{
					ULSEvent._eventAdminAudit_FederatedLocationRemoved = new ULSEvent_ss(29626531U);
				}
				return ULSEvent._eventAdminAudit_FederatedLocationRemoved;
			}
		}

		// Token: 0x17008DE9 RID: 36329
		// (get) Token: 0x0601B85C RID: 112732 RVA: 0x00967F82 File Offset: 0x00966182
		public static ULSEvent_sss eventAdminAudit_ServerNameMappingAdded
		{
			get
			{
				if (ULSEvent._eventAdminAudit_ServerNameMappingAdded == null)
				{
					ULSEvent._eventAdminAudit_ServerNameMappingAdded = new ULSEvent_sss(29626532U);
				}
				return ULSEvent._eventAdminAudit_ServerNameMappingAdded;
			}
		}

		// Token: 0x17008DEA RID: 36330
		// (get) Token: 0x0601B85D RID: 112733 RVA: 0x00967F9F File Offset: 0x0096619F
		public static ULSEvent_ss eventAdminAudit_ServerNameMappingRemoved
		{
			get
			{
				if (ULSEvent._eventAdminAudit_ServerNameMappingRemoved == null)
				{
					ULSEvent._eventAdminAudit_ServerNameMappingRemoved = new ULSEvent_ss(29626533U);
				}
				return ULSEvent._eventAdminAudit_ServerNameMappingRemoved;
			}
		}

		// Token: 0x17008DEB RID: 36331
		// (get) Token: 0x0601B85E RID: 112734 RVA: 0x00967FBC File Offset: 0x009661BC
		public static ULSEvent_ss eventAdminAudit_FileTypeAdded
		{
			get
			{
				if (ULSEvent._eventAdminAudit_FileTypeAdded == null)
				{
					ULSEvent._eventAdminAudit_FileTypeAdded = new ULSEvent_ss(29626534U);
				}
				return ULSEvent._eventAdminAudit_FileTypeAdded;
			}
		}

		// Token: 0x17008DEC RID: 36332
		// (get) Token: 0x0601B85F RID: 112735 RVA: 0x00967FD9 File Offset: 0x009661D9
		public static ULSEvent_ss eventAdminAudit_FileTypeRemoved
		{
			get
			{
				if (ULSEvent._eventAdminAudit_FileTypeRemoved == null)
				{
					ULSEvent._eventAdminAudit_FileTypeRemoved = new ULSEvent_ss(29626535U);
				}
				return ULSEvent._eventAdminAudit_FileTypeRemoved;
			}
		}

		// Token: 0x17008DED RID: 36333
		// (get) Token: 0x0601B860 RID: 112736 RVA: 0x00967FF6 File Offset: 0x009661F6
		public static ULSEvent_s eventAdminAudit_FileTypeAllRemoved
		{
			get
			{
				if (ULSEvent._eventAdminAudit_FileTypeAllRemoved == null)
				{
					ULSEvent._eventAdminAudit_FileTypeAllRemoved = new ULSEvent_s(29626536U);
				}
				return ULSEvent._eventAdminAudit_FileTypeAllRemoved;
			}
		}

		// Token: 0x17008DEE RID: 36334
		// (get) Token: 0x0601B861 RID: 112737 RVA: 0x00968013 File Offset: 0x00966213
		public static ULSEvent_sss eventSearchGathererChangeLogError
		{
			get
			{
				if (ULSEvent._eventSearchGathererChangeLogError == null)
				{
					ULSEvent._eventSearchGathererChangeLogError = new ULSEvent_sss(29626537U);
				}
				return ULSEvent._eventSearchGathererChangeLogError;
			}
		}

		// Token: 0x17008DEF RID: 36335
		// (get) Token: 0x0601B862 RID: 112738 RVA: 0x00968030 File Offset: 0x00966230
		public static ULSEvent_iiii eventCrawlerHit
		{
			get
			{
				if (ULSEvent._eventCrawlerHit == null)
				{
					ULSEvent._eventCrawlerHit = new ULSEvent_iiii(29626538U);
				}
				return ULSEvent._eventCrawlerHit;
			}
		}

		// Token: 0x17008DF0 RID: 36336
		// (get) Token: 0x0601B863 RID: 112739 RVA: 0x0096804D File Offset: 0x0096624D
		public static ULSEvent_sssis eventSearchFlowDone
		{
			get
			{
				if (ULSEvent._eventSearchFlowDone == null)
				{
					ULSEvent._eventSearchFlowDone = new ULSEvent_sssis(29626539U);
				}
				return ULSEvent._eventSearchFlowDone;
			}
		}

		// Token: 0x17008DF1 RID: 36337
		// (get) Token: 0x0601B864 RID: 112740 RVA: 0x0096806A File Offset: 0x0096626A
		public static ULSEvent_ssssis eventSearchOperatorDone
		{
			get
			{
				if (ULSEvent._eventSearchOperatorDone == null)
				{
					ULSEvent._eventSearchOperatorDone = new ULSEvent_ssssis(29626540U);
				}
				return ULSEvent._eventSearchOperatorDone;
			}
		}

		// Token: 0x17008DF2 RID: 36338
		// (get) Token: 0x0601B865 RID: 112741 RVA: 0x00968087 File Offset: 0x00966287
		public static ULSEvent_ssis eventIndexLookupDone
		{
			get
			{
				if (ULSEvent._eventIndexLookupDone == null)
				{
					ULSEvent._eventIndexLookupDone = new ULSEvent_ssis(29626541U);
				}
				return ULSEvent._eventIndexLookupDone;
			}
		}

		// Token: 0x17008DF3 RID: 36339
		// (get) Token: 0x0601B866 RID: 112742 RVA: 0x009680A4 File Offset: 0x009662A4
		public static ULSEvent_s eventSearchFoundationQueryProcessingComponentStarted
		{
			get
			{
				if (ULSEvent._eventSearchFoundationQueryProcessingComponentStarted == null)
				{
					ULSEvent._eventSearchFoundationQueryProcessingComponentStarted = new ULSEvent_s(29626542U);
				}
				return ULSEvent._eventSearchFoundationQueryProcessingComponentStarted;
			}
		}

		// Token: 0x17008DF4 RID: 36340
		// (get) Token: 0x0601B867 RID: 112743 RVA: 0x009680C1 File Offset: 0x009662C1
		public static ULSEvent_s eventSearchFoundationQueryProcessingComponentStopped
		{
			get
			{
				if (ULSEvent._eventSearchFoundationQueryProcessingComponentStopped == null)
				{
					ULSEvent._eventSearchFoundationQueryProcessingComponentStopped = new ULSEvent_s(29626543U);
				}
				return ULSEvent._eventSearchFoundationQueryProcessingComponentStopped;
			}
		}

		// Token: 0x17008DF5 RID: 36341
		// (get) Token: 0x0601B868 RID: 112744 RVA: 0x009680DE File Offset: 0x009662DE
		public static ULSEvent_sssssssssssss eventQueryTags
		{
			get
			{
				if (ULSEvent._eventQueryTags == null)
				{
					ULSEvent._eventQueryTags = new ULSEvent_sssssssssssss(29626544U);
				}
				return ULSEvent._eventQueryTags;
			}
		}

		// Token: 0x17008DF6 RID: 36342
		// (get) Token: 0x0601B869 RID: 112745 RVA: 0x009680FB File Offset: 0x009662FB
		public static ULSEvent_sss eventQueryTagCustom
		{
			get
			{
				if (ULSEvent._eventQueryTagCustom == null)
				{
					ULSEvent._eventQueryTagCustom = new ULSEvent_sss(29626545U);
				}
				return ULSEvent._eventQueryTagCustom;
			}
		}

		// Token: 0x17008DF7 RID: 36343
		// (get) Token: 0x0601B86A RID: 112746 RVA: 0x00968118 File Offset: 0x00966318
		public static ULSEvent_Dssiiiissssss eventOMQueryBucketTimingsReceived
		{
			get
			{
				if (ULSEvent._eventOMQueryBucketTimingsReceived == null)
				{
					ULSEvent._eventOMQueryBucketTimingsReceived = new ULSEvent_Dssiiiissssss(29626546U);
				}
				return ULSEvent._eventOMQueryBucketTimingsReceived;
			}
		}

		// Token: 0x17008DF8 RID: 36344
		// (get) Token: 0x0601B86B RID: 112747 RVA: 0x00968135 File Offset: 0x00966335
		public static ULSEvent_siiiiiiii eventCrawlMonitoring
		{
			get
			{
				if (ULSEvent._eventCrawlMonitoring == null)
				{
					ULSEvent._eventCrawlMonitoring = new ULSEvent_siiiiiiii(29626547U);
				}
				return ULSEvent._eventCrawlMonitoring;
			}
		}

		// Token: 0x17008DF9 RID: 36345
		// (get) Token: 0x0601B86C RID: 112748 RVA: 0x00968152 File Offset: 0x00966352
		public static ULSEvent_ssiiiii eventCrawlCurrentLoad
		{
			get
			{
				if (ULSEvent._eventCrawlCurrentLoad == null)
				{
					ULSEvent._eventCrawlCurrentLoad = new ULSEvent_ssiiiii(29626548U);
				}
				return ULSEvent._eventCrawlCurrentLoad;
			}
		}

		// Token: 0x17008DFA RID: 36346
		// (get) Token: 0x0601B86D RID: 112749 RVA: 0x0096816F File Offset: 0x0096636F
		public static ULSEvent_GsGGs eventQPQueryStarted
		{
			get
			{
				if (ULSEvent._eventQPQueryStarted == null)
				{
					ULSEvent._eventQPQueryStarted = new ULSEvent_GsGGs(29626549U);
				}
				return ULSEvent._eventQPQueryStarted;
			}
		}

		// Token: 0x17008DFB RID: 36347
		// (get) Token: 0x0601B86E RID: 112750 RVA: 0x0096818C File Offset: 0x0096638C
		public static ULSEvent_GsGGsi eventQPQueryDone
		{
			get
			{
				if (ULSEvent._eventQPQueryDone == null)
				{
					ULSEvent._eventQPQueryDone = new ULSEvent_GsGGsi(29626550U);
				}
				return ULSEvent._eventQPQueryDone;
			}
		}

		// Token: 0x17008DFC RID: 36348
		// (get) Token: 0x0601B86F RID: 112751 RVA: 0x009681A9 File Offset: 0x009663A9
		public static ULSEvent_Gsssssi eventQPPerformanceCounter
		{
			get
			{
				if (ULSEvent._eventQPPerformanceCounter == null)
				{
					ULSEvent._eventQPPerformanceCounter = new ULSEvent_Gsssssi(29626551U);
				}
				return ULSEvent._eventQPPerformanceCounter;
			}
		}

		// Token: 0x17008DFD RID: 36349
		// (get) Token: 0x0601B870 RID: 112752 RVA: 0x009681C6 File Offset: 0x009663C6
		public static ULSEvent_ssss eventQueryThrottled
		{
			get
			{
				if (ULSEvent._eventQueryThrottled == null)
				{
					ULSEvent._eventQueryThrottled = new ULSEvent_ssss(29626552U);
				}
				return ULSEvent._eventQueryThrottled;
			}
		}

		// Token: 0x17008DFE RID: 36350
		// (get) Token: 0x0601B871 RID: 112753 RVA: 0x009681E3 File Offset: 0x009663E3
		public static ULSEvent_sssi eventDiagnosticsCounter
		{
			get
			{
				if (ULSEvent._eventDiagnosticsCounter == null)
				{
					ULSEvent._eventDiagnosticsCounter = new ULSEvent_sssi(29626553U);
				}
				return ULSEvent._eventDiagnosticsCounter;
			}
		}

		// Token: 0x17008DFF RID: 36351
		// (get) Token: 0x0601B872 RID: 112754 RVA: 0x00968200 File Offset: 0x00966400
		public static ULSEvent_ssssss eventFlowTimeout
		{
			get
			{
				if (ULSEvent._eventFlowTimeout == null)
				{
					ULSEvent._eventFlowTimeout = new ULSEvent_ssssss(29626554U);
				}
				return ULSEvent._eventFlowTimeout;
			}
		}

		// Token: 0x17008E00 RID: 36352
		// (get) Token: 0x0601B873 RID: 112755 RVA: 0x0096821D File Offset: 0x0096641D
		public static ULSEvent_s eventOverDocCountLimit
		{
			get
			{
				if (ULSEvent._eventOverDocCountLimit == null)
				{
					ULSEvent._eventOverDocCountLimit = new ULSEvent_s(29626555U);
				}
				return ULSEvent._eventOverDocCountLimit;
			}
		}

		// Token: 0x17008E01 RID: 36353
		// (get) Token: 0x0601B874 RID: 112756 RVA: 0x0096823A File Offset: 0x0096643A
		public static ULSEvent_s eventNearDocCountLimit
		{
			get
			{
				if (ULSEvent._eventNearDocCountLimit == null)
				{
					ULSEvent._eventNearDocCountLimit = new ULSEvent_s(29626556U);
				}
				return ULSEvent._eventNearDocCountLimit;
			}
		}

		// Token: 0x17008E02 RID: 36354
		// (get) Token: 0x0601B875 RID: 112757 RVA: 0x00968257 File Offset: 0x00966457
		public static ULSEvent_sss eventSearchGathererCrawlTargetUnavailable
		{
			get
			{
				if (ULSEvent._eventSearchGathererCrawlTargetUnavailable == null)
				{
					ULSEvent._eventSearchGathererCrawlTargetUnavailable = new ULSEvent_sss(29626557U);
				}
				return ULSEvent._eventSearchGathererCrawlTargetUnavailable;
			}
		}

		// Token: 0x17008E03 RID: 36355
		// (get) Token: 0x0601B876 RID: 112758 RVA: 0x00968274 File Offset: 0x00966474
		public static ULSEvent_is eventWSSDebugError
		{
			get
			{
				if (ULSEvent._eventWSSDebugError == null)
				{
					ULSEvent._eventWSSDebugError = new ULSEvent_is(117141504U);
				}
				return ULSEvent._eventWSSDebugError;
			}
		}

		// Token: 0x17008E04 RID: 36356
		// (get) Token: 0x0601B877 RID: 112759 RVA: 0x00968291 File Offset: 0x00966491
		public static ULSEvent_is eventWSSDebugWarning
		{
			get
			{
				if (ULSEvent._eventWSSDebugWarning == null)
				{
					ULSEvent._eventWSSDebugWarning = new ULSEvent_is(117141505U);
				}
				return ULSEvent._eventWSSDebugWarning;
			}
		}

		// Token: 0x17008E05 RID: 36357
		// (get) Token: 0x0601B878 RID: 112760 RVA: 0x009682AE File Offset: 0x009664AE
		public static ULSEvent_is eventWSSDebugInformation
		{
			get
			{
				if (ULSEvent._eventWSSDebugInformation == null)
				{
					ULSEvent._eventWSSDebugInformation = new ULSEvent_is(117141506U);
				}
				return ULSEvent._eventWSSDebugInformation;
			}
		}

		// Token: 0x17008E06 RID: 36358
		// (get) Token: 0x0601B879 RID: 112761 RVA: 0x009682CB File Offset: 0x009664CB
		public static ULSEvent_s eventULS2120
		{
			get
			{
				if (ULSEvent._eventULS2120 == null)
				{
					ULSEvent._eventULS2120 = new ULSEvent_s(117141507U);
				}
				return ULSEvent._eventULS2120;
			}
		}

		// Token: 0x17008E07 RID: 36359
		// (get) Token: 0x0601B87A RID: 112762 RVA: 0x009682E8 File Offset: 0x009664E8
		public static ULSEvent_s eventULS2121
		{
			get
			{
				if (ULSEvent._eventULS2121 == null)
				{
					ULSEvent._eventULS2121 = new ULSEvent_s(117141508U);
				}
				return ULSEvent._eventULS2121;
			}
		}

		// Token: 0x17008E08 RID: 36360
		// (get) Token: 0x0601B87B RID: 112763 RVA: 0x00968305 File Offset: 0x00966505
		public static ULSEvent_s eventULS2122
		{
			get
			{
				if (ULSEvent._eventULS2122 == null)
				{
					ULSEvent._eventULS2122 = new ULSEvent_s(117141509U);
				}
				return ULSEvent._eventULS2122;
			}
		}

		// Token: 0x17008E09 RID: 36361
		// (get) Token: 0x0601B87C RID: 112764 RVA: 0x00968322 File Offset: 0x00966522
		public static ULSEvent_s eventWSSHealthAnalyzerError_s
		{
			get
			{
				if (ULSEvent._eventWSSHealthAnalyzerError_s == null)
				{
					ULSEvent._eventWSSHealthAnalyzerError_s = new ULSEvent_s(117141510U);
				}
				return ULSEvent._eventWSSHealthAnalyzerError_s;
			}
		}

		// Token: 0x17008E0A RID: 36362
		// (get) Token: 0x0601B87D RID: 112765 RVA: 0x0096833F File Offset: 0x0096653F
		public static ULSEvent_s eventWSSHealthAnalyzerWarning_s
		{
			get
			{
				if (ULSEvent._eventWSSHealthAnalyzerWarning_s == null)
				{
					ULSEvent._eventWSSHealthAnalyzerWarning_s = new ULSEvent_s(117141511U);
				}
				return ULSEvent._eventWSSHealthAnalyzerWarning_s;
			}
		}

		// Token: 0x17008E0B RID: 36363
		// (get) Token: 0x0601B87E RID: 112766 RVA: 0x0096835C File Offset: 0x0096655C
		public static ULSEvent_s eventWSSHealthAnalyzerInformation_s
		{
			get
			{
				if (ULSEvent._eventWSSHealthAnalyzerInformation_s == null)
				{
					ULSEvent._eventWSSHealthAnalyzerInformation_s = new ULSEvent_s(117141512U);
				}
				return ULSEvent._eventWSSHealthAnalyzerInformation_s;
			}
		}

		// Token: 0x17008E0C RID: 36364
		// (get) Token: 0x0601B87F RID: 112767 RVA: 0x00968379 File Offset: 0x00966579
		public static ULSEvent_sss eventWSSLoginFailed
		{
			get
			{
				if (ULSEvent._eventWSSLoginFailed == null)
				{
					ULSEvent._eventWSSLoginFailed = new ULSEvent_sss(117141513U);
				}
				return ULSEvent._eventWSSLoginFailed;
			}
		}

		// Token: 0x17008E0D RID: 36365
		// (get) Token: 0x0601B880 RID: 112768 RVA: 0x00968396 File Offset: 0x00966596
		public static ULSEvent_s eventWSSBackupPermFailure
		{
			get
			{
				if (ULSEvent._eventWSSBackupPermFailure == null)
				{
					ULSEvent._eventWSSBackupPermFailure = new ULSEvent_s(117141514U);
				}
				return ULSEvent._eventWSSBackupPermFailure;
			}
		}

		// Token: 0x17008E0E RID: 36366
		// (get) Token: 0x0601B881 RID: 112769 RVA: 0x009683B3 File Offset: 0x009665B3
		public static ULSEvent_ss eventWSSServerNotFound
		{
			get
			{
				if (ULSEvent._eventWSSServerNotFound == null)
				{
					ULSEvent._eventWSSServerNotFound = new ULSEvent_ss(117141515U);
				}
				return ULSEvent._eventWSSServerNotFound;
			}
		}

		// Token: 0x17008E0F RID: 36367
		// (get) Token: 0x0601B882 RID: 112770 RVA: 0x009683D0 File Offset: 0x009665D0
		public static ULSEvent_s eventWSSNetworkProtocolFailure
		{
			get
			{
				if (ULSEvent._eventWSSNetworkProtocolFailure == null)
				{
					ULSEvent._eventWSSNetworkProtocolFailure = new ULSEvent_s(117141516U);
				}
				return ULSEvent._eventWSSNetworkProtocolFailure;
			}
		}

		// Token: 0x17008E10 RID: 36368
		// (get) Token: 0x0601B883 RID: 112771 RVA: 0x009683ED File Offset: 0x009665ED
		public static ULSEvent_ eventWSSNoADPerm
		{
			get
			{
				if (ULSEvent._eventWSSNoADPerm == null)
				{
					ULSEvent._eventWSSNoADPerm = new ULSEvent_(117141517U);
				}
				return ULSEvent._eventWSSNoADPerm;
			}
		}

		// Token: 0x17008E11 RID: 36369
		// (get) Token: 0x0601B884 RID: 112772 RVA: 0x0096840A File Offset: 0x0096660A
		public static ULSEvent_s eventWSSNoADOU
		{
			get
			{
				if (ULSEvent._eventWSSNoADOU == null)
				{
					ULSEvent._eventWSSNoADOU = new ULSEvent_s(117141518U);
				}
				return ULSEvent._eventWSSNoADOU;
			}
		}

		// Token: 0x17008E12 RID: 36370
		// (get) Token: 0x0601B885 RID: 112773 RVA: 0x00968427 File Offset: 0x00966627
		public static ULSEvent_s eventWSSUnsupportedSQLVersion
		{
			get
			{
				if (ULSEvent._eventWSSUnsupportedSQLVersion == null)
				{
					ULSEvent._eventWSSUnsupportedSQLVersion = new ULSEvent_s(117141519U);
				}
				return ULSEvent._eventWSSUnsupportedSQLVersion;
			}
		}

		// Token: 0x17008E13 RID: 36371
		// (get) Token: 0x0601B886 RID: 112774 RVA: 0x00968444 File Offset: 0x00966644
		public static ULSEvent_sss eventWSSDatabaseFull
		{
			get
			{
				if (ULSEvent._eventWSSDatabaseFull == null)
				{
					ULSEvent._eventWSSDatabaseFull = new ULSEvent_sss(117141520U);
				}
				return ULSEvent._eventWSSDatabaseFull;
			}
		}

		// Token: 0x17008E14 RID: 36372
		// (get) Token: 0x0601B887 RID: 112775 RVA: 0x00968461 File Offset: 0x00966661
		public static ULSEvent_ss eventWSSUncleanDatabase
		{
			get
			{
				if (ULSEvent._eventWSSUncleanDatabase == null)
				{
					ULSEvent._eventWSSUncleanDatabase = new ULSEvent_ss(117141521U);
				}
				return ULSEvent._eventWSSUncleanDatabase;
			}
		}

		// Token: 0x17008E15 RID: 36373
		// (get) Token: 0x0601B888 RID: 112776 RVA: 0x0096847E File Offset: 0x0096667E
		public static ULSEvent_sss eventWSSDatabaseNotFound
		{
			get
			{
				if (ULSEvent._eventWSSDatabaseNotFound == null)
				{
					ULSEvent._eventWSSDatabaseNotFound = new ULSEvent_sss(117141522U);
				}
				return ULSEvent._eventWSSDatabaseNotFound;
			}
		}

		// Token: 0x17008E16 RID: 36374
		// (get) Token: 0x0601B889 RID: 112777 RVA: 0x0096849B File Offset: 0x0096669B
		public static ULSEvent_s eventULS3861
		{
			get
			{
				if (ULSEvent._eventULS3861 == null)
				{
					ULSEvent._eventULS3861 = new ULSEvent_s(117141523U);
				}
				return ULSEvent._eventULS3861;
			}
		}

		// Token: 0x17008E17 RID: 36375
		// (get) Token: 0x0601B88A RID: 112778 RVA: 0x009684B8 File Offset: 0x009666B8
		public static ULSEvent_s eventULS3863
		{
			get
			{
				if (ULSEvent._eventULS3863 == null)
				{
					ULSEvent._eventULS3863 = new ULSEvent_s(117141524U);
				}
				return ULSEvent._eventULS3863;
			}
		}

		// Token: 0x17008E18 RID: 36376
		// (get) Token: 0x0601B88B RID: 112779 RVA: 0x009684D5 File Offset: 0x009666D5
		public static ULSEvent_s eventULS3899
		{
			get
			{
				if (ULSEvent._eventULS3899 == null)
				{
					ULSEvent._eventULS3899 = new ULSEvent_s(117141525U);
				}
				return ULSEvent._eventULS3899;
			}
		}

		// Token: 0x17008E19 RID: 36377
		// (get) Token: 0x0601B88C RID: 112780 RVA: 0x009684F2 File Offset: 0x009666F2
		public static ULSEvent_ss eventWSSDatabaseReadOnly
		{
			get
			{
				if (ULSEvent._eventWSSDatabaseReadOnly == null)
				{
					ULSEvent._eventWSSDatabaseReadOnly = new ULSEvent_ss(117141526U);
				}
				return ULSEvent._eventWSSDatabaseReadOnly;
			}
		}

		// Token: 0x17008E1A RID: 36378
		// (get) Token: 0x0601B88D RID: 112781 RVA: 0x0096850F File Offset: 0x0096670F
		public static ULSEvent_ss eventWSSWrongCollation
		{
			get
			{
				if (ULSEvent._eventWSSWrongCollation == null)
				{
					ULSEvent._eventWSSWrongCollation = new ULSEvent_ss(117141527U);
				}
				return ULSEvent._eventWSSWrongCollation;
			}
		}

		// Token: 0x17008E1B RID: 36379
		// (get) Token: 0x0601B88E RID: 112782 RVA: 0x0096852C File Offset: 0x0096672C
		public static ULSEvent_s eventULS5006
		{
			get
			{
				if (ULSEvent._eventULS5006 == null)
				{
					ULSEvent._eventULS5006 = new ULSEvent_s(117141528U);
				}
				return ULSEvent._eventULS5006;
			}
		}

		// Token: 0x17008E1C RID: 36380
		// (get) Token: 0x0601B88F RID: 112783 RVA: 0x00968549 File Offset: 0x00966749
		public static ULSEvent_s eventULS5007
		{
			get
			{
				if (ULSEvent._eventULS5007 == null)
				{
					ULSEvent._eventULS5007 = new ULSEvent_s(117141529U);
				}
				return ULSEvent._eventULS5007;
			}
		}

		// Token: 0x17008E1D RID: 36381
		// (get) Token: 0x0601B890 RID: 112784 RVA: 0x00968566 File Offset: 0x00966766
		public static ULSEvent_s eventULS5008
		{
			get
			{
				if (ULSEvent._eventULS5008 == null)
				{
					ULSEvent._eventULS5008 = new ULSEvent_s(117141530U);
				}
				return ULSEvent._eventULS5008;
			}
		}

		// Token: 0x17008E1E RID: 36382
		// (get) Token: 0x0601B891 RID: 112785 RVA: 0x00968583 File Offset: 0x00966783
		public static ULSEvent_s eventULS5009
		{
			get
			{
				if (ULSEvent._eventULS5009 == null)
				{
					ULSEvent._eventULS5009 = new ULSEvent_s(117141531U);
				}
				return ULSEvent._eventULS5009;
			}
		}

		// Token: 0x17008E1F RID: 36383
		// (get) Token: 0x0601B892 RID: 112786 RVA: 0x009685A0 File Offset: 0x009667A0
		public static ULSEvent_s eventULS5010
		{
			get
			{
				if (ULSEvent._eventULS5010 == null)
				{
					ULSEvent._eventULS5010 = new ULSEvent_s(117141532U);
				}
				return ULSEvent._eventULS5010;
			}
		}

		// Token: 0x17008E20 RID: 36384
		// (get) Token: 0x0601B893 RID: 112787 RVA: 0x009685BD File Offset: 0x009667BD
		public static ULSEvent_s eventULS5011
		{
			get
			{
				if (ULSEvent._eventULS5011 == null)
				{
					ULSEvent._eventULS5011 = new ULSEvent_s(117141533U);
				}
				return ULSEvent._eventULS5011;
			}
		}

		// Token: 0x17008E21 RID: 36385
		// (get) Token: 0x0601B894 RID: 112788 RVA: 0x009685DA File Offset: 0x009667DA
		public static ULSEvent_s eventULS5012
		{
			get
			{
				if (ULSEvent._eventULS5012 == null)
				{
					ULSEvent._eventULS5012 = new ULSEvent_s(117141534U);
				}
				return ULSEvent._eventULS5012;
			}
		}

		// Token: 0x17008E22 RID: 36386
		// (get) Token: 0x0601B895 RID: 112789 RVA: 0x009685F7 File Offset: 0x009667F7
		public static ULSEvent_ssss eventWSS_Irm_HrEncryptDecrypt_HrIsProtected_Threw
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrEncryptDecrypt_HrIsProtected_Threw == null)
				{
					ULSEvent._eventWSS_Irm_HrEncryptDecrypt_HrIsProtected_Threw = new ULSEvent_ssss(117141535U);
				}
				return ULSEvent._eventWSS_Irm_HrEncryptDecrypt_HrIsProtected_Threw;
			}
		}

		// Token: 0x17008E23 RID: 36387
		// (get) Token: 0x0601B896 RID: 112790 RVA: 0x00968614 File Offset: 0x00966814
		public static ULSEvent_ssss eventWSS_Irm_HrEncryptDecrypt_HrInit_Threw
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrEncryptDecrypt_HrInit_Threw == null)
				{
					ULSEvent._eventWSS_Irm_HrEncryptDecrypt_HrInit_Threw = new ULSEvent_ssss(117141536U);
				}
				return ULSEvent._eventWSS_Irm_HrEncryptDecrypt_HrInit_Threw;
			}
		}

		// Token: 0x17008E24 RID: 36388
		// (get) Token: 0x0601B897 RID: 112791 RVA: 0x00968631 File Offset: 0x00966831
		public static ULSEvent_ssss eventWSS_Irm_HrEncryptDecrypt_HrProtect_Threw
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrEncryptDecrypt_HrProtect_Threw == null)
				{
					ULSEvent._eventWSS_Irm_HrEncryptDecrypt_HrProtect_Threw = new ULSEvent_ssss(117141537U);
				}
				return ULSEvent._eventWSS_Irm_HrEncryptDecrypt_HrProtect_Threw;
			}
		}

		// Token: 0x17008E25 RID: 36389
		// (get) Token: 0x0601B898 RID: 112792 RVA: 0x0096864E File Offset: 0x0096684E
		public static ULSEvent_ssss eventWSS_Irm_HrEncryptDecrypt_HrUnprotect_Threw
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrEncryptDecrypt_HrUnprotect_Threw == null)
				{
					ULSEvent._eventWSS_Irm_HrEncryptDecrypt_HrUnprotect_Threw = new ULSEvent_ssss(117141538U);
				}
				return ULSEvent._eventWSS_Irm_HrEncryptDecrypt_HrUnprotect_Threw;
			}
		}

		// Token: 0x17008E26 RID: 36390
		// (get) Token: 0x0601B899 RID: 112793 RVA: 0x0096866B File Offset: 0x0096686B
		public static ULSEvent_sssssx eventWSS_Irm_HrEncryptDecrypt_HrProtect_Failed
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrEncryptDecrypt_HrProtect_Failed == null)
				{
					ULSEvent._eventWSS_Irm_HrEncryptDecrypt_HrProtect_Failed = new ULSEvent_sssssx(117141539U);
				}
				return ULSEvent._eventWSS_Irm_HrEncryptDecrypt_HrProtect_Failed;
			}
		}

		// Token: 0x17008E27 RID: 36391
		// (get) Token: 0x0601B89A RID: 112794 RVA: 0x00968688 File Offset: 0x00966888
		public static ULSEvent_sssssx eventWSS_Irm_HrEncryptDecrypt_HrUnprotect_Failed
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrEncryptDecrypt_HrUnprotect_Failed == null)
				{
					ULSEvent._eventWSS_Irm_HrEncryptDecrypt_HrUnprotect_Failed = new ULSEvent_sssssx(117141540U);
				}
				return ULSEvent._eventWSS_Irm_HrEncryptDecrypt_HrUnprotect_Failed;
			}
		}

		// Token: 0x17008E28 RID: 36392
		// (get) Token: 0x0601B89B RID: 112795 RVA: 0x009686A5 File Offset: 0x009668A5
		public static ULSEvent_ss eventWSS_Irm_HrInitProtector_HrInit_Start
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrInitProtector_HrInit_Start == null)
				{
					ULSEvent._eventWSS_Irm_HrInitProtector_HrInit_Start = new ULSEvent_ss(117141541U);
				}
				return ULSEvent._eventWSS_Irm_HrInitProtector_HrInit_Start;
			}
		}

		// Token: 0x17008E29 RID: 36393
		// (get) Token: 0x0601B89C RID: 112796 RVA: 0x009686C2 File Offset: 0x009668C2
		public static ULSEvent_ss eventWSS_Irm_HrInitProtector_HrInit_Threw
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrInitProtector_HrInit_Threw == null)
				{
					ULSEvent._eventWSS_Irm_HrInitProtector_HrInit_Threw = new ULSEvent_ss(117141542U);
				}
				return ULSEvent._eventWSS_Irm_HrInitProtector_HrInit_Threw;
			}
		}

		// Token: 0x17008E2A RID: 36394
		// (get) Token: 0x0601B89D RID: 112797 RVA: 0x009686DF File Offset: 0x009668DF
		public static ULSEvent_ssx eventWSS_Irm_HrInitProtector_HrInit_Failed
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrInitProtector_HrInit_Failed == null)
				{
					ULSEvent._eventWSS_Irm_HrInitProtector_HrInit_Failed = new ULSEvent_ssx(117141543U);
				}
				return ULSEvent._eventWSS_Irm_HrInitProtector_HrInit_Failed;
			}
		}

		// Token: 0x17008E2B RID: 36395
		// (get) Token: 0x0601B89E RID: 112798 RVA: 0x009686FC File Offset: 0x009668FC
		public static ULSEvent_ss eventWSS_Irm_HrInitProtector_HrInit_Stop
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrInitProtector_HrInit_Stop == null)
				{
					ULSEvent._eventWSS_Irm_HrInitProtector_HrInit_Stop = new ULSEvent_ss(117141544U);
				}
				return ULSEvent._eventWSS_Irm_HrInitProtector_HrInit_Stop;
			}
		}

		// Token: 0x17008E2C RID: 36396
		// (get) Token: 0x0601B89F RID: 112799 RVA: 0x00968719 File Offset: 0x00966919
		public static ULSEvent_ss eventWSS_Irm_HrInitProtectors_Protector_Start
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrInitProtectors_Protector_Start == null)
				{
					ULSEvent._eventWSS_Irm_HrInitProtectors_Protector_Start = new ULSEvent_ss(117141545U);
				}
				return ULSEvent._eventWSS_Irm_HrInitProtectors_Protector_Start;
			}
		}

		// Token: 0x17008E2D RID: 36397
		// (get) Token: 0x0601B8A0 RID: 112800 RVA: 0x00968736 File Offset: 0x00966936
		public static ULSEvent_s eventWSS_Irm_HrInitProtectors_Protector_InvalidCLSID
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrInitProtectors_Protector_InvalidCLSID == null)
				{
					ULSEvent._eventWSS_Irm_HrInitProtectors_Protector_InvalidCLSID = new ULSEvent_s(117141546U);
				}
				return ULSEvent._eventWSS_Irm_HrInitProtectors_Protector_InvalidCLSID;
			}
		}

		// Token: 0x17008E2E RID: 36398
		// (get) Token: 0x0601B8A1 RID: 112801 RVA: 0x00968753 File Offset: 0x00966953
		public static ULSEvent_ssx eventWSS_Irm_HrInitProtectors_Protector_CoCreate1_Failed
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrInitProtectors_Protector_CoCreate1_Failed == null)
				{
					ULSEvent._eventWSS_Irm_HrInitProtectors_Protector_CoCreate1_Failed = new ULSEvent_ssx(117141547U);
				}
				return ULSEvent._eventWSS_Irm_HrInitProtectors_Protector_CoCreate1_Failed;
			}
		}

		// Token: 0x17008E2F RID: 36399
		// (get) Token: 0x0601B8A2 RID: 112802 RVA: 0x00968770 File Offset: 0x00966970
		public static ULSEvent_ssx eventWSS_Irm_HrInitProtectors_Protector_CoCreate2_Failed
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrInitProtectors_Protector_CoCreate2_Failed == null)
				{
					ULSEvent._eventWSS_Irm_HrInitProtectors_Protector_CoCreate2_Failed = new ULSEvent_ssx(117141548U);
				}
				return ULSEvent._eventWSS_Irm_HrInitProtectors_Protector_CoCreate2_Failed;
			}
		}

		// Token: 0x17008E30 RID: 36400
		// (get) Token: 0x0601B8A3 RID: 112803 RVA: 0x0096878D File Offset: 0x0096698D
		public static ULSEvent_ssx eventWSS_Irm_HrInitProtectors_Protector_QI_Failed
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrInitProtectors_Protector_QI_Failed == null)
				{
					ULSEvent._eventWSS_Irm_HrInitProtectors_Protector_QI_Failed = new ULSEvent_ssx(117141549U);
				}
				return ULSEvent._eventWSS_Irm_HrInitProtectors_Protector_QI_Failed;
			}
		}

		// Token: 0x17008E31 RID: 36401
		// (get) Token: 0x0601B8A4 RID: 112804 RVA: 0x009687AA File Offset: 0x009669AA
		public static ULSEvent_ss eventWSS_Irm_HrInitProtectors_Protector_Stop
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrInitProtectors_Protector_Stop == null)
				{
					ULSEvent._eventWSS_Irm_HrInitProtectors_Protector_Stop = new ULSEvent_ss(117141550U);
				}
				return ULSEvent._eventWSS_Irm_HrInitProtectors_Protector_Stop;
			}
		}

		// Token: 0x17008E32 RID: 36402
		// (get) Token: 0x0601B8A5 RID: 112805 RVA: 0x009687C7 File Offset: 0x009669C7
		public static ULSEvent_sx eventWSS_Irm_HrInitProtectors_Protector_GetExt_Failed
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrInitProtectors_Protector_GetExt_Failed == null)
				{
					ULSEvent._eventWSS_Irm_HrInitProtectors_Protector_GetExt_Failed = new ULSEvent_sx(117141551U);
				}
				return ULSEvent._eventWSS_Irm_HrInitProtectors_Protector_GetExt_Failed;
			}
		}

		// Token: 0x17008E33 RID: 36403
		// (get) Token: 0x0601B8A6 RID: 112806 RVA: 0x009687E4 File Offset: 0x009669E4
		public static ULSEvent_s eventWSS_Irm_HrEncryptDecrypt_Protector_InitFailed
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrEncryptDecrypt_Protector_InitFailed == null)
				{
					ULSEvent._eventWSS_Irm_HrEncryptDecrypt_Protector_InitFailed = new ULSEvent_s(117141552U);
				}
				return ULSEvent._eventWSS_Irm_HrEncryptDecrypt_Protector_InitFailed;
			}
		}

		// Token: 0x17008E34 RID: 36404
		// (get) Token: 0x0601B8A7 RID: 112807 RVA: 0x00968801 File Offset: 0x00966A01
		public static ULSEvent_ix eventWSS_Irm_Client_DrmGetServLoc_ELSE
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_DrmGetServLoc_ELSE == null)
				{
					ULSEvent._eventWSS_Irm_Client_DrmGetServLoc_ELSE = new ULSEvent_ix(117141553U);
				}
				return ULSEvent._eventWSS_Irm_Client_DrmGetServLoc_ELSE;
			}
		}

		// Token: 0x17008E35 RID: 36405
		// (get) Token: 0x0601B8A8 RID: 112808 RVA: 0x0096881E File Offset: 0x00966A1E
		public static ULSEvent_ssx eventWSS_Irm_Client_HrSetSignedIL
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrSetSignedIL == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrSetSignedIL = new ULSEvent_ssx(117141554U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrSetSignedIL;
			}
		}

		// Token: 0x17008E36 RID: 36406
		// (get) Token: 0x0601B8A9 RID: 112809 RVA: 0x0096883B File Offset: 0x00966A3B
		public static ULSEvent_ssx eventWSS_Irm_Client_HrSetServerEUL
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrSetServerEUL == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrSetServerEUL = new ULSEvent_ssx(117141555U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrSetServerEUL;
			}
		}

		// Token: 0x17008E37 RID: 36407
		// (get) Token: 0x0601B8AA RID: 112810 RVA: 0x00968858 File Offset: 0x00966A58
		public static ULSEvent_ssx eventWSS_Irm_Client_HrInitSignedIL
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitSignedIL == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitSignedIL = new ULSEvent_ssx(117141556U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitSignedIL;
			}
		}

		// Token: 0x17008E38 RID: 36408
		// (get) Token: 0x0601B8AB RID: 112811 RVA: 0x00968875 File Offset: 0x00966A75
		public static ULSEvent_ssx eventWSS_Irm_Client_HrInitEULCert_ELSE
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitEULCert_ELSE == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitEULCert_ELSE = new ULSEvent_ssx(117141557U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitEULCert_ELSE;
			}
		}

		// Token: 0x17008E39 RID: 36409
		// (get) Token: 0x0601B8AC RID: 112812 RVA: 0x00968892 File Offset: 0x00966A92
		public static ULSEvent_ssx eventWSS_Irm_Client_HrInitEncryptors
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitEncryptors == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitEncryptors = new ULSEvent_ssx(117141558U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitEncryptors;
			}
		}

		// Token: 0x17008E3A RID: 36410
		// (get) Token: 0x0601B8AD RID: 112813 RVA: 0x009688AF File Offset: 0x00966AAF
		public static ULSEvent_ssssssx eventWSS_Irm_Client_HrAddRight_DRMAddRightWithUser
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrAddRight_DRMAddRightWithUser == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrAddRight_DRMAddRightWithUser = new ULSEvent_ssssssx(117141559U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrAddRight_DRMAddRightWithUser;
			}
		}

		// Token: 0x17008E3B RID: 36411
		// (get) Token: 0x0601B8AE RID: 112814 RVA: 0x009688CC File Offset: 0x00966ACC
		public static ULSEvent_ssx eventWSS_Irm_Client_HrInitSignedIL_DRMSetAppSpecData
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMSetAppSpecData == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMSetAppSpecData = new ULSEvent_ssx(117141560U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMSetAppSpecData;
			}
		}

		// Token: 0x17008E3C RID: 36412
		// (get) Token: 0x0601B8AF RID: 112815 RVA: 0x009688E9 File Offset: 0x00966AE9
		public static ULSEvent_sssx eventWSS_Irm_Client_HrInitSignedIL_DRMSetNameAndDescription
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMSetNameAndDescription == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMSetNameAndDescription = new ULSEvent_sssx(117141561U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMSetNameAndDescription;
			}
		}

		// Token: 0x17008E3D RID: 36413
		// (get) Token: 0x0601B8B0 RID: 112816 RVA: 0x00968906 File Offset: 0x00966B06
		public static ULSEvent_sssx eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_ELSE
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_ELSE == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_ELSE = new ULSEvent_sssx(117141562U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_ELSE;
			}
		}

		// Token: 0x17008E3E RID: 36414
		// (get) Token: 0x0601B8B1 RID: 112817 RVA: 0x00968923 File Offset: 0x00966B23
		public static ULSEvent_sssx eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SrNF
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SrNF == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SrNF = new ULSEvent_sssx(117141563U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SrNF;
			}
		}

		// Token: 0x17008E3F RID: 36415
		// (get) Token: 0x0601B8B2 RID: 112818 RVA: 0x00968940 File Offset: 0x00966B40
		public static ULSEvent_sssx eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SvNF
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SvNF == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SvNF = new ULSEvent_sssx(117141564U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SvNF;
			}
		}

		// Token: 0x17008E40 RID: 36416
		// (get) Token: 0x0601B8B3 RID: 112819 RVA: 0x0096895D File Offset: 0x00966B5D
		public static ULSEvent_sssx eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_AF
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_AF == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_AF = new ULSEvent_sssx(117141565U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_AF;
			}
		}

		// Token: 0x17008E41 RID: 36417
		// (get) Token: 0x0601B8B4 RID: 112820 RVA: 0x0096897A File Offset: 0x00966B7A
		public static ULSEvent_sssx eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_CLC
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_CLC == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_CLC = new ULSEvent_sssx(117141566U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_CLC;
			}
		}

		// Token: 0x17008E42 RID: 36418
		// (get) Token: 0x0601B8B5 RID: 112821 RVA: 0x00968997 File Offset: 0x00966B97
		public static ULSEvent_ssx eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_OOM
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_OOM == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_OOM = new ULSEvent_ssx(117141567U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_OOM;
			}
		}

		// Token: 0x17008E43 RID: 36419
		// (get) Token: 0x0601B8B6 RID: 112822 RVA: 0x009689B4 File Offset: 0x00966BB4
		public static ULSEvent_ssx eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_NMA
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_NMA == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_NMA = new ULSEvent_ssx(117141568U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_NMA;
			}
		}

		// Token: 0x17008E44 RID: 36420
		// (get) Token: 0x0601B8B7 RID: 112823 RVA: 0x009689D1 File Offset: 0x00966BD1
		public static ULSEvent_ssx eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_NGA
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_NGA == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_NGA = new ULSEvent_ssx(117141569U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_NGA;
			}
		}

		// Token: 0x17008E45 RID: 36421
		// (get) Token: 0x0601B8B8 RID: 112824 RVA: 0x009689EE File Offset: 0x00966BEE
		public static ULSEvent_ssx eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_SNF
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_SNF == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_SNF = new ULSEvent_ssx(117141570U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_SNF;
			}
		}

		// Token: 0x17008E46 RID: 36422
		// (get) Token: 0x0601B8B9 RID: 112825 RVA: 0x00968A0B File Offset: 0x00966C0B
		public static ULSEvent_ssx eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_LAF
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_LAF == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_LAF = new ULSEvent_ssx(117141571U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_LAF;
			}
		}

		// Token: 0x17008E47 RID: 36423
		// (get) Token: 0x0601B8BA RID: 112826 RVA: 0x00968A28 File Offset: 0x00966C28
		public static ULSEvent_ssx eventWSS_Irm_Client_HrInitEncryptors_HrGuidListFromIL
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitEncryptors_HrGuidListFromIL == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitEncryptors_HrGuidListFromIL = new ULSEvent_ssx(117141572U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitEncryptors_HrGuidListFromIL;
			}
		}

		// Token: 0x17008E48 RID: 36424
		// (get) Token: 0x0601B8BB RID: 112827 RVA: 0x00968A45 File Offset: 0x00966C45
		public static ULSEvent_x eventWSS_Irm_Client_HrInit_HrInitPublishingUser
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInit_HrInitPublishingUser == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInit_HrInitPublishingUser = new ULSEvent_x(117141573U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInit_HrInitPublishingUser;
			}
		}

		// Token: 0x17008E49 RID: 36425
		// (get) Token: 0x0601B8BC RID: 112828 RVA: 0x00968A62 File Offset: 0x00966C62
		public static ULSEvent_x eventWSS_Irm_Client_HrInit_HrInitServiceLoc
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInit_HrInitServiceLoc == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInit_HrInitServiceLoc = new ULSEvent_x(117141574U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInit_HrInitServiceLoc;
			}
		}

		// Token: 0x17008E4A RID: 36426
		// (get) Token: 0x0601B8BD RID: 112829 RVA: 0x00968A7F File Offset: 0x00966C7F
		public static ULSEvent_x eventWSS_Irm_Client_HrInit_HrInitILTemplate
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInit_HrInitILTemplate == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInit_HrInitILTemplate = new ULSEvent_x(117141575U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInit_HrInitILTemplate;
			}
		}

		// Token: 0x17008E4B RID: 36427
		// (get) Token: 0x0601B8BE RID: 112830 RVA: 0x00968A9C File Offset: 0x00966C9C
		public static ULSEvent_x eventWSS_Irm_Client_HrInit_RetryFail
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInit_RetryFail == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInit_RetryFail = new ULSEvent_x(117141576U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInit_RetryFail;
			}
		}

		// Token: 0x17008E4C RID: 36428
		// (get) Token: 0x0601B8BF RID: 112831 RVA: 0x00968AB9 File Offset: 0x00966CB9
		public static ULSEvent_ eventWSS_Irm_Client_SetRequestingUser_UserEmailIsEmpty
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_SetRequestingUser_UserEmailIsEmpty == null)
				{
					ULSEvent._eventWSS_Irm_Client_SetRequestingUser_UserEmailIsEmpty = new ULSEvent_(117141577U);
				}
				return ULSEvent._eventWSS_Irm_Client_SetRequestingUser_UserEmailIsEmpty;
			}
		}

		// Token: 0x17008E4D RID: 36429
		// (get) Token: 0x0601B8C0 RID: 112832 RVA: 0x00968AD6 File Offset: 0x00966CD6
		public static ULSEvent_ssss eventWSSNotEnoughPermission
		{
			get
			{
				if (ULSEvent._eventWSSNotEnoughPermission == null)
				{
					ULSEvent._eventWSSNotEnoughPermission = new ULSEvent_ssss(117141578U);
				}
				return ULSEvent._eventWSSNotEnoughPermission;
			}
		}

		// Token: 0x17008E4E RID: 36430
		// (get) Token: 0x0601B8C1 RID: 112833 RVA: 0x00968AF3 File Offset: 0x00966CF3
		public static ULSEvent_s eventULS5215
		{
			get
			{
				if (ULSEvent._eventULS5215 == null)
				{
					ULSEvent._eventULS5215 = new ULSEvent_s(117141579U);
				}
				return ULSEvent._eventULS5215;
			}
		}

		// Token: 0x17008E4F RID: 36431
		// (get) Token: 0x0601B8C2 RID: 112834 RVA: 0x00968B10 File Offset: 0x00966D10
		public static ULSEvent_s eventULS5218
		{
			get
			{
				if (ULSEvent._eventULS5218 == null)
				{
					ULSEvent._eventULS5218 = new ULSEvent_s(117141580U);
				}
				return ULSEvent._eventULS5218;
			}
		}

		// Token: 0x17008E50 RID: 36432
		// (get) Token: 0x0601B8C3 RID: 112835 RVA: 0x00968B2D File Offset: 0x00966D2D
		public static ULSEvent_s eventULS5219
		{
			get
			{
				if (ULSEvent._eventULS5219 == null)
				{
					ULSEvent._eventULS5219 = new ULSEvent_s(117141581U);
				}
				return ULSEvent._eventULS5219;
			}
		}

		// Token: 0x17008E51 RID: 36433
		// (get) Token: 0x0601B8C4 RID: 112836 RVA: 0x00968B4A File Offset: 0x00966D4A
		public static ULSEvent_s eventULS5220
		{
			get
			{
				if (ULSEvent._eventULS5220 == null)
				{
					ULSEvent._eventULS5220 = new ULSEvent_s(117141582U);
				}
				return ULSEvent._eventULS5220;
			}
		}

		// Token: 0x17008E52 RID: 36434
		// (get) Token: 0x0601B8C5 RID: 112837 RVA: 0x00968B67 File Offset: 0x00966D67
		public static ULSEvent_s eventULS5399
		{
			get
			{
				if (ULSEvent._eventULS5399 == null)
				{
					ULSEvent._eventULS5399 = new ULSEvent_s(117141583U);
				}
				return ULSEvent._eventULS5399;
			}
		}

		// Token: 0x17008E53 RID: 36435
		// (get) Token: 0x0601B8C6 RID: 112838 RVA: 0x00968B84 File Offset: 0x00966D84
		public static ULSEvent_s eventULS5428
		{
			get
			{
				if (ULSEvent._eventULS5428 == null)
				{
					ULSEvent._eventULS5428 = new ULSEvent_s(117141584U);
				}
				return ULSEvent._eventULS5428;
			}
		}

		// Token: 0x17008E54 RID: 36436
		// (get) Token: 0x0601B8C7 RID: 112839 RVA: 0x00968BA1 File Offset: 0x00966DA1
		public static ULSEvent_s eventULS5435
		{
			get
			{
				if (ULSEvent._eventULS5435 == null)
				{
					ULSEvent._eventULS5435 = new ULSEvent_s(117141585U);
				}
				return ULSEvent._eventULS5435;
			}
		}

		// Token: 0x17008E55 RID: 36437
		// (get) Token: 0x0601B8C8 RID: 112840 RVA: 0x00968BBE File Offset: 0x00966DBE
		public static ULSEvent_s eventULS5446
		{
			get
			{
				if (ULSEvent._eventULS5446 == null)
				{
					ULSEvent._eventULS5446 = new ULSEvent_s(117141586U);
				}
				return ULSEvent._eventULS5446;
			}
		}

		// Token: 0x17008E56 RID: 36438
		// (get) Token: 0x0601B8C9 RID: 112841 RVA: 0x00968BDB File Offset: 0x00966DDB
		public static ULSEvent_s eventULS5447
		{
			get
			{
				if (ULSEvent._eventULS5447 == null)
				{
					ULSEvent._eventULS5447 = new ULSEvent_s(117141587U);
				}
				return ULSEvent._eventULS5447;
			}
		}

		// Token: 0x17008E57 RID: 36439
		// (get) Token: 0x0601B8CA RID: 112842 RVA: 0x00968BF8 File Offset: 0x00966DF8
		public static ULSEvent_s eventULS5448
		{
			get
			{
				if (ULSEvent._eventULS5448 == null)
				{
					ULSEvent._eventULS5448 = new ULSEvent_s(117141588U);
				}
				return ULSEvent._eventULS5448;
			}
		}

		// Token: 0x17008E58 RID: 36440
		// (get) Token: 0x0601B8CB RID: 112843 RVA: 0x00968C15 File Offset: 0x00966E15
		public static ULSEvent_s eventULS5449
		{
			get
			{
				if (ULSEvent._eventULS5449 == null)
				{
					ULSEvent._eventULS5449 = new ULSEvent_s(117141589U);
				}
				return ULSEvent._eventULS5449;
			}
		}

		// Token: 0x17008E59 RID: 36441
		// (get) Token: 0x0601B8CC RID: 112844 RVA: 0x00968C32 File Offset: 0x00966E32
		public static ULSEvent_s eventULS5450
		{
			get
			{
				if (ULSEvent._eventULS5450 == null)
				{
					ULSEvent._eventULS5450 = new ULSEvent_s(117141590U);
				}
				return ULSEvent._eventULS5450;
			}
		}

		// Token: 0x17008E5A RID: 36442
		// (get) Token: 0x0601B8CD RID: 112845 RVA: 0x00968C4F File Offset: 0x00966E4F
		public static ULSEvent_s eventULS5451
		{
			get
			{
				if (ULSEvent._eventULS5451 == null)
				{
					ULSEvent._eventULS5451 = new ULSEvent_s(117141591U);
				}
				return ULSEvent._eventULS5451;
			}
		}

		// Token: 0x17008E5B RID: 36443
		// (get) Token: 0x0601B8CE RID: 112846 RVA: 0x00968C6C File Offset: 0x00966E6C
		public static ULSEvent_s eventULS5452
		{
			get
			{
				if (ULSEvent._eventULS5452 == null)
				{
					ULSEvent._eventULS5452 = new ULSEvent_s(117141592U);
				}
				return ULSEvent._eventULS5452;
			}
		}

		// Token: 0x17008E5C RID: 36444
		// (get) Token: 0x0601B8CF RID: 112847 RVA: 0x00968C89 File Offset: 0x00966E89
		public static ULSEvent_s eventULS5453
		{
			get
			{
				if (ULSEvent._eventULS5453 == null)
				{
					ULSEvent._eventULS5453 = new ULSEvent_s(117141593U);
				}
				return ULSEvent._eventULS5453;
			}
		}

		// Token: 0x17008E5D RID: 36445
		// (get) Token: 0x0601B8D0 RID: 112848 RVA: 0x00968CA6 File Offset: 0x00966EA6
		public static ULSEvent_s eventULS5474
		{
			get
			{
				if (ULSEvent._eventULS5474 == null)
				{
					ULSEvent._eventULS5474 = new ULSEvent_s(117141594U);
				}
				return ULSEvent._eventULS5474;
			}
		}

		// Token: 0x17008E5E RID: 36446
		// (get) Token: 0x0601B8D1 RID: 112849 RVA: 0x00968CC3 File Offset: 0x00966EC3
		public static ULSEvent_s eventULS5475
		{
			get
			{
				if (ULSEvent._eventULS5475 == null)
				{
					ULSEvent._eventULS5475 = new ULSEvent_s(117141595U);
				}
				return ULSEvent._eventULS5475;
			}
		}

		// Token: 0x17008E5F RID: 36447
		// (get) Token: 0x0601B8D2 RID: 112850 RVA: 0x00968CE0 File Offset: 0x00966EE0
		public static ULSEvent_s eventULS5476
		{
			get
			{
				if (ULSEvent._eventULS5476 == null)
				{
					ULSEvent._eventULS5476 = new ULSEvent_s(117141596U);
				}
				return ULSEvent._eventULS5476;
			}
		}

		// Token: 0x17008E60 RID: 36448
		// (get) Token: 0x0601B8D3 RID: 112851 RVA: 0x00968CFD File Offset: 0x00966EFD
		public static ULSEvent_s eventULS5477
		{
			get
			{
				if (ULSEvent._eventULS5477 == null)
				{
					ULSEvent._eventULS5477 = new ULSEvent_s(117141597U);
				}
				return ULSEvent._eventULS5477;
			}
		}

		// Token: 0x17008E61 RID: 36449
		// (get) Token: 0x0601B8D4 RID: 112852 RVA: 0x00968D1A File Offset: 0x00966F1A
		public static ULSEvent_s eventULS5478
		{
			get
			{
				if (ULSEvent._eventULS5478 == null)
				{
					ULSEvent._eventULS5478 = new ULSEvent_s(117141598U);
				}
				return ULSEvent._eventULS5478;
			}
		}

		// Token: 0x17008E62 RID: 36450
		// (get) Token: 0x0601B8D5 RID: 112853 RVA: 0x00968D37 File Offset: 0x00966F37
		public static ULSEvent_s eventULS5479
		{
			get
			{
				if (ULSEvent._eventULS5479 == null)
				{
					ULSEvent._eventULS5479 = new ULSEvent_s(117141599U);
				}
				return ULSEvent._eventULS5479;
			}
		}

		// Token: 0x17008E63 RID: 36451
		// (get) Token: 0x0601B8D6 RID: 112854 RVA: 0x00968D54 File Offset: 0x00966F54
		public static ULSEvent_s eventULS5480
		{
			get
			{
				if (ULSEvent._eventULS5480 == null)
				{
					ULSEvent._eventULS5480 = new ULSEvent_s(117141600U);
				}
				return ULSEvent._eventULS5480;
			}
		}

		// Token: 0x17008E64 RID: 36452
		// (get) Token: 0x0601B8D7 RID: 112855 RVA: 0x00968D71 File Offset: 0x00966F71
		public static ULSEvent_s eventULS5481
		{
			get
			{
				if (ULSEvent._eventULS5481 == null)
				{
					ULSEvent._eventULS5481 = new ULSEvent_s(117141601U);
				}
				return ULSEvent._eventULS5481;
			}
		}

		// Token: 0x17008E65 RID: 36453
		// (get) Token: 0x0601B8D8 RID: 112856 RVA: 0x00968D8E File Offset: 0x00966F8E
		public static ULSEvent_s eventULS5499
		{
			get
			{
				if (ULSEvent._eventULS5499 == null)
				{
					ULSEvent._eventULS5499 = new ULSEvent_s(117141602U);
				}
				return ULSEvent._eventULS5499;
			}
		}

		// Token: 0x17008E66 RID: 36454
		// (get) Token: 0x0601B8D9 RID: 112857 RVA: 0x00968DAB File Offset: 0x00966FAB
		public static ULSEvent_s eventULS5501
		{
			get
			{
				if (ULSEvent._eventULS5501 == null)
				{
					ULSEvent._eventULS5501 = new ULSEvent_s(117141603U);
				}
				return ULSEvent._eventULS5501;
			}
		}

		// Token: 0x17008E67 RID: 36455
		// (get) Token: 0x0601B8DA RID: 112858 RVA: 0x00968DC8 File Offset: 0x00966FC8
		public static ULSEvent_s eventULS5502
		{
			get
			{
				if (ULSEvent._eventULS5502 == null)
				{
					ULSEvent._eventULS5502 = new ULSEvent_s(117141604U);
				}
				return ULSEvent._eventULS5502;
			}
		}

		// Token: 0x17008E68 RID: 36456
		// (get) Token: 0x0601B8DB RID: 112859 RVA: 0x00968DE5 File Offset: 0x00966FE5
		public static ULSEvent_s eventULS5503
		{
			get
			{
				if (ULSEvent._eventULS5503 == null)
				{
					ULSEvent._eventULS5503 = new ULSEvent_s(117141605U);
				}
				return ULSEvent._eventULS5503;
			}
		}

		// Token: 0x17008E69 RID: 36457
		// (get) Token: 0x0601B8DC RID: 112860 RVA: 0x00968E02 File Offset: 0x00967002
		public static ULSEvent_s eventULS5504
		{
			get
			{
				if (ULSEvent._eventULS5504 == null)
				{
					ULSEvent._eventULS5504 = new ULSEvent_s(117141606U);
				}
				return ULSEvent._eventULS5504;
			}
		}

		// Token: 0x17008E6A RID: 36458
		// (get) Token: 0x0601B8DD RID: 112861 RVA: 0x00968E1F File Offset: 0x0096701F
		public static ULSEvent_s eventULS5505
		{
			get
			{
				if (ULSEvent._eventULS5505 == null)
				{
					ULSEvent._eventULS5505 = new ULSEvent_s(117141607U);
				}
				return ULSEvent._eventULS5505;
			}
		}

		// Token: 0x17008E6B RID: 36459
		// (get) Token: 0x0601B8DE RID: 112862 RVA: 0x00968E3C File Offset: 0x0096703C
		public static ULSEvent_s eventULS5506
		{
			get
			{
				if (ULSEvent._eventULS5506 == null)
				{
					ULSEvent._eventULS5506 = new ULSEvent_s(117141608U);
				}
				return ULSEvent._eventULS5506;
			}
		}

		// Token: 0x17008E6C RID: 36460
		// (get) Token: 0x0601B8DF RID: 112863 RVA: 0x00968E59 File Offset: 0x00967059
		public static ULSEvent_s eventULS5508
		{
			get
			{
				if (ULSEvent._eventULS5508 == null)
				{
					ULSEvent._eventULS5508 = new ULSEvent_s(117141609U);
				}
				return ULSEvent._eventULS5508;
			}
		}

		// Token: 0x17008E6D RID: 36461
		// (get) Token: 0x0601B8E0 RID: 112864 RVA: 0x00968E76 File Offset: 0x00967076
		public static ULSEvent_s eventULS5509
		{
			get
			{
				if (ULSEvent._eventULS5509 == null)
				{
					ULSEvent._eventULS5509 = new ULSEvent_s(117141610U);
				}
				return ULSEvent._eventULS5509;
			}
		}

		// Token: 0x17008E6E RID: 36462
		// (get) Token: 0x0601B8E1 RID: 112865 RVA: 0x00968E93 File Offset: 0x00967093
		public static ULSEvent_s eventULS5512
		{
			get
			{
				if (ULSEvent._eventULS5512 == null)
				{
					ULSEvent._eventULS5512 = new ULSEvent_s(117141611U);
				}
				return ULSEvent._eventULS5512;
			}
		}

		// Token: 0x17008E6F RID: 36463
		// (get) Token: 0x0601B8E2 RID: 112866 RVA: 0x00968EB0 File Offset: 0x009670B0
		public static ULSEvent_s eventULS5513
		{
			get
			{
				if (ULSEvent._eventULS5513 == null)
				{
					ULSEvent._eventULS5513 = new ULSEvent_s(117141612U);
				}
				return ULSEvent._eventULS5513;
			}
		}

		// Token: 0x17008E70 RID: 36464
		// (get) Token: 0x0601B8E3 RID: 112867 RVA: 0x00968ECD File Offset: 0x009670CD
		public static ULSEvent_s eventULS5514
		{
			get
			{
				if (ULSEvent._eventULS5514 == null)
				{
					ULSEvent._eventULS5514 = new ULSEvent_s(117141613U);
				}
				return ULSEvent._eventULS5514;
			}
		}

		// Token: 0x17008E71 RID: 36465
		// (get) Token: 0x0601B8E4 RID: 112868 RVA: 0x00968EEA File Offset: 0x009670EA
		public static ULSEvent_s eventULS5515
		{
			get
			{
				if (ULSEvent._eventULS5515 == null)
				{
					ULSEvent._eventULS5515 = new ULSEvent_s(117141614U);
				}
				return ULSEvent._eventULS5515;
			}
		}

		// Token: 0x17008E72 RID: 36466
		// (get) Token: 0x0601B8E5 RID: 112869 RVA: 0x00968F07 File Offset: 0x00967107
		public static ULSEvent_is eventULS5586
		{
			get
			{
				if (ULSEvent._eventULS5586 == null)
				{
					ULSEvent._eventULS5586 = new ULSEvent_is(117141615U);
				}
				return ULSEvent._eventULS5586;
			}
		}

		// Token: 0x17008E73 RID: 36467
		// (get) Token: 0x0601B8E6 RID: 112870 RVA: 0x00968F24 File Offset: 0x00967124
		public static ULSEvent_s eventULS5588
		{
			get
			{
				if (ULSEvent._eventULS5588 == null)
				{
					ULSEvent._eventULS5588 = new ULSEvent_s(117141616U);
				}
				return ULSEvent._eventULS5588;
			}
		}

		// Token: 0x17008E74 RID: 36468
		// (get) Token: 0x0601B8E7 RID: 112871 RVA: 0x00968F41 File Offset: 0x00967141
		public static ULSEvent_s eventULS5589
		{
			get
			{
				if (ULSEvent._eventULS5589 == null)
				{
					ULSEvent._eventULS5589 = new ULSEvent_s(117141617U);
				}
				return ULSEvent._eventULS5589;
			}
		}

		// Token: 0x17008E75 RID: 36469
		// (get) Token: 0x0601B8E8 RID: 112872 RVA: 0x00968F5E File Offset: 0x0096715E
		public static ULSEvent_ss eventULS5592
		{
			get
			{
				if (ULSEvent._eventULS5592 == null)
				{
					ULSEvent._eventULS5592 = new ULSEvent_ss(117141618U);
				}
				return ULSEvent._eventULS5592;
			}
		}

		// Token: 0x17008E76 RID: 36470
		// (get) Token: 0x0601B8E9 RID: 112873 RVA: 0x00968F7B File Offset: 0x0096717B
		public static ULSEvent_s eventULS5617
		{
			get
			{
				if (ULSEvent._eventULS5617 == null)
				{
					ULSEvent._eventULS5617 = new ULSEvent_s(117141619U);
				}
				return ULSEvent._eventULS5617;
			}
		}

		// Token: 0x17008E77 RID: 36471
		// (get) Token: 0x0601B8EA RID: 112874 RVA: 0x00968F98 File Offset: 0x00967198
		public static ULSEvent_s eventULS5629
		{
			get
			{
				if (ULSEvent._eventULS5629 == null)
				{
					ULSEvent._eventULS5629 = new ULSEvent_s(117141620U);
				}
				return ULSEvent._eventULS5629;
			}
		}

		// Token: 0x17008E78 RID: 36472
		// (get) Token: 0x0601B8EB RID: 112875 RVA: 0x00968FB5 File Offset: 0x009671B5
		public static ULSEvent_s eventULS5635
		{
			get
			{
				if (ULSEvent._eventULS5635 == null)
				{
					ULSEvent._eventULS5635 = new ULSEvent_s(117141621U);
				}
				return ULSEvent._eventULS5635;
			}
		}

		// Token: 0x17008E79 RID: 36473
		// (get) Token: 0x0601B8EC RID: 112876 RVA: 0x00968FD2 File Offset: 0x009671D2
		public static ULSEvent_s eventULS5636
		{
			get
			{
				if (ULSEvent._eventULS5636 == null)
				{
					ULSEvent._eventULS5636 = new ULSEvent_s(117141622U);
				}
				return ULSEvent._eventULS5636;
			}
		}

		// Token: 0x17008E7A RID: 36474
		// (get) Token: 0x0601B8ED RID: 112877 RVA: 0x00968FEF File Offset: 0x009671EF
		public static ULSEvent_is eventULS5644
		{
			get
			{
				if (ULSEvent._eventULS5644 == null)
				{
					ULSEvent._eventULS5644 = new ULSEvent_is(117141623U);
				}
				return ULSEvent._eventULS5644;
			}
		}

		// Token: 0x17008E7B RID: 36475
		// (get) Token: 0x0601B8EE RID: 112878 RVA: 0x0096900C File Offset: 0x0096720C
		public static ULSEvent_is eventULS5645
		{
			get
			{
				if (ULSEvent._eventULS5645 == null)
				{
					ULSEvent._eventULS5645 = new ULSEvent_is(117141624U);
				}
				return ULSEvent._eventULS5645;
			}
		}

		// Token: 0x17008E7C RID: 36476
		// (get) Token: 0x0601B8EF RID: 112879 RVA: 0x00969029 File Offset: 0x00967229
		public static ULSEvent_s eventULS5711
		{
			get
			{
				if (ULSEvent._eventULS5711 == null)
				{
					ULSEvent._eventULS5711 = new ULSEvent_s(117141625U);
				}
				return ULSEvent._eventULS5711;
			}
		}

		// Token: 0x17008E7D RID: 36477
		// (get) Token: 0x0601B8F0 RID: 112880 RVA: 0x00969046 File Offset: 0x00967246
		public static ULSEvent_s eventULS5712
		{
			get
			{
				if (ULSEvent._eventULS5712 == null)
				{
					ULSEvent._eventULS5712 = new ULSEvent_s(117141626U);
				}
				return ULSEvent._eventULS5712;
			}
		}

		// Token: 0x17008E7E RID: 36478
		// (get) Token: 0x0601B8F1 RID: 112881 RVA: 0x00969063 File Offset: 0x00967263
		public static ULSEvent_s eventULS5719
		{
			get
			{
				if (ULSEvent._eventULS5719 == null)
				{
					ULSEvent._eventULS5719 = new ULSEvent_s(117141627U);
				}
				return ULSEvent._eventULS5719;
			}
		}

		// Token: 0x17008E7F RID: 36479
		// (get) Token: 0x0601B8F2 RID: 112882 RVA: 0x00969080 File Offset: 0x00967280
		public static ULSEvent_sss eventWSSDuplicateUniqueIndex
		{
			get
			{
				if (ULSEvent._eventWSSDuplicateUniqueIndex == null)
				{
					ULSEvent._eventWSSDuplicateUniqueIndex = new ULSEvent_sss(117141628U);
				}
				return ULSEvent._eventWSSDuplicateUniqueIndex;
			}
		}

		// Token: 0x17008E80 RID: 36480
		// (get) Token: 0x0601B8F3 RID: 112883 RVA: 0x0096909D File Offset: 0x0096729D
		public static ULSEvent_sss eventWSSPrimaryKeyViolation
		{
			get
			{
				if (ULSEvent._eventWSSPrimaryKeyViolation == null)
				{
					ULSEvent._eventWSSPrimaryKeyViolation = new ULSEvent_sss(117141629U);
				}
				return ULSEvent._eventWSSPrimaryKeyViolation;
			}
		}

		// Token: 0x17008E81 RID: 36481
		// (get) Token: 0x0601B8F4 RID: 112884 RVA: 0x009690BA File Offset: 0x009672BA
		public static ULSEvent_s eventULS5764
		{
			get
			{
				if (ULSEvent._eventULS5764 == null)
				{
					ULSEvent._eventULS5764 = new ULSEvent_s(117141630U);
				}
				return ULSEvent._eventULS5764;
			}
		}

		// Token: 0x17008E82 RID: 36482
		// (get) Token: 0x0601B8F5 RID: 112885 RVA: 0x009690D7 File Offset: 0x009672D7
		public static ULSEvent_s eventULS5765
		{
			get
			{
				if (ULSEvent._eventULS5765 == null)
				{
					ULSEvent._eventULS5765 = new ULSEvent_s(117141631U);
				}
				return ULSEvent._eventULS5765;
			}
		}

		// Token: 0x17008E83 RID: 36483
		// (get) Token: 0x0601B8F6 RID: 112886 RVA: 0x009690F4 File Offset: 0x009672F4
		public static ULSEvent_s eventULS5766
		{
			get
			{
				if (ULSEvent._eventULS5766 == null)
				{
					ULSEvent._eventULS5766 = new ULSEvent_s(117141632U);
				}
				return ULSEvent._eventULS5766;
			}
		}

		// Token: 0x17008E84 RID: 36484
		// (get) Token: 0x0601B8F7 RID: 112887 RVA: 0x00969111 File Offset: 0x00967311
		public static ULSEvent_s eventULS5767
		{
			get
			{
				if (ULSEvent._eventULS5767 == null)
				{
					ULSEvent._eventULS5767 = new ULSEvent_s(117141633U);
				}
				return ULSEvent._eventULS5767;
			}
		}

		// Token: 0x17008E85 RID: 36485
		// (get) Token: 0x0601B8F8 RID: 112888 RVA: 0x0096912E File Offset: 0x0096732E
		public static ULSEvent_ss eventULS5770
		{
			get
			{
				if (ULSEvent._eventULS5770 == null)
				{
					ULSEvent._eventULS5770 = new ULSEvent_ss(117141634U);
				}
				return ULSEvent._eventULS5770;
			}
		}

		// Token: 0x17008E86 RID: 36486
		// (get) Token: 0x0601B8F9 RID: 112889 RVA: 0x0096914B File Offset: 0x0096734B
		public static ULSEvent_sssx eventWSS_Irm_Client_HrInitSignedIL_IpcCreateLicenseFromScratch
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_IpcCreateLicenseFromScratch == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_IpcCreateLicenseFromScratch = new ULSEvent_sssx(117141635U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_IpcCreateLicenseFromScratch;
			}
		}

		// Token: 0x17008E87 RID: 36487
		// (get) Token: 0x0601B8FA RID: 112890 RVA: 0x00969168 File Offset: 0x00967368
		public static ULSEvent_ssx eventWSS_Irm_Client_HrInitEULCert_IpcCreateLicense
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitEULCert_IpcCreateLicense == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitEULCert_IpcCreateLicense = new ULSEvent_ssx(117141636U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitEULCert_IpcCreateLicense;
			}
		}

		// Token: 0x17008E88 RID: 36488
		// (get) Token: 0x0601B8FB RID: 112891 RVA: 0x00969185 File Offset: 0x00967385
		public static ULSEvent_ssx eventWSS_Irm_Client_HrInitEULCert_IpcSerializeLicense
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitEULCert_IpcSerializeLicense == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitEULCert_IpcSerializeLicense = new ULSEvent_ssx(117141637U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitEULCert_IpcSerializeLicense;
			}
		}

		// Token: 0x17008E89 RID: 36489
		// (get) Token: 0x0601B8FC RID: 112892 RVA: 0x009691A2 File Offset: 0x009673A2
		public static ULSEvent_ssx eventWSS_Irm_Client_HrInitEncryptors_IpcGetKey
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitEncryptors_IpcGetKey == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitEncryptors_IpcGetKey = new ULSEvent_ssx(117141638U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitEncryptors_IpcGetKey;
			}
		}

		// Token: 0x17008E8A RID: 36490
		// (get) Token: 0x0601B8FD RID: 112893 RVA: 0x009691BF File Offset: 0x009673BF
		public static ULSEvent_x eventWSS_Irm_Client_HrGuidListFromIL_IpcGetLicenseProperty
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrGuidListFromIL_IpcGetLicenseProperty == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrGuidListFromIL_IpcGetLicenseProperty = new ULSEvent_x(117141639U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrGuidListFromIL_IpcGetLicenseProperty;
			}
		}

		// Token: 0x17008E8B RID: 36491
		// (get) Token: 0x0601B8FE RID: 112894 RVA: 0x009691DC File Offset: 0x009673DC
		public static ULSEvent_ eventWSS_Irm_Client_HrIpcAddRight_EmptyUserEmail
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrIpcAddRight_EmptyUserEmail == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrIpcAddRight_EmptyUserEmail = new ULSEvent_(117141640U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrIpcAddRight_EmptyUserEmail;
			}
		}

		// Token: 0x17008E8C RID: 36492
		// (get) Token: 0x0601B8FF RID: 112895 RVA: 0x009691F9 File Offset: 0x009673F9
		public static ULSEvent_x eventWSS_Irm_Client_HrIpcAddRight_IpcGetLicenseProperty
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrIpcAddRight_IpcGetLicenseProperty == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrIpcAddRight_IpcGetLicenseProperty = new ULSEvent_x(117141641U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrIpcAddRight_IpcGetLicenseProperty;
			}
		}

		// Token: 0x17008E8D RID: 36493
		// (get) Token: 0x0601B900 RID: 112896 RVA: 0x00969216 File Offset: 0x00967416
		public static ULSEvent_x eventWSS_Irm_IpcClient_HrInit_Stop
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_IpcClient_HrInit_Stop == null)
				{
					ULSEvent._eventWSS_Irm_IpcClient_HrInit_Stop = new ULSEvent_x(117141642U);
				}
				return ULSEvent._eventWSS_Irm_IpcClient_HrInit_Stop;
			}
		}

		// Token: 0x17008E8E RID: 36494
		// (get) Token: 0x0601B901 RID: 112897 RVA: 0x00969233 File Offset: 0x00967433
		public static ULSEvent_x eventWSS_Irm_IpcClient_HrInitILTemplate_Stop
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_Stop == null)
				{
					ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_Stop = new ULSEvent_x(117141643U);
				}
				return ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_Stop;
			}
		}

		// Token: 0x17008E8F RID: 36495
		// (get) Token: 0x0601B902 RID: 112898 RVA: 0x00969250 File Offset: 0x00967450
		public static ULSEvent_x eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplateIssuerList
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplateIssuerList == null)
				{
					ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplateIssuerList = new ULSEvent_x(117141644U);
				}
				return ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplateIssuerList;
			}
		}

		// Token: 0x17008E90 RID: 36496
		// (get) Token: 0x0601B903 RID: 112899 RVA: 0x0096926D File Offset: 0x0096746D
		public static ULSEvent_x eventWSS_Irm_IpcClient_HrInitILTemplate_TemplateIssuerCount
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_TemplateIssuerCount == null)
				{
					ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_TemplateIssuerCount = new ULSEvent_x(117141645U);
				}
				return ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_TemplateIssuerCount;
			}
		}

		// Token: 0x17008E91 RID: 36497
		// (get) Token: 0x0601B904 RID: 112900 RVA: 0x0096928A File Offset: 0x0096748A
		public static ULSEvent_x eventWSS_Irm_IpcClient_HrInitILTemplate_CreateLicenseFromScratch
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_CreateLicenseFromScratch == null)
				{
					ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_CreateLicenseFromScratch = new ULSEvent_x(117141646U);
				}
				return ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_CreateLicenseFromScratch;
			}
		}

		// Token: 0x17008E92 RID: 36498
		// (get) Token: 0x0601B905 RID: 112901 RVA: 0x009692A7 File Offset: 0x009674A7
		public static ULSEvent_sx eventWSS_Irm_IpcClient_HrInitSignedIL_SetLicenseRefUrl
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_IpcClient_HrInitSignedIL_SetLicenseRefUrl == null)
				{
					ULSEvent._eventWSS_Irm_IpcClient_HrInitSignedIL_SetLicenseRefUrl = new ULSEvent_sx(117141647U);
				}
				return ULSEvent._eventWSS_Irm_IpcClient_HrInitSignedIL_SetLicenseRefUrl;
			}
		}

		// Token: 0x17008E93 RID: 36499
		// (get) Token: 0x0601B906 RID: 112902 RVA: 0x009692C4 File Offset: 0x009674C4
		public static ULSEvent_x eventWSS_Irm_IpcClient_HrInitEULCert_AddAdminRight
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_IpcClient_HrInitEULCert_AddAdminRight == null)
				{
					ULSEvent._eventWSS_Irm_IpcClient_HrInitEULCert_AddAdminRight = new ULSEvent_x(117141648U);
				}
				return ULSEvent._eventWSS_Irm_IpcClient_HrInitEULCert_AddAdminRight;
			}
		}

		// Token: 0x17008E94 RID: 36500
		// (get) Token: 0x0601B907 RID: 112903 RVA: 0x009692E1 File Offset: 0x009674E1
		public static ULSEvent_s eventWSS_Irm_IpcClient_HrInitILTemplate_RmsConnectionInfo
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_RmsConnectionInfo == null)
				{
					ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_RmsConnectionInfo = new ULSEvent_s(117141649U);
				}
				return ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_RmsConnectionInfo;
			}
		}

		// Token: 0x17008E95 RID: 36501
		// (get) Token: 0x0601B908 RID: 112904 RVA: 0x009692FE File Offset: 0x009674FE
		public static ULSEvent_x eventWSS_Irm_HrEncryptDecrypt_GetSubscriptionCertServerUrl
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrEncryptDecrypt_GetSubscriptionCertServerUrl == null)
				{
					ULSEvent._eventWSS_Irm_HrEncryptDecrypt_GetSubscriptionCertServerUrl = new ULSEvent_x(117141650U);
				}
				return ULSEvent._eventWSS_Irm_HrEncryptDecrypt_GetSubscriptionCertServerUrl;
			}
		}

		// Token: 0x17008E96 RID: 36502
		// (get) Token: 0x0601B909 RID: 112905 RVA: 0x0096931B File Offset: 0x0096751B
		public static ULSEvent_ eventWSS_Irm_HrEncryptDecrypt_SubscriptionCertServerUrlEmpty
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrEncryptDecrypt_SubscriptionCertServerUrlEmpty == null)
				{
					ULSEvent._eventWSS_Irm_HrEncryptDecrypt_SubscriptionCertServerUrlEmpty = new ULSEvent_(117141651U);
				}
				return ULSEvent._eventWSS_Irm_HrEncryptDecrypt_SubscriptionCertServerUrlEmpty;
			}
		}

		// Token: 0x17008E97 RID: 36503
		// (get) Token: 0x0601B90A RID: 112906 RVA: 0x00969338 File Offset: 0x00967538
		public static ULSEvent_s eventWSS_Irm_HrEncryptDecrypt_EnsureClientForSubscription
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrEncryptDecrypt_EnsureClientForSubscription == null)
				{
					ULSEvent._eventWSS_Irm_HrEncryptDecrypt_EnsureClientForSubscription = new ULSEvent_s(117141652U);
				}
				return ULSEvent._eventWSS_Irm_HrEncryptDecrypt_EnsureClientForSubscription;
			}
		}

		// Token: 0x17008E98 RID: 36504
		// (get) Token: 0x0601B90B RID: 112907 RVA: 0x00969355 File Offset: 0x00967555
		public static ULSEvent_ix eventWSS_Irm_HrEncryptDecrypt_EnsureClientFail
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrEncryptDecrypt_EnsureClientFail == null)
				{
					ULSEvent._eventWSS_Irm_HrEncryptDecrypt_EnsureClientFail = new ULSEvent_ix(117141653U);
				}
				return ULSEvent._eventWSS_Irm_HrEncryptDecrypt_EnsureClientFail;
			}
		}

		// Token: 0x17008E99 RID: 36505
		// (get) Token: 0x0601B90C RID: 112908 RVA: 0x00969372 File Offset: 0x00967572
		public static ULSEvent_ix eventWSS_Irm_HrEncryptDecrypt_IrmDocumentInitFail
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrEncryptDecrypt_IrmDocumentInitFail == null)
				{
					ULSEvent._eventWSS_Irm_HrEncryptDecrypt_IrmDocumentInitFail = new ULSEvent_ix(117141654U);
				}
				return ULSEvent._eventWSS_Irm_HrEncryptDecrypt_IrmDocumentInitFail;
			}
		}

		// Token: 0x17008E9A RID: 36506
		// (get) Token: 0x0601B90D RID: 112909 RVA: 0x0096938F File Offset: 0x0096758F
		public static ULSEvent_x eventWSS_Irm_Client_HrInit_HrInitIpcDll
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInit_HrInitIpcDll == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInit_HrInitIpcDll = new ULSEvent_x(117141655U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInit_HrInitIpcDll;
			}
		}

		// Token: 0x17008E9B RID: 36507
		// (get) Token: 0x0601B90E RID: 112910 RVA: 0x009693AC File Offset: 0x009675AC
		public static ULSEvent_x eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplateIssuerList_Online
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplateIssuerList_Online == null)
				{
					ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplateIssuerList_Online = new ULSEvent_x(117141656U);
				}
				return ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplateIssuerList_Online;
			}
		}

		// Token: 0x17008E9C RID: 36508
		// (get) Token: 0x0601B90F RID: 112911 RVA: 0x009693C9 File Offset: 0x009675C9
		public static ULSEvent_ eventWSS_Irm_IpcClient_HrInitILTemplate_SetCertificateContext
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_SetCertificateContext == null)
				{
					ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_SetCertificateContext = new ULSEvent_(117141657U);
				}
				return ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_SetCertificateContext;
			}
		}

		// Token: 0x17008E9D RID: 36509
		// (get) Token: 0x0601B910 RID: 112912 RVA: 0x009693E6 File Offset: 0x009675E6
		public static ULSEvent_ eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplatesNeedsOnlineAccess
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplatesNeedsOnlineAccess == null)
				{
					ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplatesNeedsOnlineAccess = new ULSEvent_(117141658U);
				}
				return ULSEvent._eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplatesNeedsOnlineAccess;
			}
		}

		// Token: 0x17008E9E RID: 36510
		// (get) Token: 0x0601B911 RID: 112913 RVA: 0x00969403 File Offset: 0x00967603
		public static ULSEvent_x eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertOpenStore_Fail
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertOpenStore_Fail == null)
				{
					ULSEvent._eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertOpenStore_Fail = new ULSEvent_x(117141659U);
				}
				return ULSEvent._eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertOpenStore_Fail;
			}
		}

		// Token: 0x17008E9F RID: 36511
		// (get) Token: 0x0601B912 RID: 112914 RVA: 0x00969420 File Offset: 0x00967620
		public static ULSEvent_sx eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertFindCertificateInStore_Fail
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertFindCertificateInStore_Fail == null)
				{
					ULSEvent._eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertFindCertificateInStore_Fail = new ULSEvent_sx(117141660U);
				}
				return ULSEvent._eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertFindCertificateInStore_Fail;
			}
		}

		// Token: 0x17008EA0 RID: 36512
		// (get) Token: 0x0601B913 RID: 112915 RVA: 0x0096943D File Offset: 0x0096763D
		public static ULSEvent_x eventWSS_Irm_IpcClient_HrInitClientAuthCert_Fail
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_IpcClient_HrInitClientAuthCert_Fail == null)
				{
					ULSEvent._eventWSS_Irm_IpcClient_HrInitClientAuthCert_Fail = new ULSEvent_x(117141661U);
				}
				return ULSEvent._eventWSS_Irm_IpcClient_HrInitClientAuthCert_Fail;
			}
		}

		// Token: 0x17008EA1 RID: 36513
		// (get) Token: 0x0601B914 RID: 112916 RVA: 0x0096945A File Offset: 0x0096765A
		public static ULSEvent_s eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertFindCertificateInStore_Success
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertFindCertificateInStore_Success == null)
				{
					ULSEvent._eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertFindCertificateInStore_Success = new ULSEvent_s(117141662U);
				}
				return ULSEvent._eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertFindCertificateInStore_Success;
			}
		}

		// Token: 0x17008EA2 RID: 36514
		// (get) Token: 0x0601B915 RID: 112917 RVA: 0x00969477 File Offset: 0x00967677
		public static ULSEvent_ss eventWSSCreateSiteFailed
		{
			get
			{
				if (ULSEvent._eventWSSCreateSiteFailed == null)
				{
					ULSEvent._eventWSSCreateSiteFailed = new ULSEvent_ss(117141663U);
				}
				return ULSEvent._eventWSSCreateSiteFailed;
			}
		}

		// Token: 0x17008EA3 RID: 36515
		// (get) Token: 0x0601B916 RID: 112918 RVA: 0x00969494 File Offset: 0x00967694
		public static ULSEvent_ss eventWSSCannotReadADObject
		{
			get
			{
				if (ULSEvent._eventWSSCannotReadADObject == null)
				{
					ULSEvent._eventWSSCannotReadADObject = new ULSEvent_ss(117141664U);
				}
				return ULSEvent._eventWSSCannotReadADObject;
			}
		}

		// Token: 0x17008EA4 RID: 36516
		// (get) Token: 0x0601B917 RID: 112919 RVA: 0x009694B1 File Offset: 0x009676B1
		public static ULSEvent_s eventULS6143
		{
			get
			{
				if (ULSEvent._eventULS6143 == null)
				{
					ULSEvent._eventULS6143 = new ULSEvent_s(117141665U);
				}
				return ULSEvent._eventULS6143;
			}
		}

		// Token: 0x17008EA5 RID: 36517
		// (get) Token: 0x0601B918 RID: 112920 RVA: 0x009694CE File Offset: 0x009676CE
		public static ULSEvent_s eventWSSCannotWriteConfigCache
		{
			get
			{
				if (ULSEvent._eventWSSCannotWriteConfigCache == null)
				{
					ULSEvent._eventWSSCannotWriteConfigCache = new ULSEvent_s(117141666U);
				}
				return ULSEvent._eventWSSCannotWriteConfigCache;
			}
		}

		// Token: 0x17008EA6 RID: 36518
		// (get) Token: 0x0601B919 RID: 112921 RVA: 0x009694EB File Offset: 0x009676EB
		public static ULSEvent_sss eventWSSAAMUpdateFailed
		{
			get
			{
				if (ULSEvent._eventWSSAAMUpdateFailed == null)
				{
					ULSEvent._eventWSSAAMUpdateFailed = new ULSEvent_sss(117141667U);
				}
				return ULSEvent._eventWSSAAMUpdateFailed;
			}
		}

		// Token: 0x17008EA7 RID: 36519
		// (get) Token: 0x0601B91A RID: 112922 RVA: 0x00969508 File Offset: 0x00967708
		public static ULSEvent_sss eventWSSJobExecutionFailed
		{
			get
			{
				if (ULSEvent._eventWSSJobExecutionFailed == null)
				{
					ULSEvent._eventWSSJobExecutionFailed = new ULSEvent_sss(117141668U);
				}
				return ULSEvent._eventWSSJobExecutionFailed;
			}
		}

		// Token: 0x17008EA8 RID: 36520
		// (get) Token: 0x0601B91B RID: 112923 RVA: 0x00969525 File Offset: 0x00967725
		public static ULSEvent_sssx eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SE
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SE == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SE = new ULSEvent_sssx(117141669U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SE;
			}
		}

		// Token: 0x17008EA9 RID: 36521
		// (get) Token: 0x0601B91C RID: 112924 RVA: 0x00969542 File Offset: 0x00967742
		public static ULSEvent_sssx eventWSS_Irm_Client_HrInitSignedIL2_DRMGetSignedIL_SE
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitSignedIL2_DRMGetSignedIL_SE == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitSignedIL2_DRMGetSignedIL_SE = new ULSEvent_sssx(117141670U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitSignedIL2_DRMGetSignedIL_SE;
			}
		}

		// Token: 0x17008EAA RID: 36522
		// (get) Token: 0x0601B91D RID: 112925 RVA: 0x0096955F File Offset: 0x0096775F
		public static ULSEvent_ss eventULS6463
		{
			get
			{
				if (ULSEvent._eventULS6463 == null)
				{
					ULSEvent._eventULS6463 = new ULSEvent_ss(117141671U);
				}
				return ULSEvent._eventULS6463;
			}
		}

		// Token: 0x17008EAB RID: 36523
		// (get) Token: 0x0601B91E RID: 112926 RVA: 0x0096957C File Offset: 0x0096777C
		public static ULSEvent_ss eventULS6464
		{
			get
			{
				if (ULSEvent._eventULS6464 == null)
				{
					ULSEvent._eventULS6464 = new ULSEvent_ss(117141672U);
				}
				return ULSEvent._eventULS6464;
			}
		}

		// Token: 0x17008EAC RID: 36524
		// (get) Token: 0x0601B91F RID: 112927 RVA: 0x00969599 File Offset: 0x00967799
		public static ULSEvent_s eventULS6465
		{
			get
			{
				if (ULSEvent._eventULS6465 == null)
				{
					ULSEvent._eventULS6465 = new ULSEvent_s(117141673U);
				}
				return ULSEvent._eventULS6465;
			}
		}

		// Token: 0x17008EAD RID: 36525
		// (get) Token: 0x0601B920 RID: 112928 RVA: 0x009695B6 File Offset: 0x009677B6
		public static ULSEvent_ eventULS6478
		{
			get
			{
				if (ULSEvent._eventULS6478 == null)
				{
					ULSEvent._eventULS6478 = new ULSEvent_(117141674U);
				}
				return ULSEvent._eventULS6478;
			}
		}

		// Token: 0x17008EAE RID: 36526
		// (get) Token: 0x0601B921 RID: 112929 RVA: 0x009695D3 File Offset: 0x009677D3
		public static ULSEvent_ssss eventWSSCannotWriteRegistry
		{
			get
			{
				if (ULSEvent._eventWSSCannotWriteRegistry == null)
				{
					ULSEvent._eventWSSCannotWriteRegistry = new ULSEvent_ssss(117141675U);
				}
				return ULSEvent._eventWSSCannotWriteRegistry;
			}
		}

		// Token: 0x17008EAF RID: 36527
		// (get) Token: 0x0601B922 RID: 112930 RVA: 0x009695F0 File Offset: 0x009677F0
		public static ULSEvent_ssss eventWSSCannotWriteFile
		{
			get
			{
				if (ULSEvent._eventWSSCannotWriteFile == null)
				{
					ULSEvent._eventWSSCannotWriteFile = new ULSEvent_ssss(117141676U);
				}
				return ULSEvent._eventWSSCannotWriteFile;
			}
		}

		// Token: 0x17008EB0 RID: 36528
		// (get) Token: 0x0601B923 RID: 112931 RVA: 0x0096960D File Offset: 0x0096780D
		public static ULSEvent_s eventWSSAppPoolUsingKerberos
		{
			get
			{
				if (ULSEvent._eventWSSAppPoolUsingKerberos == null)
				{
					ULSEvent._eventWSSAppPoolUsingKerberos = new ULSEvent_s(117141677U);
				}
				return ULSEvent._eventWSSAppPoolUsingKerberos;
			}
		}

		// Token: 0x17008EB1 RID: 36529
		// (get) Token: 0x0601B924 RID: 112932 RVA: 0x0096962A File Offset: 0x0096782A
		public static ULSEvent_s eventULS6592
		{
			get
			{
				if (ULSEvent._eventULS6592 == null)
				{
					ULSEvent._eventULS6592 = new ULSEvent_s(117141678U);
				}
				return ULSEvent._eventULS6592;
			}
		}

		// Token: 0x17008EB2 RID: 36530
		// (get) Token: 0x0601B925 RID: 112933 RVA: 0x00969647 File Offset: 0x00967847
		public static ULSEvent_s eventULS6593
		{
			get
			{
				if (ULSEvent._eventULS6593 == null)
				{
					ULSEvent._eventULS6593 = new ULSEvent_s(117141679U);
				}
				return ULSEvent._eventULS6593;
			}
		}

		// Token: 0x17008EB3 RID: 36531
		// (get) Token: 0x0601B926 RID: 112934 RVA: 0x00969664 File Offset: 0x00967864
		public static ULSEvent_s eventULS6594
		{
			get
			{
				if (ULSEvent._eventULS6594 == null)
				{
					ULSEvent._eventULS6594 = new ULSEvent_s(117141680U);
				}
				return ULSEvent._eventULS6594;
			}
		}

		// Token: 0x17008EB4 RID: 36532
		// (get) Token: 0x0601B927 RID: 112935 RVA: 0x00969681 File Offset: 0x00967881
		public static ULSEvent_s eventULS6595
		{
			get
			{
				if (ULSEvent._eventULS6595 == null)
				{
					ULSEvent._eventULS6595 = new ULSEvent_s(117141681U);
				}
				return ULSEvent._eventULS6595;
			}
		}

		// Token: 0x17008EB5 RID: 36533
		// (get) Token: 0x0601B928 RID: 112936 RVA: 0x0096969E File Offset: 0x0096789E
		public static ULSEvent_s eventULS6599
		{
			get
			{
				if (ULSEvent._eventULS6599 == null)
				{
					ULSEvent._eventULS6599 = new ULSEvent_s(117141682U);
				}
				return ULSEvent._eventULS6599;
			}
		}

		// Token: 0x17008EB6 RID: 36534
		// (get) Token: 0x0601B929 RID: 112937 RVA: 0x009696BB File Offset: 0x009678BB
		public static ULSEvent_ss eventULS6606
		{
			get
			{
				if (ULSEvent._eventULS6606 == null)
				{
					ULSEvent._eventULS6606 = new ULSEvent_ss(117141683U);
				}
				return ULSEvent._eventULS6606;
			}
		}

		// Token: 0x17008EB7 RID: 36535
		// (get) Token: 0x0601B92A RID: 112938 RVA: 0x009696D8 File Offset: 0x009678D8
		public static ULSEvent_ss eventULS6607
		{
			get
			{
				if (ULSEvent._eventULS6607 == null)
				{
					ULSEvent._eventULS6607 = new ULSEvent_ss(117141684U);
				}
				return ULSEvent._eventULS6607;
			}
		}

		// Token: 0x17008EB8 RID: 36536
		// (get) Token: 0x0601B92B RID: 112939 RVA: 0x009696F5 File Offset: 0x009678F5
		public static ULSEvent_ss eventULS6608
		{
			get
			{
				if (ULSEvent._eventULS6608 == null)
				{
					ULSEvent._eventULS6608 = new ULSEvent_ss(117141685U);
				}
				return ULSEvent._eventULS6608;
			}
		}

		// Token: 0x17008EB9 RID: 36537
		// (get) Token: 0x0601B92C RID: 112940 RVA: 0x00969712 File Offset: 0x00967912
		public static ULSEvent_ss eventULS6609
		{
			get
			{
				if (ULSEvent._eventULS6609 == null)
				{
					ULSEvent._eventULS6609 = new ULSEvent_ss(117141686U);
				}
				return ULSEvent._eventULS6609;
			}
		}

		// Token: 0x17008EBA RID: 36538
		// (get) Token: 0x0601B92D RID: 112941 RVA: 0x0096972F File Offset: 0x0096792F
		public static ULSEvent_s eventULS6610
		{
			get
			{
				if (ULSEvent._eventULS6610 == null)
				{
					ULSEvent._eventULS6610 = new ULSEvent_s(117141687U);
				}
				return ULSEvent._eventULS6610;
			}
		}

		// Token: 0x17008EBB RID: 36539
		// (get) Token: 0x0601B92E RID: 112942 RVA: 0x0096974C File Offset: 0x0096794C
		public static ULSEvent_s eventULS6614
		{
			get
			{
				if (ULSEvent._eventULS6614 == null)
				{
					ULSEvent._eventULS6614 = new ULSEvent_s(117141688U);
				}
				return ULSEvent._eventULS6614;
			}
		}

		// Token: 0x17008EBC RID: 36540
		// (get) Token: 0x0601B92F RID: 112943 RVA: 0x00969769 File Offset: 0x00967969
		public static ULSEvent_s eventULS6615
		{
			get
			{
				if (ULSEvent._eventULS6615 == null)
				{
					ULSEvent._eventULS6615 = new ULSEvent_s(117141689U);
				}
				return ULSEvent._eventULS6615;
			}
		}

		// Token: 0x17008EBD RID: 36541
		// (get) Token: 0x0601B930 RID: 112944 RVA: 0x00969786 File Offset: 0x00967986
		public static ULSEvent_s eventULS6616
		{
			get
			{
				if (ULSEvent._eventULS6616 == null)
				{
					ULSEvent._eventULS6616 = new ULSEvent_s(117141690U);
				}
				return ULSEvent._eventULS6616;
			}
		}

		// Token: 0x17008EBE RID: 36542
		// (get) Token: 0x0601B931 RID: 112945 RVA: 0x009697A3 File Offset: 0x009679A3
		public static ULSEvent_s eventULS6617
		{
			get
			{
				if (ULSEvent._eventULS6617 == null)
				{
					ULSEvent._eventULS6617 = new ULSEvent_s(117141691U);
				}
				return ULSEvent._eventULS6617;
			}
		}

		// Token: 0x17008EBF RID: 36543
		// (get) Token: 0x0601B932 RID: 112946 RVA: 0x009697C0 File Offset: 0x009679C0
		public static ULSEvent_s eventULS6620
		{
			get
			{
				if (ULSEvent._eventULS6620 == null)
				{
					ULSEvent._eventULS6620 = new ULSEvent_s(117141692U);
				}
				return ULSEvent._eventULS6620;
			}
		}

		// Token: 0x17008EC0 RID: 36544
		// (get) Token: 0x0601B933 RID: 112947 RVA: 0x009697DD File Offset: 0x009679DD
		public static ULSEvent_s eventULS6621
		{
			get
			{
				if (ULSEvent._eventULS6621 == null)
				{
					ULSEvent._eventULS6621 = new ULSEvent_s(117141693U);
				}
				return ULSEvent._eventULS6621;
			}
		}

		// Token: 0x17008EC1 RID: 36545
		// (get) Token: 0x0601B934 RID: 112948 RVA: 0x009697FA File Offset: 0x009679FA
		public static ULSEvent_s eventULS6622
		{
			get
			{
				if (ULSEvent._eventULS6622 == null)
				{
					ULSEvent._eventULS6622 = new ULSEvent_s(117141694U);
				}
				return ULSEvent._eventULS6622;
			}
		}

		// Token: 0x17008EC2 RID: 36546
		// (get) Token: 0x0601B935 RID: 112949 RVA: 0x00969817 File Offset: 0x00967A17
		public static ULSEvent_s eventULS6623
		{
			get
			{
				if (ULSEvent._eventULS6623 == null)
				{
					ULSEvent._eventULS6623 = new ULSEvent_s(117141695U);
				}
				return ULSEvent._eventULS6623;
			}
		}

		// Token: 0x17008EC3 RID: 36547
		// (get) Token: 0x0601B936 RID: 112950 RVA: 0x00969834 File Offset: 0x00967A34
		public static ULSEvent_s eventULS6624
		{
			get
			{
				if (ULSEvent._eventULS6624 == null)
				{
					ULSEvent._eventULS6624 = new ULSEvent_s(117141696U);
				}
				return ULSEvent._eventULS6624;
			}
		}

		// Token: 0x17008EC4 RID: 36548
		// (get) Token: 0x0601B937 RID: 112951 RVA: 0x00969851 File Offset: 0x00967A51
		public static ULSEvent_s eventULS6625
		{
			get
			{
				if (ULSEvent._eventULS6625 == null)
				{
					ULSEvent._eventULS6625 = new ULSEvent_s(117141697U);
				}
				return ULSEvent._eventULS6625;
			}
		}

		// Token: 0x17008EC5 RID: 36549
		// (get) Token: 0x0601B938 RID: 112952 RVA: 0x0096986E File Offset: 0x00967A6E
		public static ULSEvent_s eventULS6626
		{
			get
			{
				if (ULSEvent._eventULS6626 == null)
				{
					ULSEvent._eventULS6626 = new ULSEvent_s(117141698U);
				}
				return ULSEvent._eventULS6626;
			}
		}

		// Token: 0x17008EC6 RID: 36550
		// (get) Token: 0x0601B939 RID: 112953 RVA: 0x0096988B File Offset: 0x00967A8B
		public static ULSEvent_s eventULS6629
		{
			get
			{
				if (ULSEvent._eventULS6629 == null)
				{
					ULSEvent._eventULS6629 = new ULSEvent_s(117141699U);
				}
				return ULSEvent._eventULS6629;
			}
		}

		// Token: 0x17008EC7 RID: 36551
		// (get) Token: 0x0601B93A RID: 112954 RVA: 0x009698A8 File Offset: 0x00967AA8
		public static ULSEvent_ss eventULS6630
		{
			get
			{
				if (ULSEvent._eventULS6630 == null)
				{
					ULSEvent._eventULS6630 = new ULSEvent_ss(117141700U);
				}
				return ULSEvent._eventULS6630;
			}
		}

		// Token: 0x17008EC8 RID: 36552
		// (get) Token: 0x0601B93B RID: 112955 RVA: 0x009698C5 File Offset: 0x00967AC5
		public static ULSEvent_s eventULS6631
		{
			get
			{
				if (ULSEvent._eventULS6631 == null)
				{
					ULSEvent._eventULS6631 = new ULSEvent_s(117141701U);
				}
				return ULSEvent._eventULS6631;
			}
		}

		// Token: 0x17008EC9 RID: 36553
		// (get) Token: 0x0601B93C RID: 112956 RVA: 0x009698E2 File Offset: 0x00967AE2
		public static ULSEvent_s eventULS6633
		{
			get
			{
				if (ULSEvent._eventULS6633 == null)
				{
					ULSEvent._eventULS6633 = new ULSEvent_s(117141702U);
				}
				return ULSEvent._eventULS6633;
			}
		}

		// Token: 0x17008ECA RID: 36554
		// (get) Token: 0x0601B93D RID: 112957 RVA: 0x009698FF File Offset: 0x00967AFF
		public static ULSEvent_ss eventULS6634
		{
			get
			{
				if (ULSEvent._eventULS6634 == null)
				{
					ULSEvent._eventULS6634 = new ULSEvent_ss(117141703U);
				}
				return ULSEvent._eventULS6634;
			}
		}

		// Token: 0x17008ECB RID: 36555
		// (get) Token: 0x0601B93E RID: 112958 RVA: 0x0096991C File Offset: 0x00967B1C
		public static ULSEvent_s eventULS6635
		{
			get
			{
				if (ULSEvent._eventULS6635 == null)
				{
					ULSEvent._eventULS6635 = new ULSEvent_s(117141704U);
				}
				return ULSEvent._eventULS6635;
			}
		}

		// Token: 0x17008ECC RID: 36556
		// (get) Token: 0x0601B93F RID: 112959 RVA: 0x00969939 File Offset: 0x00967B39
		public static ULSEvent_s eventULS6636
		{
			get
			{
				if (ULSEvent._eventULS6636 == null)
				{
					ULSEvent._eventULS6636 = new ULSEvent_s(117141705U);
				}
				return ULSEvent._eventULS6636;
			}
		}

		// Token: 0x17008ECD RID: 36557
		// (get) Token: 0x0601B940 RID: 112960 RVA: 0x00969956 File Offset: 0x00967B56
		public static ULSEvent_s eventWSSEventManagerError
		{
			get
			{
				if (ULSEvent._eventWSSEventManagerError == null)
				{
					ULSEvent._eventWSSEventManagerError = new ULSEvent_s(117141706U);
				}
				return ULSEvent._eventWSSEventManagerError;
			}
		}

		// Token: 0x17008ECE RID: 36558
		// (get) Token: 0x0601B941 RID: 112961 RVA: 0x00969973 File Offset: 0x00967B73
		public static ULSEvent_ss eventULS6753
		{
			get
			{
				if (ULSEvent._eventULS6753 == null)
				{
					ULSEvent._eventULS6753 = new ULSEvent_ss(117141707U);
				}
				return ULSEvent._eventULS6753;
			}
		}

		// Token: 0x17008ECF RID: 36559
		// (get) Token: 0x0601B942 RID: 112962 RVA: 0x00969990 File Offset: 0x00967B90
		public static ULSEvent_ss eventULS6754
		{
			get
			{
				if (ULSEvent._eventULS6754 == null)
				{
					ULSEvent._eventULS6754 = new ULSEvent_ss(117141708U);
				}
				return ULSEvent._eventULS6754;
			}
		}

		// Token: 0x17008ED0 RID: 36560
		// (get) Token: 0x0601B943 RID: 112963 RVA: 0x009699AD File Offset: 0x00967BAD
		public static ULSEvent_ss eventULS6755
		{
			get
			{
				if (ULSEvent._eventULS6755 == null)
				{
					ULSEvent._eventULS6755 = new ULSEvent_ss(117141709U);
				}
				return ULSEvent._eventULS6755;
			}
		}

		// Token: 0x17008ED1 RID: 36561
		// (get) Token: 0x0601B944 RID: 112964 RVA: 0x009699CA File Offset: 0x00967BCA
		public static ULSEvent_ss eventULS6756
		{
			get
			{
				if (ULSEvent._eventULS6756 == null)
				{
					ULSEvent._eventULS6756 = new ULSEvent_ss(117141710U);
				}
				return ULSEvent._eventULS6756;
			}
		}

		// Token: 0x17008ED2 RID: 36562
		// (get) Token: 0x0601B945 RID: 112965 RVA: 0x009699E7 File Offset: 0x00967BE7
		public static ULSEvent_ss eventULS6757
		{
			get
			{
				if (ULSEvent._eventULS6757 == null)
				{
					ULSEvent._eventULS6757 = new ULSEvent_ss(117141711U);
				}
				return ULSEvent._eventULS6757;
			}
		}

		// Token: 0x17008ED3 RID: 36563
		// (get) Token: 0x0601B946 RID: 112966 RVA: 0x00969A04 File Offset: 0x00967C04
		public static ULSEvent_ss eventULS6758
		{
			get
			{
				if (ULSEvent._eventULS6758 == null)
				{
					ULSEvent._eventULS6758 = new ULSEvent_ss(117141712U);
				}
				return ULSEvent._eventULS6758;
			}
		}

		// Token: 0x17008ED4 RID: 36564
		// (get) Token: 0x0601B947 RID: 112967 RVA: 0x00969A21 File Offset: 0x00967C21
		public static ULSEvent_ss eventULS6759
		{
			get
			{
				if (ULSEvent._eventULS6759 == null)
				{
					ULSEvent._eventULS6759 = new ULSEvent_ss(117141713U);
				}
				return ULSEvent._eventULS6759;
			}
		}

		// Token: 0x17008ED5 RID: 36565
		// (get) Token: 0x0601B948 RID: 112968 RVA: 0x00969A3E File Offset: 0x00967C3E
		public static ULSEvent_s eventULS6768
		{
			get
			{
				if (ULSEvent._eventULS6768 == null)
				{
					ULSEvent._eventULS6768 = new ULSEvent_s(117141714U);
				}
				return ULSEvent._eventULS6768;
			}
		}

		// Token: 0x17008ED6 RID: 36566
		// (get) Token: 0x0601B949 RID: 112969 RVA: 0x00969A5B File Offset: 0x00967C5B
		public static ULSEvent_s eventULS6769
		{
			get
			{
				if (ULSEvent._eventULS6769 == null)
				{
					ULSEvent._eventULS6769 = new ULSEvent_s(117141715U);
				}
				return ULSEvent._eventULS6769;
			}
		}

		// Token: 0x17008ED7 RID: 36567
		// (get) Token: 0x0601B94A RID: 112970 RVA: 0x00969A78 File Offset: 0x00967C78
		public static ULSEvent_s eventULS6772
		{
			get
			{
				if (ULSEvent._eventULS6772 == null)
				{
					ULSEvent._eventULS6772 = new ULSEvent_s(117141716U);
				}
				return ULSEvent._eventULS6772;
			}
		}

		// Token: 0x17008ED8 RID: 36568
		// (get) Token: 0x0601B94B RID: 112971 RVA: 0x00969A95 File Offset: 0x00967C95
		public static ULSEvent_s eventWSS_EMail_Bad_Host
		{
			get
			{
				if (ULSEvent._eventWSS_EMail_Bad_Host == null)
				{
					ULSEvent._eventWSS_EMail_Bad_Host = new ULSEvent_s(117141717U);
				}
				return ULSEvent._eventWSS_EMail_Bad_Host;
			}
		}

		// Token: 0x17008ED9 RID: 36569
		// (get) Token: 0x0601B94C RID: 112972 RVA: 0x00969AB2 File Offset: 0x00967CB2
		public static ULSEvent_s eventWSS_EMail_Cannot_Connect
		{
			get
			{
				if (ULSEvent._eventWSS_EMail_Cannot_Connect == null)
				{
					ULSEvent._eventWSS_EMail_Cannot_Connect = new ULSEvent_s(117141718U);
				}
				return ULSEvent._eventWSS_EMail_Cannot_Connect;
			}
		}

		// Token: 0x17008EDA RID: 36570
		// (get) Token: 0x0601B94D RID: 112973 RVA: 0x00969ACF File Offset: 0x00967CCF
		public static ULSEvent_s eventWSS_EMail_SMTP_Error
		{
			get
			{
				if (ULSEvent._eventWSS_EMail_SMTP_Error == null)
				{
					ULSEvent._eventWSS_EMail_SMTP_Error = new ULSEvent_s(117141719U);
				}
				return ULSEvent._eventWSS_EMail_SMTP_Error;
			}
		}

		// Token: 0x17008EDB RID: 36571
		// (get) Token: 0x0601B94E RID: 112974 RVA: 0x00969AEC File Offset: 0x00967CEC
		public static ULSEvent_ss eventULS6870
		{
			get
			{
				if (ULSEvent._eventULS6870 == null)
				{
					ULSEvent._eventULS6870 = new ULSEvent_ss(117141720U);
				}
				return ULSEvent._eventULS6870;
			}
		}

		// Token: 0x17008EDC RID: 36572
		// (get) Token: 0x0601B94F RID: 112975 RVA: 0x00969B09 File Offset: 0x00967D09
		public static ULSEvent_s eventULS6871
		{
			get
			{
				if (ULSEvent._eventULS6871 == null)
				{
					ULSEvent._eventULS6871 = new ULSEvent_s(117141721U);
				}
				return ULSEvent._eventULS6871;
			}
		}

		// Token: 0x17008EDD RID: 36573
		// (get) Token: 0x0601B950 RID: 112976 RVA: 0x00969B26 File Offset: 0x00967D26
		public static ULSEvent_s eventULS6872
		{
			get
			{
				if (ULSEvent._eventULS6872 == null)
				{
					ULSEvent._eventULS6872 = new ULSEvent_s(117141722U);
				}
				return ULSEvent._eventULS6872;
			}
		}

		// Token: 0x17008EDE RID: 36574
		// (get) Token: 0x0601B951 RID: 112977 RVA: 0x00969B43 File Offset: 0x00967D43
		public static ULSEvent_s eventULS6873
		{
			get
			{
				if (ULSEvent._eventULS6873 == null)
				{
					ULSEvent._eventULS6873 = new ULSEvent_s(117141723U);
				}
				return ULSEvent._eventULS6873;
			}
		}

		// Token: 0x17008EDF RID: 36575
		// (get) Token: 0x0601B952 RID: 112978 RVA: 0x00969B60 File Offset: 0x00967D60
		public static ULSEvent_s eventULS6874
		{
			get
			{
				if (ULSEvent._eventULS6874 == null)
				{
					ULSEvent._eventULS6874 = new ULSEvent_s(117141724U);
				}
				return ULSEvent._eventULS6874;
			}
		}

		// Token: 0x17008EE0 RID: 36576
		// (get) Token: 0x0601B953 RID: 112979 RVA: 0x00969B7D File Offset: 0x00967D7D
		public static ULSEvent_sss eventULS6875
		{
			get
			{
				if (ULSEvent._eventULS6875 == null)
				{
					ULSEvent._eventULS6875 = new ULSEvent_sss(117141725U);
				}
				return ULSEvent._eventULS6875;
			}
		}

		// Token: 0x17008EE1 RID: 36577
		// (get) Token: 0x0601B954 RID: 112980 RVA: 0x00969B9A File Offset: 0x00967D9A
		public static ULSEvent_s eventULS7022
		{
			get
			{
				if (ULSEvent._eventULS7022 == null)
				{
					ULSEvent._eventULS7022 = new ULSEvent_s(117141726U);
				}
				return ULSEvent._eventULS7022;
			}
		}

		// Token: 0x17008EE2 RID: 36578
		// (get) Token: 0x0601B955 RID: 112981 RVA: 0x00969BB7 File Offset: 0x00967DB7
		public static ULSEvent_ssss eventWSSServiceProvisionFailed
		{
			get
			{
				if (ULSEvent._eventWSSServiceProvisionFailed == null)
				{
					ULSEvent._eventWSSServiceProvisionFailed = new ULSEvent_ssss(117141727U);
				}
				return ULSEvent._eventWSSServiceProvisionFailed;
			}
		}

		// Token: 0x17008EE3 RID: 36579
		// (get) Token: 0x0601B956 RID: 112982 RVA: 0x00969BD4 File Offset: 0x00967DD4
		public static ULSEvent_ eventWSSBackupTimerCreationFailure
		{
			get
			{
				if (ULSEvent._eventWSSBackupTimerCreationFailure == null)
				{
					ULSEvent._eventWSSBackupTimerCreationFailure = new ULSEvent_(117141728U);
				}
				return ULSEvent._eventWSSBackupTimerCreationFailure;
			}
		}

		// Token: 0x17008EE4 RID: 36580
		// (get) Token: 0x0601B957 RID: 112983 RVA: 0x00969BF1 File Offset: 0x00967DF1
		public static ULSEvent_ss eventULS7037
		{
			get
			{
				if (ULSEvent._eventULS7037 == null)
				{
					ULSEvent._eventULS7037 = new ULSEvent_ss(117141729U);
				}
				return ULSEvent._eventULS7037;
			}
		}

		// Token: 0x17008EE5 RID: 36581
		// (get) Token: 0x0601B958 RID: 112984 RVA: 0x00969C0E File Offset: 0x00967E0E
		public static ULSEvent_ss eventULS7038
		{
			get
			{
				if (ULSEvent._eventULS7038 == null)
				{
					ULSEvent._eventULS7038 = new ULSEvent_ss(117141730U);
				}
				return ULSEvent._eventULS7038;
			}
		}

		// Token: 0x17008EE6 RID: 36582
		// (get) Token: 0x0601B959 RID: 112985 RVA: 0x00969C2B File Offset: 0x00967E2B
		public static ULSEvent_s eventULS7039
		{
			get
			{
				if (ULSEvent._eventULS7039 == null)
				{
					ULSEvent._eventULS7039 = new ULSEvent_s(117141731U);
				}
				return ULSEvent._eventULS7039;
			}
		}

		// Token: 0x17008EE7 RID: 36583
		// (get) Token: 0x0601B95A RID: 112986 RVA: 0x00969C48 File Offset: 0x00967E48
		public static ULSEvent_ss eventULS7040
		{
			get
			{
				if (ULSEvent._eventULS7040 == null)
				{
					ULSEvent._eventULS7040 = new ULSEvent_ss(117141732U);
				}
				return ULSEvent._eventULS7040;
			}
		}

		// Token: 0x17008EE8 RID: 36584
		// (get) Token: 0x0601B95B RID: 112987 RVA: 0x00969C65 File Offset: 0x00967E65
		public static ULSEvent_s eventULS7041
		{
			get
			{
				if (ULSEvent._eventULS7041 == null)
				{
					ULSEvent._eventULS7041 = new ULSEvent_s(117141733U);
				}
				return ULSEvent._eventULS7041;
			}
		}

		// Token: 0x17008EE9 RID: 36585
		// (get) Token: 0x0601B95C RID: 112988 RVA: 0x00969C82 File Offset: 0x00967E82
		public static ULSEvent_ssss eventULS7042
		{
			get
			{
				if (ULSEvent._eventULS7042 == null)
				{
					ULSEvent._eventULS7042 = new ULSEvent_ssss(117141734U);
				}
				return ULSEvent._eventULS7042;
			}
		}

		// Token: 0x17008EEA RID: 36586
		// (get) Token: 0x0601B95D RID: 112989 RVA: 0x00969C9F File Offset: 0x00967E9F
		public static ULSEvent_s eventULS7043
		{
			get
			{
				if (ULSEvent._eventULS7043 == null)
				{
					ULSEvent._eventULS7043 = new ULSEvent_s(117141735U);
				}
				return ULSEvent._eventULS7043;
			}
		}

		// Token: 0x17008EEB RID: 36587
		// (get) Token: 0x0601B95E RID: 112990 RVA: 0x00969CBC File Offset: 0x00967EBC
		public static ULSEvent_si eventULS7045
		{
			get
			{
				if (ULSEvent._eventULS7045 == null)
				{
					ULSEvent._eventULS7045 = new ULSEvent_si(117141736U);
				}
				return ULSEvent._eventULS7045;
			}
		}

		// Token: 0x17008EEC RID: 36588
		// (get) Token: 0x0601B95F RID: 112991 RVA: 0x00969CD9 File Offset: 0x00967ED9
		public static ULSEvent_s eventULS7047
		{
			get
			{
				if (ULSEvent._eventULS7047 == null)
				{
					ULSEvent._eventULS7047 = new ULSEvent_s(117141737U);
				}
				return ULSEvent._eventULS7047;
			}
		}

		// Token: 0x17008EED RID: 36589
		// (get) Token: 0x0601B960 RID: 112992 RVA: 0x00969CF6 File Offset: 0x00967EF6
		public static ULSEvent_ss eventULS7049
		{
			get
			{
				if (ULSEvent._eventULS7049 == null)
				{
					ULSEvent._eventULS7049 = new ULSEvent_ss(117141738U);
				}
				return ULSEvent._eventULS7049;
			}
		}

		// Token: 0x17008EEE RID: 36590
		// (get) Token: 0x0601B961 RID: 112993 RVA: 0x00969D13 File Offset: 0x00967F13
		public static ULSEvent_s eventULS7050
		{
			get
			{
				if (ULSEvent._eventULS7050 == null)
				{
					ULSEvent._eventULS7050 = new ULSEvent_s(117141739U);
				}
				return ULSEvent._eventULS7050;
			}
		}

		// Token: 0x17008EEF RID: 36591
		// (get) Token: 0x0601B962 RID: 112994 RVA: 0x00969D30 File Offset: 0x00967F30
		public static ULSEvent_s eventWSSSecondStageRecycleFull
		{
			get
			{
				if (ULSEvent._eventWSSSecondStageRecycleFull == null)
				{
					ULSEvent._eventWSSSecondStageRecycleFull = new ULSEvent_s(117141740U);
				}
				return ULSEvent._eventWSSSecondStageRecycleFull;
			}
		}

		// Token: 0x17008EF0 RID: 36592
		// (get) Token: 0x0601B963 RID: 112995 RVA: 0x00969D4D File Offset: 0x00967F4D
		public static ULSEvent_s eventULS7399
		{
			get
			{
				if (ULSEvent._eventULS7399 == null)
				{
					ULSEvent._eventULS7399 = new ULSEvent_s(117141741U);
				}
				return ULSEvent._eventULS7399;
			}
		}

		// Token: 0x17008EF1 RID: 36593
		// (get) Token: 0x0601B964 RID: 112996 RVA: 0x00969D6A File Offset: 0x00967F6A
		public static ULSEvent_s eventULS7883
		{
			get
			{
				if (ULSEvent._eventULS7883 == null)
				{
					ULSEvent._eventULS7883 = new ULSEvent_s(117141742U);
				}
				return ULSEvent._eventULS7883;
			}
		}

		// Token: 0x17008EF2 RID: 36594
		// (get) Token: 0x0601B965 RID: 112997 RVA: 0x00969D87 File Offset: 0x00967F87
		public static ULSEvent_s eventULS7884
		{
			get
			{
				if (ULSEvent._eventULS7884 == null)
				{
					ULSEvent._eventULS7884 = new ULSEvent_s(117141743U);
				}
				return ULSEvent._eventULS7884;
			}
		}

		// Token: 0x17008EF3 RID: 36595
		// (get) Token: 0x0601B966 RID: 112998 RVA: 0x00969DA4 File Offset: 0x00967FA4
		public static ULSEvent_s eventULS7885
		{
			get
			{
				if (ULSEvent._eventULS7885 == null)
				{
					ULSEvent._eventULS7885 = new ULSEvent_s(117141744U);
				}
				return ULSEvent._eventULS7885;
			}
		}

		// Token: 0x17008EF4 RID: 36596
		// (get) Token: 0x0601B967 RID: 112999 RVA: 0x00969DC1 File Offset: 0x00967FC1
		public static ULSEvent_s eventULS7886
		{
			get
			{
				if (ULSEvent._eventULS7886 == null)
				{
					ULSEvent._eventULS7886 = new ULSEvent_s(117141745U);
				}
				return ULSEvent._eventULS7886;
			}
		}

		// Token: 0x17008EF5 RID: 36597
		// (get) Token: 0x0601B968 RID: 113000 RVA: 0x00969DDE File Offset: 0x00967FDE
		public static ULSEvent_s eventULS7935
		{
			get
			{
				if (ULSEvent._eventULS7935 == null)
				{
					ULSEvent._eventULS7935 = new ULSEvent_s(117141746U);
				}
				return ULSEvent._eventULS7935;
			}
		}

		// Token: 0x17008EF6 RID: 36598
		// (get) Token: 0x0601B969 RID: 113001 RVA: 0x00969DFB File Offset: 0x00967FFB
		public static ULSEvent_s eventULS7936
		{
			get
			{
				if (ULSEvent._eventULS7936 == null)
				{
					ULSEvent._eventULS7936 = new ULSEvent_s(117141747U);
				}
				return ULSEvent._eventULS7936;
			}
		}

		// Token: 0x17008EF7 RID: 36599
		// (get) Token: 0x0601B96A RID: 113002 RVA: 0x00969E18 File Offset: 0x00968018
		public static ULSEvent_s eventULS7937
		{
			get
			{
				if (ULSEvent._eventULS7937 == null)
				{
					ULSEvent._eventULS7937 = new ULSEvent_s(117141748U);
				}
				return ULSEvent._eventULS7937;
			}
		}

		// Token: 0x17008EF8 RID: 36600
		// (get) Token: 0x0601B96B RID: 113003 RVA: 0x00969E35 File Offset: 0x00968035
		public static ULSEvent_s eventULS7942
		{
			get
			{
				if (ULSEvent._eventULS7942 == null)
				{
					ULSEvent._eventULS7942 = new ULSEvent_s(117141749U);
				}
				return ULSEvent._eventULS7942;
			}
		}

		// Token: 0x17008EF9 RID: 36601
		// (get) Token: 0x0601B96C RID: 113004 RVA: 0x00969E52 File Offset: 0x00968052
		public static ULSEvent_s eventULS7943
		{
			get
			{
				if (ULSEvent._eventULS7943 == null)
				{
					ULSEvent._eventULS7943 = new ULSEvent_s(117141750U);
				}
				return ULSEvent._eventULS7943;
			}
		}

		// Token: 0x17008EFA RID: 36602
		// (get) Token: 0x0601B96D RID: 113005 RVA: 0x00969E6F File Offset: 0x0096806F
		public static ULSEvent_s eventULS7944
		{
			get
			{
				if (ULSEvent._eventULS7944 == null)
				{
					ULSEvent._eventULS7944 = new ULSEvent_s(117141751U);
				}
				return ULSEvent._eventULS7944;
			}
		}

		// Token: 0x17008EFB RID: 36603
		// (get) Token: 0x0601B96E RID: 113006 RVA: 0x00969E8C File Offset: 0x0096808C
		public static ULSEvent_s eventULS7945
		{
			get
			{
				if (ULSEvent._eventULS7945 == null)
				{
					ULSEvent._eventULS7945 = new ULSEvent_s(117141752U);
				}
				return ULSEvent._eventULS7945;
			}
		}

		// Token: 0x17008EFC RID: 36604
		// (get) Token: 0x0601B96F RID: 113007 RVA: 0x00969EA9 File Offset: 0x009680A9
		public static ULSEvent_s eventULS7946
		{
			get
			{
				if (ULSEvent._eventULS7946 == null)
				{
					ULSEvent._eventULS7946 = new ULSEvent_s(117141753U);
				}
				return ULSEvent._eventULS7946;
			}
		}

		// Token: 0x17008EFD RID: 36605
		// (get) Token: 0x0601B970 RID: 113008 RVA: 0x00969EC6 File Offset: 0x009680C6
		public static ULSEvent_ eventULS7947
		{
			get
			{
				if (ULSEvent._eventULS7947 == null)
				{
					ULSEvent._eventULS7947 = new ULSEvent_(117141754U);
				}
				return ULSEvent._eventULS7947;
			}
		}

		// Token: 0x17008EFE RID: 36606
		// (get) Token: 0x0601B971 RID: 113009 RVA: 0x00969EE3 File Offset: 0x009680E3
		public static ULSEvent_ eventULS7948
		{
			get
			{
				if (ULSEvent._eventULS7948 == null)
				{
					ULSEvent._eventULS7948 = new ULSEvent_(117141755U);
				}
				return ULSEvent._eventULS7948;
			}
		}

		// Token: 0x17008EFF RID: 36607
		// (get) Token: 0x0601B972 RID: 113010 RVA: 0x00969F00 File Offset: 0x00968100
		public static ULSEvent_ eventULS7949
		{
			get
			{
				if (ULSEvent._eventULS7949 == null)
				{
					ULSEvent._eventULS7949 = new ULSEvent_(117141756U);
				}
				return ULSEvent._eventULS7949;
			}
		}

		// Token: 0x17008F00 RID: 36608
		// (get) Token: 0x0601B973 RID: 113011 RVA: 0x00969F1D File Offset: 0x0096811D
		public static ULSEvent_ eventULS7950
		{
			get
			{
				if (ULSEvent._eventULS7950 == null)
				{
					ULSEvent._eventULS7950 = new ULSEvent_(117141757U);
				}
				return ULSEvent._eventULS7950;
			}
		}

		// Token: 0x17008F01 RID: 36609
		// (get) Token: 0x0601B974 RID: 113012 RVA: 0x00969F3A File Offset: 0x0096813A
		public static ULSEvent_ eventULS7951
		{
			get
			{
				if (ULSEvent._eventULS7951 == null)
				{
					ULSEvent._eventULS7951 = new ULSEvent_(117141758U);
				}
				return ULSEvent._eventULS7951;
			}
		}

		// Token: 0x17008F02 RID: 36610
		// (get) Token: 0x0601B975 RID: 113013 RVA: 0x00969F57 File Offset: 0x00968157
		public static ULSEvent_s eventULS8018
		{
			get
			{
				if (ULSEvent._eventULS8018 == null)
				{
					ULSEvent._eventULS8018 = new ULSEvent_s(117141759U);
				}
				return ULSEvent._eventULS8018;
			}
		}

		// Token: 0x17008F03 RID: 36611
		// (get) Token: 0x0601B976 RID: 113014 RVA: 0x00969F74 File Offset: 0x00968174
		public static ULSEvent_s eventWSS_CannotFindAspClrVersion
		{
			get
			{
				if (ULSEvent._eventWSS_CannotFindAspClrVersion == null)
				{
					ULSEvent._eventWSS_CannotFindAspClrVersion = new ULSEvent_s(117141760U);
				}
				return ULSEvent._eventWSS_CannotFindAspClrVersion;
			}
		}

		// Token: 0x17008F04 RID: 36612
		// (get) Token: 0x0601B977 RID: 113015 RVA: 0x00969F91 File Offset: 0x00968191
		public static ULSEvent_s eventWSS_IisInstanceIdInUse
		{
			get
			{
				if (ULSEvent._eventWSS_IisInstanceIdInUse == null)
				{
					ULSEvent._eventWSS_IisInstanceIdInUse = new ULSEvent_s(117141761U);
				}
				return ULSEvent._eventWSS_IisInstanceIdInUse;
			}
		}

		// Token: 0x17008F05 RID: 36613
		// (get) Token: 0x0601B978 RID: 113016 RVA: 0x00969FAE File Offset: 0x009681AE
		public static ULSEvent_s eventWSS_ErrorRestartingTimerService
		{
			get
			{
				if (ULSEvent._eventWSS_ErrorRestartingTimerService == null)
				{
					ULSEvent._eventWSS_ErrorRestartingTimerService = new ULSEvent_s(117141762U);
				}
				return ULSEvent._eventWSS_ErrorRestartingTimerService;
			}
		}

		// Token: 0x17008F06 RID: 36614
		// (get) Token: 0x0601B979 RID: 113017 RVA: 0x00969FCB File Offset: 0x009681CB
		public static ULSEvent_ss eventWSSFailedTrimAuditLog_ss
		{
			get
			{
				if (ULSEvent._eventWSSFailedTrimAuditLog_ss == null)
				{
					ULSEvent._eventWSSFailedTrimAuditLog_ss = new ULSEvent_ss(117141763U);
				}
				return ULSEvent._eventWSSFailedTrimAuditLog_ss;
			}
		}

		// Token: 0x17008F07 RID: 36615
		// (get) Token: 0x0601B97A RID: 113018 RVA: 0x00969FE8 File Offset: 0x009681E8
		public static ULSEvent_ss eventWSSAuditLogTrimInformation_ss
		{
			get
			{
				if (ULSEvent._eventWSSAuditLogTrimInformation_ss == null)
				{
					ULSEvent._eventWSSAuditLogTrimInformation_ss = new ULSEvent_ss(117141764U);
				}
				return ULSEvent._eventWSSAuditLogTrimInformation_ss;
			}
		}

		// Token: 0x17008F08 RID: 36616
		// (get) Token: 0x0601B97B RID: 113019 RVA: 0x0096A005 File Offset: 0x00968205
		public static ULSEvent_ss eventWSSAuditLogTooBig_ss
		{
			get
			{
				if (ULSEvent._eventWSSAuditLogTooBig_ss == null)
				{
					ULSEvent._eventWSSAuditLogTooBig_ss = new ULSEvent_ss(117141765U);
				}
				return ULSEvent._eventWSSAuditLogTooBig_ss;
			}
		}

		// Token: 0x17008F09 RID: 36617
		// (get) Token: 0x0601B97C RID: 113020 RVA: 0x0096A022 File Offset: 0x00968222
		public static ULSEvent_sss eventWSS_PasswordManagement_WillSoonChange
		{
			get
			{
				if (ULSEvent._eventWSS_PasswordManagement_WillSoonChange == null)
				{
					ULSEvent._eventWSS_PasswordManagement_WillSoonChange = new ULSEvent_sss(117141766U);
				}
				return ULSEvent._eventWSS_PasswordManagement_WillSoonChange;
			}
		}

		// Token: 0x17008F0A RID: 36618
		// (get) Token: 0x0601B97D RID: 113021 RVA: 0x0096A03F File Offset: 0x0096823F
		public static ULSEvent_ssss eventWSS_PasswordManagement_WillSoonExpire
		{
			get
			{
				if (ULSEvent._eventWSS_PasswordManagement_WillSoonExpire == null)
				{
					ULSEvent._eventWSS_PasswordManagement_WillSoonExpire = new ULSEvent_ssss(117141767U);
				}
				return ULSEvent._eventWSS_PasswordManagement_WillSoonExpire;
			}
		}

		// Token: 0x17008F0B RID: 36619
		// (get) Token: 0x0601B97E RID: 113022 RVA: 0x0096A05C File Offset: 0x0096825C
		public static ULSEvent_ss eventWSSAuditLogTrimmingCancelled_ss
		{
			get
			{
				if (ULSEvent._eventWSSAuditLogTrimmingCancelled_ss == null)
				{
					ULSEvent._eventWSSAuditLogTrimmingCancelled_ss = new ULSEvent_ss(117141768U);
				}
				return ULSEvent._eventWSSAuditLogTrimmingCancelled_ss;
			}
		}

		// Token: 0x17008F0C RID: 36620
		// (get) Token: 0x0601B97F RID: 113023 RVA: 0x0096A079 File Offset: 0x00968279
		public static ULSEvent_s eventWSS_PasswordManagement_MissingSmtpServer
		{
			get
			{
				if (ULSEvent._eventWSS_PasswordManagement_MissingSmtpServer == null)
				{
					ULSEvent._eventWSS_PasswordManagement_MissingSmtpServer = new ULSEvent_s(117141769U);
				}
				return ULSEvent._eventWSS_PasswordManagement_MissingSmtpServer;
			}
		}

		// Token: 0x17008F0D RID: 36621
		// (get) Token: 0x0601B980 RID: 113024 RVA: 0x0096A096 File Offset: 0x00968296
		public static ULSEvent_s eventWSS_SubmitFileMoveFailed_s
		{
			get
			{
				if (ULSEvent._eventWSS_SubmitFileMoveFailed_s == null)
				{
					ULSEvent._eventWSS_SubmitFileMoveFailed_s = new ULSEvent_s(117141770U);
				}
				return ULSEvent._eventWSS_SubmitFileMoveFailed_s;
			}
		}

		// Token: 0x17008F0E RID: 36622
		// (get) Token: 0x0601B981 RID: 113025 RVA: 0x0096A0B3 File Offset: 0x009682B3
		public static ULSEvent_s eventULS2152
		{
			get
			{
				if (ULSEvent._eventULS2152 == null)
				{
					ULSEvent._eventULS2152 = new ULSEvent_s(117141771U);
				}
				return ULSEvent._eventULS2152;
			}
		}

		// Token: 0x17008F0F RID: 36623
		// (get) Token: 0x0601B982 RID: 113026 RVA: 0x0096A0D0 File Offset: 0x009682D0
		public static ULSEvent_ss eventWSSFailedConnectedApplicationAddressRefreshJob
		{
			get
			{
				if (ULSEvent._eventWSSFailedConnectedApplicationAddressRefreshJob == null)
				{
					ULSEvent._eventWSSFailedConnectedApplicationAddressRefreshJob = new ULSEvent_ss(117141772U);
				}
				return ULSEvent._eventWSSFailedConnectedApplicationAddressRefreshJob;
			}
		}

		// Token: 0x17008F10 RID: 36624
		// (get) Token: 0x0601B983 RID: 113027 RVA: 0x0096A0ED File Offset: 0x009682ED
		public static ULSEvent_ss eventWSS_ThrottlingStart
		{
			get
			{
				if (ULSEvent._eventWSS_ThrottlingStart == null)
				{
					ULSEvent._eventWSS_ThrottlingStart = new ULSEvent_ss(117141773U);
				}
				return ULSEvent._eventWSS_ThrottlingStart;
			}
		}

		// Token: 0x17008F11 RID: 36625
		// (get) Token: 0x0601B984 RID: 113028 RVA: 0x0096A10A File Offset: 0x0096830A
		public static ULSEvent_ss eventWSS_PerformanceCounterUpdateFailure
		{
			get
			{
				if (ULSEvent._eventWSS_PerformanceCounterUpdateFailure == null)
				{
					ULSEvent._eventWSS_PerformanceCounterUpdateFailure = new ULSEvent_ss(117141774U);
				}
				return ULSEvent._eventWSS_PerformanceCounterUpdateFailure;
			}
		}

		// Token: 0x17008F12 RID: 36626
		// (get) Token: 0x0601B985 RID: 113029 RVA: 0x0096A127 File Offset: 0x00968327
		public static ULSEvent_ eventULS2155
		{
			get
			{
				if (ULSEvent._eventULS2155 == null)
				{
					ULSEvent._eventULS2155 = new ULSEvent_(117141775U);
				}
				return ULSEvent._eventULS2155;
			}
		}

		// Token: 0x17008F13 RID: 36627
		// (get) Token: 0x0601B986 RID: 113030 RVA: 0x0096A144 File Offset: 0x00968344
		public static ULSEvent_s eventWSSFarmUpgradeLockReleaseFailed
		{
			get
			{
				if (ULSEvent._eventWSSFarmUpgradeLockReleaseFailed == null)
				{
					ULSEvent._eventWSSFarmUpgradeLockReleaseFailed = new ULSEvent_s(117141776U);
				}
				return ULSEvent._eventWSSFarmUpgradeLockReleaseFailed;
			}
		}

		// Token: 0x17008F14 RID: 36628
		// (get) Token: 0x0601B987 RID: 113031 RVA: 0x0096A161 File Offset: 0x00968361
		public static ULSEvent_s eventWSSFarmUpgradeLockAcquireFailed
		{
			get
			{
				if (ULSEvent._eventWSSFarmUpgradeLockAcquireFailed == null)
				{
					ULSEvent._eventWSSFarmUpgradeLockAcquireFailed = new ULSEvent_s(117141777U);
				}
				return ULSEvent._eventWSSFarmUpgradeLockAcquireFailed;
			}
		}

		// Token: 0x17008F15 RID: 36629
		// (get) Token: 0x0601B988 RID: 113032 RVA: 0x0096A17E File Offset: 0x0096837E
		public static ULSEvent_s eventULS8055
		{
			get
			{
				if (ULSEvent._eventULS8055 == null)
				{
					ULSEvent._eventULS8055 = new ULSEvent_s(117141778U);
				}
				return ULSEvent._eventULS8055;
			}
		}

		// Token: 0x17008F16 RID: 36630
		// (get) Token: 0x0601B989 RID: 113033 RVA: 0x0096A19B File Offset: 0x0096839B
		public static ULSEvent_ss eventWSSAuditLogTrimmedWithoutRecord_ss
		{
			get
			{
				if (ULSEvent._eventWSSAuditLogTrimmedWithoutRecord_ss == null)
				{
					ULSEvent._eventWSSAuditLogTrimmedWithoutRecord_ss = new ULSEvent_ss(117141779U);
				}
				return ULSEvent._eventWSSAuditLogTrimmedWithoutRecord_ss;
			}
		}

		// Token: 0x17008F17 RID: 36631
		// (get) Token: 0x0601B98A RID: 113034 RVA: 0x0096A1B8 File Offset: 0x009683B8
		public static ULSEvent_sss eventWSSAuditLogTrimmedTooBig_sss
		{
			get
			{
				if (ULSEvent._eventWSSAuditLogTrimmedTooBig_sss == null)
				{
					ULSEvent._eventWSSAuditLogTrimmedTooBig_sss = new ULSEvent_sss(117141780U);
				}
				return ULSEvent._eventWSSAuditLogTrimmedTooBig_sss;
			}
		}

		// Token: 0x17008F18 RID: 36632
		// (get) Token: 0x0601B98B RID: 113035 RVA: 0x0096A1D5 File Offset: 0x009683D5
		public static ULSEvent_ssss eventWSS_PasswordManagement_HasExpired
		{
			get
			{
				if (ULSEvent._eventWSS_PasswordManagement_HasExpired == null)
				{
					ULSEvent._eventWSS_PasswordManagement_HasExpired = new ULSEvent_ssss(117141781U);
				}
				return ULSEvent._eventWSS_PasswordManagement_HasExpired;
			}
		}

		// Token: 0x17008F19 RID: 36633
		// (get) Token: 0x0601B98C RID: 113036 RVA: 0x0096A1F2 File Offset: 0x009683F2
		public static ULSEvent_sss eventAAMNotConfigured
		{
			get
			{
				if (ULSEvent._eventAAMNotConfigured == null)
				{
					ULSEvent._eventAAMNotConfigured = new ULSEvent_sss(117141782U);
				}
				return ULSEvent._eventAAMNotConfigured;
			}
		}

		// Token: 0x17008F1A RID: 36634
		// (get) Token: 0x0601B98D RID: 113037 RVA: 0x0096A20F File Offset: 0x0096840F
		public static ULSEvent_s eventWSS_ServerUnhealthy
		{
			get
			{
				if (ULSEvent._eventWSS_ServerUnhealthy == null)
				{
					ULSEvent._eventWSS_ServerUnhealthy = new ULSEvent_s(117141783U);
				}
				return ULSEvent._eventWSS_ServerUnhealthy;
			}
		}

		// Token: 0x17008F1B RID: 36635
		// (get) Token: 0x0601B98E RID: 113038 RVA: 0x0096A22C File Offset: 0x0096842C
		public static ULSEvent_ss eventWSS_DiskQuotaWarning
		{
			get
			{
				if (ULSEvent._eventWSS_DiskQuotaWarning == null)
				{
					ULSEvent._eventWSS_DiskQuotaWarning = new ULSEvent_ss(117141784U);
				}
				return ULSEvent._eventWSS_DiskQuotaWarning;
			}
		}

		// Token: 0x17008F1C RID: 36636
		// (get) Token: 0x0601B98F RID: 113039 RVA: 0x0096A249 File Offset: 0x00968449
		public static ULSEvent_sss eventWSS_ThrottlingStop
		{
			get
			{
				if (ULSEvent._eventWSS_ThrottlingStop == null)
				{
					ULSEvent._eventWSS_ThrottlingStop = new ULSEvent_sss(117141785U);
				}
				return ULSEvent._eventWSS_ThrottlingStop;
			}
		}

		// Token: 0x17008F1D RID: 36637
		// (get) Token: 0x0601B990 RID: 113040 RVA: 0x0096A266 File Offset: 0x00968466
		public static ULSEvent_ eventBSqmDispatcherStarted
		{
			get
			{
				if (ULSEvent._eventBSqmDispatcherStarted == null)
				{
					ULSEvent._eventBSqmDispatcherStarted = new ULSEvent_(117141786U);
				}
				return ULSEvent._eventBSqmDispatcherStarted;
			}
		}

		// Token: 0x17008F1E RID: 36638
		// (get) Token: 0x0601B991 RID: 113041 RVA: 0x0096A283 File Offset: 0x00968483
		public static ULSEvent_sss eventWSSFarmBackupRestoreInformation
		{
			get
			{
				if (ULSEvent._eventWSSFarmBackupRestoreInformation == null)
				{
					ULSEvent._eventWSSFarmBackupRestoreInformation = new ULSEvent_sss(117141787U);
				}
				return ULSEvent._eventWSSFarmBackupRestoreInformation;
			}
		}

		// Token: 0x17008F1F RID: 36639
		// (get) Token: 0x0601B992 RID: 113042 RVA: 0x0096A2A0 File Offset: 0x009684A0
		public static ULSEvent_ssss eventWSSSiteCollectionBackupRestoreInformation
		{
			get
			{
				if (ULSEvent._eventWSSSiteCollectionBackupRestoreInformation == null)
				{
					ULSEvent._eventWSSSiteCollectionBackupRestoreInformation = new ULSEvent_ssss(117141788U);
				}
				return ULSEvent._eventWSSSiteCollectionBackupRestoreInformation;
			}
		}

		// Token: 0x17008F20 RID: 36640
		// (get) Token: 0x0601B993 RID: 113043 RVA: 0x0096A2BD File Offset: 0x009684BD
		public static ULSEvent_s eventULS8066
		{
			get
			{
				if (ULSEvent._eventULS8066 == null)
				{
					ULSEvent._eventULS8066 = new ULSEvent_s(117141789U);
				}
				return ULSEvent._eventULS8066;
			}
		}

		// Token: 0x17008F21 RID: 36641
		// (get) Token: 0x0601B994 RID: 113044 RVA: 0x0096A2DA File Offset: 0x009684DA
		public static ULSEvent_ss eventWSSUpgradeWorkItemFailed_ss
		{
			get
			{
				if (ULSEvent._eventWSSUpgradeWorkItemFailed_ss == null)
				{
					ULSEvent._eventWSSUpgradeWorkItemFailed_ss = new ULSEvent_ss(117141790U);
				}
				return ULSEvent._eventWSSUpgradeWorkItemFailed_ss;
			}
		}

		// Token: 0x17008F22 RID: 36642
		// (get) Token: 0x0601B995 RID: 113045 RVA: 0x0096A2F7 File Offset: 0x009684F7
		public static ULSEvent_ss eventWSSLocalAccountInFarmWarning
		{
			get
			{
				if (ULSEvent._eventWSSLocalAccountInFarmWarning == null)
				{
					ULSEvent._eventWSSLocalAccountInFarmWarning = new ULSEvent_ss(117141791U);
				}
				return ULSEvent._eventWSSLocalAccountInFarmWarning;
			}
		}

		// Token: 0x17008F23 RID: 36643
		// (get) Token: 0x0601B996 RID: 113046 RVA: 0x0096A314 File Offset: 0x00968514
		public static ULSEvent_sss eventWSSAddedDelegatedAdmin
		{
			get
			{
				if (ULSEvent._eventWSSAddedDelegatedAdmin == null)
				{
					ULSEvent._eventWSSAddedDelegatedAdmin = new ULSEvent_sss(117141792U);
				}
				return ULSEvent._eventWSSAddedDelegatedAdmin;
			}
		}

		// Token: 0x17008F24 RID: 36644
		// (get) Token: 0x0601B997 RID: 113047 RVA: 0x0096A331 File Offset: 0x00968531
		public static ULSEvent_s eventWSS_TopologyService_GetEndpoints_Error
		{
			get
			{
				if (ULSEvent._eventWSS_TopologyService_GetEndpoints_Error == null)
				{
					ULSEvent._eventWSS_TopologyService_GetEndpoints_Error = new ULSEvent_s(117141793U);
				}
				return ULSEvent._eventWSS_TopologyService_GetEndpoints_Error;
			}
		}

		// Token: 0x17008F25 RID: 36645
		// (get) Token: 0x0601B998 RID: 113048 RVA: 0x0096A34E File Offset: 0x0096854E
		public static ULSEvent_s eventWSS_TopologyService_EnumerateSharedServiceApplications_Error
		{
			get
			{
				if (ULSEvent._eventWSS_TopologyService_EnumerateSharedServiceApplications_Error == null)
				{
					ULSEvent._eventWSS_TopologyService_EnumerateSharedServiceApplications_Error = new ULSEvent_s(117141794U);
				}
				return ULSEvent._eventWSS_TopologyService_EnumerateSharedServiceApplications_Error;
			}
		}

		// Token: 0x17008F26 RID: 36646
		// (get) Token: 0x0601B999 RID: 113049 RVA: 0x0096A36B File Offset: 0x0096856B
		public static ULSEvent_s eventWSSUsageError_ss
		{
			get
			{
				if (ULSEvent._eventWSSUsageError_ss == null)
				{
					ULSEvent._eventWSSUsageError_ss = new ULSEvent_s(117141795U);
				}
				return ULSEvent._eventWSSUsageError_ss;
			}
		}

		// Token: 0x17008F27 RID: 36647
		// (get) Token: 0x0601B99A RID: 113050 RVA: 0x0096A388 File Offset: 0x00968588
		public static ULSEvent_s eventWSSUsageWarning_ss
		{
			get
			{
				if (ULSEvent._eventWSSUsageWarning_ss == null)
				{
					ULSEvent._eventWSSUsageWarning_ss = new ULSEvent_s(117141796U);
				}
				return ULSEvent._eventWSSUsageWarning_ss;
			}
		}

		// Token: 0x17008F28 RID: 36648
		// (get) Token: 0x0601B99B RID: 113051 RVA: 0x0096A3A5 File Offset: 0x009685A5
		public static ULSEvent_s eventWSS_CertificateValidationPolicyRefreshFailure
		{
			get
			{
				if (ULSEvent._eventWSS_CertificateValidationPolicyRefreshFailure == null)
				{
					ULSEvent._eventWSS_CertificateValidationPolicyRefreshFailure = new ULSEvent_s(117141797U);
				}
				return ULSEvent._eventWSS_CertificateValidationPolicyRefreshFailure;
			}
		}

		// Token: 0x17008F29 RID: 36649
		// (get) Token: 0x0601B99C RID: 113052 RVA: 0x0096A3C2 File Offset: 0x009685C2
		public static ULSEvent_s eventSharedServices_NoOnlineServiceInstancesInLocalFarm
		{
			get
			{
				if (ULSEvent._eventSharedServices_NoOnlineServiceInstancesInLocalFarm == null)
				{
					ULSEvent._eventSharedServices_NoOnlineServiceInstancesInLocalFarm = new ULSEvent_s(117141798U);
				}
				return ULSEvent._eventSharedServices_NoOnlineServiceInstancesInLocalFarm;
			}
		}

		// Token: 0x17008F2A RID: 36650
		// (get) Token: 0x0601B99D RID: 113053 RVA: 0x0096A3DF File Offset: 0x009685DF
		public static ULSEvent_ss eventSharedServices_NoOnlineServiceInstancesInRemoteFarm
		{
			get
			{
				if (ULSEvent._eventSharedServices_NoOnlineServiceInstancesInRemoteFarm == null)
				{
					ULSEvent._eventSharedServices_NoOnlineServiceInstancesInRemoteFarm = new ULSEvent_ss(117141799U);
				}
				return ULSEvent._eventSharedServices_NoOnlineServiceInstancesInRemoteFarm;
			}
		}

		// Token: 0x17008F2B RID: 36651
		// (get) Token: 0x0601B99E RID: 113054 RVA: 0x0096A3FC File Offset: 0x009685FC
		public static ULSEvent_ss eventBdcMetadataException
		{
			get
			{
				if (ULSEvent._eventBdcMetadataException == null)
				{
					ULSEvent._eventBdcMetadataException = new ULSEvent_ss(117141800U);
				}
				return ULSEvent._eventBdcMetadataException;
			}
		}

		// Token: 0x17008F2C RID: 36652
		// (get) Token: 0x0601B99F RID: 113055 RVA: 0x0096A419 File Offset: 0x00968619
		public static ULSEvent_sss eventBdcDatabaseAdapterConnectionException
		{
			get
			{
				if (ULSEvent._eventBdcDatabaseAdapterConnectionException == null)
				{
					ULSEvent._eventBdcDatabaseAdapterConnectionException = new ULSEvent_sss(117141801U);
				}
				return ULSEvent._eventBdcDatabaseAdapterConnectionException;
			}
		}

		// Token: 0x17008F2D RID: 36653
		// (get) Token: 0x0601B9A0 RID: 113056 RVA: 0x0096A436 File Offset: 0x00968636
		public static ULSEvent_ssss eventBdcDatabaseAdapterExecutionException
		{
			get
			{
				if (ULSEvent._eventBdcDatabaseAdapterExecutionException == null)
				{
					ULSEvent._eventBdcDatabaseAdapterExecutionException = new ULSEvent_ssss(117141802U);
				}
				return ULSEvent._eventBdcDatabaseAdapterExecutionException;
			}
		}

		// Token: 0x17008F2E RID: 36654
		// (get) Token: 0x0601B9A1 RID: 113057 RVA: 0x0096A453 File Offset: 0x00968653
		public static ULSEvent_ssss eventBdcWebServiceProxyGenerationException
		{
			get
			{
				if (ULSEvent._eventBdcWebServiceProxyGenerationException == null)
				{
					ULSEvent._eventBdcWebServiceProxyGenerationException = new ULSEvent_ssss(117141803U);
				}
				return ULSEvent._eventBdcWebServiceProxyGenerationException;
			}
		}

		// Token: 0x17008F2F RID: 36655
		// (get) Token: 0x0601B9A2 RID: 113058 RVA: 0x0096A470 File Offset: 0x00968670
		public static ULSEvent_sssss eventBdcWebServiceAdapterExecutionException
		{
			get
			{
				if (ULSEvent._eventBdcWebServiceAdapterExecutionException == null)
				{
					ULSEvent._eventBdcWebServiceAdapterExecutionException = new ULSEvent_sssss(117141804U);
				}
				return ULSEvent._eventBdcWebServiceAdapterExecutionException;
			}
		}

		// Token: 0x17008F30 RID: 36656
		// (get) Token: 0x0601B9A3 RID: 113059 RVA: 0x0096A48D File Offset: 0x0096868D
		public static ULSEvent_sssss eventBdcWebServiceAdapterWebException
		{
			get
			{
				if (ULSEvent._eventBdcWebServiceAdapterWebException == null)
				{
					ULSEvent._eventBdcWebServiceAdapterWebException = new ULSEvent_sssss(117141805U);
				}
				return ULSEvent._eventBdcWebServiceAdapterWebException;
			}
		}

		// Token: 0x17008F31 RID: 36657
		// (get) Token: 0x0601B9A4 RID: 113060 RVA: 0x0096A4AA File Offset: 0x009686AA
		public static ULSEvent_ss eventBdcServiceApplicationProxyUnexpectedException
		{
			get
			{
				if (ULSEvent._eventBdcServiceApplicationProxyUnexpectedException == null)
				{
					ULSEvent._eventBdcServiceApplicationProxyUnexpectedException = new ULSEvent_ss(117141806U);
				}
				return ULSEvent._eventBdcServiceApplicationProxyUnexpectedException;
			}
		}

		// Token: 0x17008F32 RID: 36658
		// (get) Token: 0x0601B9A5 RID: 113061 RVA: 0x0096A4C7 File Offset: 0x009686C7
		public static ULSEvent_ss eventBdcServiceSqlException
		{
			get
			{
				if (ULSEvent._eventBdcServiceSqlException == null)
				{
					ULSEvent._eventBdcServiceSqlException = new ULSEvent_ss(117141807U);
				}
				return ULSEvent._eventBdcServiceSqlException;
			}
		}

		// Token: 0x17008F33 RID: 36659
		// (get) Token: 0x0601B9A6 RID: 113062 RVA: 0x0096A4E4 File Offset: 0x009686E4
		public static ULSEvent_sss eventWSSAddedFarmAdmin
		{
			get
			{
				if (ULSEvent._eventWSSAddedFarmAdmin == null)
				{
					ULSEvent._eventWSSAddedFarmAdmin = new ULSEvent_sss(117141808U);
				}
				return ULSEvent._eventWSSAddedFarmAdmin;
			}
		}

		// Token: 0x17008F34 RID: 36660
		// (get) Token: 0x0601B9A7 RID: 113063 RVA: 0x0096A501 File Offset: 0x00968701
		public static ULSEvent_ss eventWSS_OnProcessIdentityChangedEventFailure
		{
			get
			{
				if (ULSEvent._eventWSS_OnProcessIdentityChangedEventFailure == null)
				{
					ULSEvent._eventWSS_OnProcessIdentityChangedEventFailure = new ULSEvent_ss(117141809U);
				}
				return ULSEvent._eventWSS_OnProcessIdentityChangedEventFailure;
			}
		}

		// Token: 0x17008F35 RID: 36661
		// (get) Token: 0x0601B9A8 RID: 113064 RVA: 0x0096A51E File Offset: 0x0096871E
		public static ULSEvent_ss eventWSS_OnDependentProcessIdentityChangedEventFailure
		{
			get
			{
				if (ULSEvent._eventWSS_OnDependentProcessIdentityChangedEventFailure == null)
				{
					ULSEvent._eventWSS_OnDependentProcessIdentityChangedEventFailure = new ULSEvent_ss(117141810U);
				}
				return ULSEvent._eventWSS_OnDependentProcessIdentityChangedEventFailure;
			}
		}

		// Token: 0x17008F36 RID: 36662
		// (get) Token: 0x0601B9A9 RID: 113065 RVA: 0x0096A53B File Offset: 0x0096873B
		public static ULSEvent_ eventSharedServices_Claim_NoLocalSigningCertificate
		{
			get
			{
				if (ULSEvent._eventSharedServices_Claim_NoLocalSigningCertificate == null)
				{
					ULSEvent._eventSharedServices_Claim_NoLocalSigningCertificate = new ULSEvent_(117141811U);
				}
				return ULSEvent._eventSharedServices_Claim_NoLocalSigningCertificate;
			}
		}

		// Token: 0x17008F37 RID: 36663
		// (get) Token: 0x0601B9AA RID: 113066 RVA: 0x0096A558 File Offset: 0x00968758
		public static ULSEvent_s eventSharedServices_Claim_CantCreateSigningCredential
		{
			get
			{
				if (ULSEvent._eventSharedServices_Claim_CantCreateSigningCredential == null)
				{
					ULSEvent._eventSharedServices_Claim_CantCreateSigningCredential = new ULSEvent_s(117141812U);
				}
				return ULSEvent._eventSharedServices_Claim_CantCreateSigningCredential;
			}
		}

		// Token: 0x17008F38 RID: 36664
		// (get) Token: 0x0601B9AB RID: 113067 RVA: 0x0096A575 File Offset: 0x00968775
		public static ULSEvent_s eventSharedServices_Claim_CantEstablishEndPointForContext
		{
			get
			{
				if (ULSEvent._eventSharedServices_Claim_CantEstablishEndPointForContext == null)
				{
					ULSEvent._eventSharedServices_Claim_CantEstablishEndPointForContext = new ULSEvent_s(117141813U);
				}
				return ULSEvent._eventSharedServices_Claim_CantEstablishEndPointForContext;
			}
		}

		// Token: 0x17008F39 RID: 36665
		// (get) Token: 0x0601B9AC RID: 113068 RVA: 0x0096A592 File Offset: 0x00968792
		public static ULSEvent_s eventSharedServices_Claim_CantIssueSecurityToken
		{
			get
			{
				if (ULSEvent._eventSharedServices_Claim_CantIssueSecurityToken == null)
				{
					ULSEvent._eventSharedServices_Claim_CantIssueSecurityToken = new ULSEvent_s(117141814U);
				}
				return ULSEvent._eventSharedServices_Claim_CantIssueSecurityToken;
			}
		}

		// Token: 0x17008F3A RID: 36666
		// (get) Token: 0x0601B9AD RID: 113069 RVA: 0x0096A5AF File Offset: 0x009687AF
		public static ULSEvent_sss eventSharedServices_Claim_ClaimProviderError
		{
			get
			{
				if (ULSEvent._eventSharedServices_Claim_ClaimProviderError == null)
				{
					ULSEvent._eventSharedServices_Claim_ClaimProviderError = new ULSEvent_sss(117141815U);
				}
				return ULSEvent._eventSharedServices_Claim_ClaimProviderError;
			}
		}

		// Token: 0x17008F3B RID: 36667
		// (get) Token: 0x0601B9AE RID: 113070 RVA: 0x0096A5CC File Offset: 0x009687CC
		public static ULSEvent_s eventWSS_PasswordManagement_AdminServiceDown
		{
			get
			{
				if (ULSEvent._eventWSS_PasswordManagement_AdminServiceDown == null)
				{
					ULSEvent._eventWSS_PasswordManagement_AdminServiceDown = new ULSEvent_s(117141816U);
				}
				return ULSEvent._eventWSS_PasswordManagement_AdminServiceDown;
			}
		}

		// Token: 0x17008F3C RID: 36668
		// (get) Token: 0x0601B9AF RID: 113071 RVA: 0x0096A5E9 File Offset: 0x009687E9
		public static ULSEvent_ss eventSharedServices_NoDefaultServiceEndpoint
		{
			get
			{
				if (ULSEvent._eventSharedServices_NoDefaultServiceEndpoint == null)
				{
					ULSEvent._eventSharedServices_NoDefaultServiceEndpoint = new ULSEvent_ss(117141817U);
				}
				return ULSEvent._eventSharedServices_NoDefaultServiceEndpoint;
			}
		}

		// Token: 0x17008F3D RID: 36669
		// (get) Token: 0x0601B9B0 RID: 113072 RVA: 0x0096A606 File Offset: 0x00968806
		public static ULSEvent_ssss eventWSS_UsageProviderChange
		{
			get
			{
				if (ULSEvent._eventWSS_UsageProviderChange == null)
				{
					ULSEvent._eventWSS_UsageProviderChange = new ULSEvent_ssss(117141818U);
				}
				return ULSEvent._eventWSS_UsageProviderChange;
			}
		}

		// Token: 0x17008F3E RID: 36670
		// (get) Token: 0x0601B9B1 RID: 113073 RVA: 0x0096A623 File Offset: 0x00968823
		public static ULSEvent_ssss eventWSS_CertificateValidationErrorsEncountered
		{
			get
			{
				if (ULSEvent._eventWSS_CertificateValidationErrorsEncountered == null)
				{
					ULSEvent._eventWSS_CertificateValidationErrorsEncountered = new ULSEvent_ssss(117141819U);
				}
				return ULSEvent._eventWSS_CertificateValidationErrorsEncountered;
			}
		}

		// Token: 0x17008F3F RID: 36671
		// (get) Token: 0x0601B9B2 RID: 113074 RVA: 0x0096A640 File Offset: 0x00968840
		public static ULSEvent_ssisisiis eventSharedServices_RoundRobinServiceLoadBalancerFailureEvent
		{
			get
			{
				if (ULSEvent._eventSharedServices_RoundRobinServiceLoadBalancerFailureEvent == null)
				{
					ULSEvent._eventSharedServices_RoundRobinServiceLoadBalancerFailureEvent = new ULSEvent_ssisisiis(117141820U);
				}
				return ULSEvent._eventSharedServices_RoundRobinServiceLoadBalancerFailureEvent;
			}
		}

		// Token: 0x17008F40 RID: 36672
		// (get) Token: 0x0601B9B3 RID: 113075 RVA: 0x0096A65D File Offset: 0x0096885D
		public static ULSEvent_ss eventRequestManagement_PingValidationFailedLow
		{
			get
			{
				if (ULSEvent._eventRequestManagement_PingValidationFailedLow == null)
				{
					ULSEvent._eventRequestManagement_PingValidationFailedLow = new ULSEvent_ss(117141821U);
				}
				return ULSEvent._eventRequestManagement_PingValidationFailedLow;
			}
		}

		// Token: 0x17008F41 RID: 36673
		// (get) Token: 0x0601B9B4 RID: 113076 RVA: 0x0096A67A File Offset: 0x0096887A
		public static ULSEvent_ss eventRequestManagement_PingValidationFailedMedium
		{
			get
			{
				if (ULSEvent._eventRequestManagement_PingValidationFailedMedium == null)
				{
					ULSEvent._eventRequestManagement_PingValidationFailedMedium = new ULSEvent_ss(117141822U);
				}
				return ULSEvent._eventRequestManagement_PingValidationFailedMedium;
			}
		}

		// Token: 0x17008F42 RID: 36674
		// (get) Token: 0x0601B9B5 RID: 113077 RVA: 0x0096A697 File Offset: 0x00968897
		public static ULSEvent_ss eventRequestManagement_PingValidationFailedHigh
		{
			get
			{
				if (ULSEvent._eventRequestManagement_PingValidationFailedHigh == null)
				{
					ULSEvent._eventRequestManagement_PingValidationFailedHigh = new ULSEvent_ss(117141823U);
				}
				return ULSEvent._eventRequestManagement_PingValidationFailedHigh;
			}
		}

		// Token: 0x17008F43 RID: 36675
		// (get) Token: 0x0601B9B6 RID: 113078 RVA: 0x0096A6B4 File Offset: 0x009688B4
		public static ULSEvent_sss eventRequestManagement_PingValidationPassed
		{
			get
			{
				if (ULSEvent._eventRequestManagement_PingValidationPassed == null)
				{
					ULSEvent._eventRequestManagement_PingValidationPassed = new ULSEvent_sss(117141824U);
				}
				return ULSEvent._eventRequestManagement_PingValidationPassed;
			}
		}

		// Token: 0x17008F44 RID: 36676
		// (get) Token: 0x0601B9B7 RID: 113079 RVA: 0x0096A6D1 File Offset: 0x009688D1
		public static ULSEvent_s eventWSS_UsageTableExceededMaxBytes
		{
			get
			{
				if (ULSEvent._eventWSS_UsageTableExceededMaxBytes == null)
				{
					ULSEvent._eventWSS_UsageTableExceededMaxBytes = new ULSEvent_s(117141825U);
				}
				return ULSEvent._eventWSS_UsageTableExceededMaxBytes;
			}
		}

		// Token: 0x17008F45 RID: 36677
		// (get) Token: 0x0601B9B8 RID: 113080 RVA: 0x0096A6EE File Offset: 0x009688EE
		public static ULSEvent_ss eventWSS_ThrottlingSecondStage
		{
			get
			{
				if (ULSEvent._eventWSS_ThrottlingSecondStage == null)
				{
					ULSEvent._eventWSS_ThrottlingSecondStage = new ULSEvent_ss(117141826U);
				}
				return ULSEvent._eventWSS_ThrottlingSecondStage;
			}
		}

		// Token: 0x17008F46 RID: 36678
		// (get) Token: 0x0601B9B9 RID: 113081 RVA: 0x0096A70B File Offset: 0x0096890B
		public static ULSEvent_s eventWSS_CertificateValidationExceededThreshold
		{
			get
			{
				if (ULSEvent._eventWSS_CertificateValidationExceededThreshold == null)
				{
					ULSEvent._eventWSS_CertificateValidationExceededThreshold = new ULSEvent_s(117141827U);
				}
				return ULSEvent._eventWSS_CertificateValidationExceededThreshold;
			}
		}

		// Token: 0x17008F47 RID: 36679
		// (get) Token: 0x0601B9BA RID: 113082 RVA: 0x0096A728 File Offset: 0x00968928
		public static ULSEvent_ss eventWSSSqlServerFailoverDetected
		{
			get
			{
				if (ULSEvent._eventWSSSqlServerFailoverDetected == null)
				{
					ULSEvent._eventWSSSqlServerFailoverDetected = new ULSEvent_ss(117141828U);
				}
				return ULSEvent._eventWSSSqlServerFailoverDetected;
			}
		}

		// Token: 0x17008F48 RID: 36680
		// (get) Token: 0x0601B9BB RID: 113083 RVA: 0x0096A745 File Offset: 0x00968945
		public static ULSEvent_ss eventWSSSqlServerFailbackDetected
		{
			get
			{
				if (ULSEvent._eventWSSSqlServerFailbackDetected == null)
				{
					ULSEvent._eventWSSSqlServerFailbackDetected = new ULSEvent_ss(117141829U);
				}
				return ULSEvent._eventWSSSqlServerFailbackDetected;
			}
		}

		// Token: 0x17008F49 RID: 36681
		// (get) Token: 0x0601B9BC RID: 113084 RVA: 0x0096A762 File Offset: 0x00968962
		public static ULSEvent_s eventWSS_AuditSiteCollectionAdminAdded
		{
			get
			{
				if (ULSEvent._eventWSS_AuditSiteCollectionAdminAdded == null)
				{
					ULSEvent._eventWSS_AuditSiteCollectionAdminAdded = new ULSEvent_s(117141830U);
				}
				return ULSEvent._eventWSS_AuditSiteCollectionAdminAdded;
			}
		}

		// Token: 0x17008F4A RID: 36682
		// (get) Token: 0x0601B9BD RID: 113085 RVA: 0x0096A77F File Offset: 0x0096897F
		public static ULSEvent_s eventWSS_AuditSiteCollectionAdminRemoved
		{
			get
			{
				if (ULSEvent._eventWSS_AuditSiteCollectionAdminRemoved == null)
				{
					ULSEvent._eventWSS_AuditSiteCollectionAdminRemoved = new ULSEvent_s(117141831U);
				}
				return ULSEvent._eventWSS_AuditSiteCollectionAdminRemoved;
			}
		}

		// Token: 0x17008F4B RID: 36683
		// (get) Token: 0x0601B9BE RID: 113086 RVA: 0x0096A79C File Offset: 0x0096899C
		public static ULSEvent_s eventWSS_AuditSiteCollectionCreated
		{
			get
			{
				if (ULSEvent._eventWSS_AuditSiteCollectionCreated == null)
				{
					ULSEvent._eventWSS_AuditSiteCollectionCreated = new ULSEvent_s(117141832U);
				}
				return ULSEvent._eventWSS_AuditSiteCollectionCreated;
			}
		}

		// Token: 0x17008F4C RID: 36684
		// (get) Token: 0x0601B9BF RID: 113087 RVA: 0x0096A7B9 File Offset: 0x009689B9
		public static ULSEvent_s eventWSS_AuditSiteCollectionAdminChangeRequested
		{
			get
			{
				if (ULSEvent._eventWSS_AuditSiteCollectionAdminChangeRequested == null)
				{
					ULSEvent._eventWSS_AuditSiteCollectionAdminChangeRequested = new ULSEvent_s(117141833U);
				}
				return ULSEvent._eventWSS_AuditSiteCollectionAdminChangeRequested;
			}
		}

		// Token: 0x17008F4D RID: 36685
		// (get) Token: 0x0601B9C0 RID: 113088 RVA: 0x0096A7D6 File Offset: 0x009689D6
		public static ULSEvent_s eventWSS_AuditSiteCollectionCreationRequested
		{
			get
			{
				if (ULSEvent._eventWSS_AuditSiteCollectionCreationRequested == null)
				{
					ULSEvent._eventWSS_AuditSiteCollectionCreationRequested = new ULSEvent_s(117141834U);
				}
				return ULSEvent._eventWSS_AuditSiteCollectionCreationRequested;
			}
		}

		// Token: 0x17008F4E RID: 36686
		// (get) Token: 0x0601B9C1 RID: 113089 RVA: 0x0096A7F3 File Offset: 0x009689F3
		public static ULSEvent_s eventWSS_FailedToLoadAssemblyWithDifferentGrantSet
		{
			get
			{
				if (ULSEvent._eventWSS_FailedToLoadAssemblyWithDifferentGrantSet == null)
				{
					ULSEvent._eventWSS_FailedToLoadAssemblyWithDifferentGrantSet = new ULSEvent_s(117141835U);
				}
				return ULSEvent._eventWSS_FailedToLoadAssemblyWithDifferentGrantSet;
			}
		}

		// Token: 0x17008F4F RID: 36687
		// (get) Token: 0x0601B9C2 RID: 113090 RVA: 0x0096A810 File Offset: 0x00968A10
		public static ULSEvent_ss eventWSS_AntivirusFailure
		{
			get
			{
				if (ULSEvent._eventWSS_AntivirusFailure == null)
				{
					ULSEvent._eventWSS_AntivirusFailure = new ULSEvent_ss(117141836U);
				}
				return ULSEvent._eventWSS_AntivirusFailure;
			}
		}

		// Token: 0x17008F50 RID: 36688
		// (get) Token: 0x0601B9C3 RID: 113091 RVA: 0x0096A82D File Offset: 0x00968A2D
		public static ULSEvent_ssss eventWSS_LicenseRenewalTimerJobExecutionFailed
		{
			get
			{
				if (ULSEvent._eventWSS_LicenseRenewalTimerJobExecutionFailed == null)
				{
					ULSEvent._eventWSS_LicenseRenewalTimerJobExecutionFailed = new ULSEvent_ssss(117141837U);
				}
				return ULSEvent._eventWSS_LicenseRenewalTimerJobExecutionFailed;
			}
		}

		// Token: 0x17008F51 RID: 36689
		// (get) Token: 0x0601B9C4 RID: 113092 RVA: 0x0096A84A File Offset: 0x00968A4A
		public static ULSEvent_sss eventWSS_AppStateSyncTimerJobExecutionFailed
		{
			get
			{
				if (ULSEvent._eventWSS_AppStateSyncTimerJobExecutionFailed == null)
				{
					ULSEvent._eventWSS_AppStateSyncTimerJobExecutionFailed = new ULSEvent_sss(117141838U);
				}
				return ULSEvent._eventWSS_AppStateSyncTimerJobExecutionFailed;
			}
		}

		// Token: 0x17008F52 RID: 36690
		// (get) Token: 0x0601B9C5 RID: 113093 RVA: 0x0096A867 File Offset: 0x00968A67
		public static ULSEvent_sss eventWSS_FastRevocationTimerJobExecutionFailed
		{
			get
			{
				if (ULSEvent._eventWSS_FastRevocationTimerJobExecutionFailed == null)
				{
					ULSEvent._eventWSS_FastRevocationTimerJobExecutionFailed = new ULSEvent_sss(117141839U);
				}
				return ULSEvent._eventWSS_FastRevocationTimerJobExecutionFailed;
			}
		}

		// Token: 0x17008F53 RID: 36691
		// (get) Token: 0x0601B9C6 RID: 113094 RVA: 0x0096A884 File Offset: 0x00968A84
		public static ULSEvent_sss eventWSS_InternalAppStateSyncTimerJobExecutionFailed
		{
			get
			{
				if (ULSEvent._eventWSS_InternalAppStateSyncTimerJobExecutionFailed == null)
				{
					ULSEvent._eventWSS_InternalAppStateSyncTimerJobExecutionFailed = new ULSEvent_sss(117141840U);
				}
				return ULSEvent._eventWSS_InternalAppStateSyncTimerJobExecutionFailed;
			}
		}

		// Token: 0x17008F54 RID: 36692
		// (get) Token: 0x0601B9C7 RID: 113095 RVA: 0x0096A8A1 File Offset: 0x00968AA1
		public static ULSEvent_s eventWSS_DistributedCacheHostIsDown
		{
			get
			{
				if (ULSEvent._eventWSS_DistributedCacheHostIsDown == null)
				{
					ULSEvent._eventWSS_DistributedCacheHostIsDown = new ULSEvent_s(117141841U);
				}
				return ULSEvent._eventWSS_DistributedCacheHostIsDown;
			}
		}

		// Token: 0x17008F55 RID: 36693
		// (get) Token: 0x0601B9C8 RID: 113096 RVA: 0x0096A8BE File Offset: 0x00968ABE
		public static ULSEvent_s eventWSS_DistributedCacheItemsEviction
		{
			get
			{
				if (ULSEvent._eventWSS_DistributedCacheItemsEviction == null)
				{
					ULSEvent._eventWSS_DistributedCacheItemsEviction = new ULSEvent_s(117141842U);
				}
				return ULSEvent._eventWSS_DistributedCacheItemsEviction;
			}
		}

		// Token: 0x17008F56 RID: 36694
		// (get) Token: 0x0601B9C9 RID: 113097 RVA: 0x0096A8DB File Offset: 0x00968ADB
		public static ULSEvent_s eventWSS_DistributedCacheItemsWillSoonEvict
		{
			get
			{
				if (ULSEvent._eventWSS_DistributedCacheItemsWillSoonEvict == null)
				{
					ULSEvent._eventWSS_DistributedCacheItemsWillSoonEvict = new ULSEvent_s(117141843U);
				}
				return ULSEvent._eventWSS_DistributedCacheItemsWillSoonEvict;
			}
		}

		// Token: 0x17008F57 RID: 36695
		// (get) Token: 0x0601B9CA RID: 113098 RVA: 0x0096A8F8 File Offset: 0x00968AF8
		public static ULSEvent_sss eventAppLifecycle_SecretRollFailed
		{
			get
			{
				if (ULSEvent._eventAppLifecycle_SecretRollFailed == null)
				{
					ULSEvent._eventAppLifecycle_SecretRollFailed = new ULSEvent_sss(117141844U);
				}
				return ULSEvent._eventAppLifecycle_SecretRollFailed;
			}
		}

		// Token: 0x17008F58 RID: 36696
		// (get) Token: 0x0601B9CB RID: 113099 RVA: 0x0096A915 File Offset: 0x00968B15
		public static ULSEvent_s eventWSS_ContextTokenRequestFailed
		{
			get
			{
				if (ULSEvent._eventWSS_ContextTokenRequestFailed == null)
				{
					ULSEvent._eventWSS_ContextTokenRequestFailed = new ULSEvent_s(117141845U);
				}
				return ULSEvent._eventWSS_ContextTokenRequestFailed;
			}
		}

		// Token: 0x17008F59 RID: 36697
		// (get) Token: 0x0601B9CC RID: 113100 RVA: 0x0096A932 File Offset: 0x00968B32
		public static ULSEvent_ss eventSPSQLLatencyProvider_Failures
		{
			get
			{
				if (ULSEvent._eventSPSQLLatencyProvider_Failures == null)
				{
					ULSEvent._eventSPSQLLatencyProvider_Failures = new ULSEvent_ss(117141846U);
				}
				return ULSEvent._eventSPSQLLatencyProvider_Failures;
			}
		}

		// Token: 0x17008F5A RID: 36698
		// (get) Token: 0x0601B9CD RID: 113101 RVA: 0x0096A94F File Offset: 0x00968B4F
		public static ULSEvent_ss eventSPSQLLatencyProvider_Latency
		{
			get
			{
				if (ULSEvent._eventSPSQLLatencyProvider_Latency == null)
				{
					ULSEvent._eventSPSQLLatencyProvider_Latency = new ULSEvent_ss(117141847U);
				}
				return ULSEvent._eventSPSQLLatencyProvider_Latency;
			}
		}

		// Token: 0x17008F5B RID: 36699
		// (get) Token: 0x0601B9CE RID: 113102 RVA: 0x0096A96C File Offset: 0x00968B6C
		public static ULSEvent_s eventWSSSiteCreationResult
		{
			get
			{
				if (ULSEvent._eventWSSSiteCreationResult == null)
				{
					ULSEvent._eventWSSSiteCreationResult = new ULSEvent_s(117141848U);
				}
				return ULSEvent._eventWSSSiteCreationResult;
			}
		}

		// Token: 0x17008F5C RID: 36700
		// (get) Token: 0x0601B9CF RID: 113103 RVA: 0x0096A989 File Offset: 0x00968B89
		public static ULSEvent_ eventWSS_WnsNotificationFailure
		{
			get
			{
				if (ULSEvent._eventWSS_WnsNotificationFailure == null)
				{
					ULSEvent._eventWSS_WnsNotificationFailure = new ULSEvent_(117141849U);
				}
				return ULSEvent._eventWSS_WnsNotificationFailure;
			}
		}

		// Token: 0x17008F5D RID: 36701
		// (get) Token: 0x0601B9D0 RID: 113104 RVA: 0x0096A9A6 File Offset: 0x00968BA6
		public static ULSEvent_sss eventWSS_ScanFailureOnFile
		{
			get
			{
				if (ULSEvent._eventWSS_ScanFailureOnFile == null)
				{
					ULSEvent._eventWSS_ScanFailureOnFile = new ULSEvent_sss(117141850U);
				}
				return ULSEvent._eventWSS_ScanFailureOnFile;
			}
		}

		// Token: 0x17008F5E RID: 36702
		// (get) Token: 0x0601B9D1 RID: 113105 RVA: 0x0096A9C3 File Offset: 0x00968BC3
		public static ULSEvent_s eventAuthentication_TokenRefreshFailed_EventId_8347
		{
			get
			{
				if (ULSEvent._eventAuthentication_TokenRefreshFailed_EventId_8347 == null)
				{
					ULSEvent._eventAuthentication_TokenRefreshFailed_EventId_8347 = new ULSEvent_s(117141851U);
				}
				return ULSEvent._eventAuthentication_TokenRefreshFailed_EventId_8347;
			}
		}

		// Token: 0x17008F5F RID: 36703
		// (get) Token: 0x0601B9D2 RID: 113106 RVA: 0x0096A9E0 File Offset: 0x00968BE0
		public static ULSEvent_sis eventSiteVersionUpgradedWithErrors
		{
			get
			{
				if (ULSEvent._eventSiteVersionUpgradedWithErrors == null)
				{
					ULSEvent._eventSiteVersionUpgradedWithErrors = new ULSEvent_sis(117141852U);
				}
				return ULSEvent._eventSiteVersionUpgradedWithErrors;
			}
		}

		// Token: 0x17008F60 RID: 36704
		// (get) Token: 0x0601B9D3 RID: 113107 RVA: 0x0096A9FD File Offset: 0x00968BFD
		public static ULSEvent_sis eventSiteVersionUpgradedWithSuccess
		{
			get
			{
				if (ULSEvent._eventSiteVersionUpgradedWithSuccess == null)
				{
					ULSEvent._eventSiteVersionUpgradedWithSuccess = new ULSEvent_sis(117141853U);
				}
				return ULSEvent._eventSiteVersionUpgradedWithSuccess;
			}
		}

		// Token: 0x17008F61 RID: 36705
		// (get) Token: 0x0601B9D4 RID: 113108 RVA: 0x0096AA1A File Offset: 0x00968C1A
		public static ULSEvent_ss eventAuthentication_CookieSignatureValidationFailed
		{
			get
			{
				if (ULSEvent._eventAuthentication_CookieSignatureValidationFailed == null)
				{
					ULSEvent._eventAuthentication_CookieSignatureValidationFailed = new ULSEvent_ss(117141854U);
				}
				return ULSEvent._eventAuthentication_CookieSignatureValidationFailed;
			}
		}

		// Token: 0x17008F62 RID: 36706
		// (get) Token: 0x0601B9D5 RID: 113109 RVA: 0x0096AA37 File Offset: 0x00968C37
		public static ULSEvent_s eventAuthentication_FederatedDirectoryOperationFailed
		{
			get
			{
				if (ULSEvent._eventAuthentication_FederatedDirectoryOperationFailed == null)
				{
					ULSEvent._eventAuthentication_FederatedDirectoryOperationFailed = new ULSEvent_s(117141855U);
				}
				return ULSEvent._eventAuthentication_FederatedDirectoryOperationFailed;
			}
		}

		// Token: 0x17008F63 RID: 36707
		// (get) Token: 0x0601B9D6 RID: 113110 RVA: 0x0096AA54 File Offset: 0x00968C54
		public static ULSEvent_s eventAuthorization_DynamicClaimsCheckTimeout
		{
			get
			{
				if (ULSEvent._eventAuthorization_DynamicClaimsCheckTimeout == null)
				{
					ULSEvent._eventAuthorization_DynamicClaimsCheckTimeout = new ULSEvent_s(117141856U);
				}
				return ULSEvent._eventAuthorization_DynamicClaimsCheckTimeout;
			}
		}

		// Token: 0x17008F64 RID: 36708
		// (get) Token: 0x0601B9D7 RID: 113111 RVA: 0x0096AA71 File Offset: 0x00968C71
		public static ULSEvent_s eventAuthorization_DynamicClaimsCheckFailure
		{
			get
			{
				if (ULSEvent._eventAuthorization_DynamicClaimsCheckFailure == null)
				{
					ULSEvent._eventAuthorization_DynamicClaimsCheckFailure = new ULSEvent_s(117141857U);
				}
				return ULSEvent._eventAuthorization_DynamicClaimsCheckFailure;
			}
		}

		// Token: 0x17008F65 RID: 36709
		// (get) Token: 0x0601B9D8 RID: 113112 RVA: 0x0096AA8E File Offset: 0x00968C8E
		public static ULSEvent_s eventAuthorization_ClaimMapCacheInitFailure
		{
			get
			{
				if (ULSEvent._eventAuthorization_ClaimMapCacheInitFailure == null)
				{
					ULSEvent._eventAuthorization_ClaimMapCacheInitFailure = new ULSEvent_s(117141858U);
				}
				return ULSEvent._eventAuthorization_ClaimMapCacheInitFailure;
			}
		}

		// Token: 0x17008F66 RID: 36710
		// (get) Token: 0x0601B9D9 RID: 113113 RVA: 0x0096AAAB File Offset: 0x00968CAB
		public static ULSEvent_ssx eventAuthorization_DynamicClaimsInitFailure
		{
			get
			{
				if (ULSEvent._eventAuthorization_DynamicClaimsInitFailure == null)
				{
					ULSEvent._eventAuthorization_DynamicClaimsInitFailure = new ULSEvent_ssx(117141859U);
				}
				return ULSEvent._eventAuthorization_DynamicClaimsInitFailure;
			}
		}

		// Token: 0x17008F67 RID: 36711
		// (get) Token: 0x0601B9DA RID: 113114 RVA: 0x0096AAC8 File Offset: 0x00968CC8
		public static ULSEvent_ssxsis eventProcessBoot
		{
			get
			{
				if (ULSEvent._eventProcessBoot == null)
				{
					ULSEvent._eventProcessBoot = new ULSEvent_ssxsis(117141860U);
				}
				return ULSEvent._eventProcessBoot;
			}
		}

		// Token: 0x17008F68 RID: 36712
		// (get) Token: 0x0601B9DB RID: 113115 RVA: 0x0096AAE5 File Offset: 0x00968CE5
		public static ULSEvent_DD eventCPUSpike
		{
			get
			{
				if (ULSEvent._eventCPUSpike == null)
				{
					ULSEvent._eventCPUSpike = new ULSEvent_DD(117141861U);
				}
				return ULSEvent._eventCPUSpike;
			}
		}

		// Token: 0x17008F69 RID: 36713
		// (get) Token: 0x0601B9DC RID: 113116 RVA: 0x0096AB02 File Offset: 0x00968D02
		public static ULSEvent_s eventAuth_Assert
		{
			get
			{
				if (ULSEvent._eventAuth_Assert == null)
				{
					ULSEvent._eventAuth_Assert = new ULSEvent_s(117141862U);
				}
				return ULSEvent._eventAuth_Assert;
			}
		}

		// Token: 0x17008F6A RID: 36714
		// (get) Token: 0x0601B9DD RID: 113117 RVA: 0x0096AB1F File Offset: 0x00968D1F
		public static ULSEvent_s eventAuthentication_SecurityTokenServiceTimedOut
		{
			get
			{
				if (ULSEvent._eventAuthentication_SecurityTokenServiceTimedOut == null)
				{
					ULSEvent._eventAuthentication_SecurityTokenServiceTimedOut = new ULSEvent_s(117141863U);
				}
				return ULSEvent._eventAuthentication_SecurityTokenServiceTimedOut;
			}
		}

		// Token: 0x17008F6B RID: 36715
		// (get) Token: 0x0601B9DE RID: 113118 RVA: 0x0096AB3C File Offset: 0x00968D3C
		public static ULSEvent_ss eventWSS_ScanAllZeroFile
		{
			get
			{
				if (ULSEvent._eventWSS_ScanAllZeroFile == null)
				{
					ULSEvent._eventWSS_ScanAllZeroFile = new ULSEvent_ss(117141864U);
				}
				return ULSEvent._eventWSS_ScanAllZeroFile;
			}
		}

		// Token: 0x17008F6C RID: 36716
		// (get) Token: 0x0601B9DF RID: 113119 RVA: 0x0096AB59 File Offset: 0x00968D59
		public static ULSEvent_sxs eventSPFarmUpdate
		{
			get
			{
				if (ULSEvent._eventSPFarmUpdate == null)
				{
					ULSEvent._eventSPFarmUpdate = new ULSEvent_sxs(117141865U);
				}
				return ULSEvent._eventSPFarmUpdate;
			}
		}

		// Token: 0x17008F6D RID: 36717
		// (get) Token: 0x0601B9E0 RID: 113120 RVA: 0x0096AB76 File Offset: 0x00968D76
		public static ULSEvent_sxs eventSPConfigurationDatabaseUpdate
		{
			get
			{
				if (ULSEvent._eventSPConfigurationDatabaseUpdate == null)
				{
					ULSEvent._eventSPConfigurationDatabaseUpdate = new ULSEvent_sxs(117141866U);
				}
				return ULSEvent._eventSPConfigurationDatabaseUpdate;
			}
		}

		// Token: 0x17008F6E RID: 36718
		// (get) Token: 0x0601B9E1 RID: 113121 RVA: 0x0096AB93 File Offset: 0x00968D93
		public static ULSEvent_sxs eventSPWebApplicationUpdate
		{
			get
			{
				if (ULSEvent._eventSPWebApplicationUpdate == null)
				{
					ULSEvent._eventSPWebApplicationUpdate = new ULSEvent_sxs(117141867U);
				}
				return ULSEvent._eventSPWebApplicationUpdate;
			}
		}

		// Token: 0x17008F6F RID: 36719
		// (get) Token: 0x0601B9E2 RID: 113122 RVA: 0x0096ABB0 File Offset: 0x00968DB0
		public static ULSEvent_sxs eventSPContentDatabaseUpdate
		{
			get
			{
				if (ULSEvent._eventSPContentDatabaseUpdate == null)
				{
					ULSEvent._eventSPContentDatabaseUpdate = new ULSEvent_sxs(117141868U);
				}
				return ULSEvent._eventSPContentDatabaseUpdate;
			}
		}

		// Token: 0x17008F70 RID: 36720
		// (get) Token: 0x0601B9E3 RID: 113123 RVA: 0x0096ABCD File Offset: 0x00968DCD
		public static ULSEvent_s eventABSBlobContainerMismatch
		{
			get
			{
				if (ULSEvent._eventABSBlobContainerMismatch == null)
				{
					ULSEvent._eventABSBlobContainerMismatch = new ULSEvent_s(117141869U);
				}
				return ULSEvent._eventABSBlobContainerMismatch;
			}
		}

		// Token: 0x17008F71 RID: 36721
		// (get) Token: 0x0601B9E4 RID: 113124 RVA: 0x0096ABEA File Offset: 0x00968DEA
		public static ULSEvent_sss eventWSSAzureLoginFailed
		{
			get
			{
				if (ULSEvent._eventWSSAzureLoginFailed == null)
				{
					ULSEvent._eventWSSAzureLoginFailed = new ULSEvent_sss(117141870U);
				}
				return ULSEvent._eventWSSAzureLoginFailed;
			}
		}

		// Token: 0x17008F72 RID: 36722
		// (get) Token: 0x0601B9E5 RID: 113125 RVA: 0x0096AC07 File Offset: 0x00968E07
		public static ULSEvent_s eventAlwaysOnFeatureOff
		{
			get
			{
				if (ULSEvent._eventAlwaysOnFeatureOff == null)
				{
					ULSEvent._eventAlwaysOnFeatureOff = new ULSEvent_s(117141871U);
				}
				return ULSEvent._eventAlwaysOnFeatureOff;
			}
		}

		// Token: 0x17008F73 RID: 36723
		// (get) Token: 0x0601B9E6 RID: 113126 RVA: 0x0096AC24 File Offset: 0x00968E24
		public static ULSEvent_s eventAlwaysOffFeatureOn
		{
			get
			{
				if (ULSEvent._eventAlwaysOffFeatureOn == null)
				{
					ULSEvent._eventAlwaysOffFeatureOn = new ULSEvent_s(117141872U);
				}
				return ULSEvent._eventAlwaysOffFeatureOn;
			}
		}

		// Token: 0x17008F74 RID: 36724
		// (get) Token: 0x0601B9E7 RID: 113127 RVA: 0x0096AC41 File Offset: 0x00968E41
		public static ULSEvent_s eventBlockSyncClient_NullObject
		{
			get
			{
				if (ULSEvent._eventBlockSyncClient_NullObject == null)
				{
					ULSEvent._eventBlockSyncClient_NullObject = new ULSEvent_s(117141873U);
				}
				return ULSEvent._eventBlockSyncClient_NullObject;
			}
		}

		// Token: 0x17008F75 RID: 36725
		// (get) Token: 0x0601B9E8 RID: 113128 RVA: 0x0096AC5E File Offset: 0x00968E5E
		public static ULSEvent_s eventBlockSyncClient_NoDomainGuid
		{
			get
			{
				if (ULSEvent._eventBlockSyncClient_NoDomainGuid == null)
				{
					ULSEvent._eventBlockSyncClient_NoDomainGuid = new ULSEvent_s(117141874U);
				}
				return ULSEvent._eventBlockSyncClient_NoDomainGuid;
			}
		}

		// Token: 0x17008F76 RID: 36726
		// (get) Token: 0x0601B9E9 RID: 113129 RVA: 0x0096AC7B File Offset: 0x00968E7B
		public static ULSEvent_sxss eventGCFullApproaching
		{
			get
			{
				if (ULSEvent._eventGCFullApproaching == null)
				{
					ULSEvent._eventGCFullApproaching = new ULSEvent_sxss(117141875U);
				}
				return ULSEvent._eventGCFullApproaching;
			}
		}

		// Token: 0x17008F77 RID: 36727
		// (get) Token: 0x0601B9EA RID: 113130 RVA: 0x0096AC98 File Offset: 0x00968E98
		public static ULSEvent_sxsss eventGCFullPrepCompleted
		{
			get
			{
				if (ULSEvent._eventGCFullPrepCompleted == null)
				{
					ULSEvent._eventGCFullPrepCompleted = new ULSEvent_sxsss(117141876U);
				}
				return ULSEvent._eventGCFullPrepCompleted;
			}
		}

		// Token: 0x17008F78 RID: 36728
		// (get) Token: 0x0601B9EB RID: 113131 RVA: 0x0096ACB5 File Offset: 0x00968EB5
		public static ULSEvent_sxss eventGCFullStarting
		{
			get
			{
				if (ULSEvent._eventGCFullStarting == null)
				{
					ULSEvent._eventGCFullStarting = new ULSEvent_sxss(117141877U);
				}
				return ULSEvent._eventGCFullStarting;
			}
		}

		// Token: 0x17008F79 RID: 36729
		// (get) Token: 0x0601B9EC RID: 113132 RVA: 0x0096ACD2 File Offset: 0x00968ED2
		public static ULSEvent_sxssss eventGCFullCompleted
		{
			get
			{
				if (ULSEvent._eventGCFullCompleted == null)
				{
					ULSEvent._eventGCFullCompleted = new ULSEvent_sxssss(117141878U);
				}
				return ULSEvent._eventGCFullCompleted;
			}
		}

		// Token: 0x17008F7A RID: 36730
		// (get) Token: 0x0601B9ED RID: 113133 RVA: 0x0096ACEF File Offset: 0x00968EEF
		public static ULSEvent_sxss eventGCFullTriggeredPrematurely
		{
			get
			{
				if (ULSEvent._eventGCFullTriggeredPrematurely == null)
				{
					ULSEvent._eventGCFullTriggeredPrematurely = new ULSEvent_sxss(117141879U);
				}
				return ULSEvent._eventGCFullTriggeredPrematurely;
			}
		}

		// Token: 0x17008F7B RID: 36731
		// (get) Token: 0x0601B9EE RID: 113134 RVA: 0x0096AD0C File Offset: 0x00968F0C
		public static ULSEvent_s eventWSS_Irm_IpcClient_HrInitTemplateList_RmsConnectionInfo
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_IpcClient_HrInitTemplateList_RmsConnectionInfo == null)
				{
					ULSEvent._eventWSS_Irm_IpcClient_HrInitTemplateList_RmsConnectionInfo = new ULSEvent_s(117141880U);
				}
				return ULSEvent._eventWSS_Irm_IpcClient_HrInitTemplateList_RmsConnectionInfo;
			}
		}

		// Token: 0x17008F7C RID: 36732
		// (get) Token: 0x0601B9EF RID: 113135 RVA: 0x0096AD29 File Offset: 0x00968F29
		public static ULSEvent_ eventWSS_Irm_IpcClient_HrInitTemplateList_SetCertificateContext
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_IpcClient_HrInitTemplateList_SetCertificateContext == null)
				{
					ULSEvent._eventWSS_Irm_IpcClient_HrInitTemplateList_SetCertificateContext = new ULSEvent_(117141881U);
				}
				return ULSEvent._eventWSS_Irm_IpcClient_HrInitTemplateList_SetCertificateContext;
			}
		}

		// Token: 0x17008F7D RID: 36733
		// (get) Token: 0x0601B9F0 RID: 113136 RVA: 0x0096AD46 File Offset: 0x00968F46
		public static ULSEvent_x eventWSS_Irm_IpcClient_HrInitTemplateList_GetTemplateList_Online
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_IpcClient_HrInitTemplateList_GetTemplateList_Online == null)
				{
					ULSEvent._eventWSS_Irm_IpcClient_HrInitTemplateList_GetTemplateList_Online = new ULSEvent_x(117141882U);
				}
				return ULSEvent._eventWSS_Irm_IpcClient_HrInitTemplateList_GetTemplateList_Online;
			}
		}

		// Token: 0x17008F7E RID: 36734
		// (get) Token: 0x0601B9F1 RID: 113137 RVA: 0x0096AD63 File Offset: 0x00968F63
		public static ULSEvent_x eventWSS_Irm_IpcClient_HrInitTemplateList_Stop
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_IpcClient_HrInitTemplateList_Stop == null)
				{
					ULSEvent._eventWSS_Irm_IpcClient_HrInitTemplateList_Stop = new ULSEvent_x(117141883U);
				}
				return ULSEvent._eventWSS_Irm_IpcClient_HrInitTemplateList_Stop;
			}
		}

		// Token: 0x17008F7F RID: 36735
		// (get) Token: 0x0601B9F2 RID: 113138 RVA: 0x0096AD80 File Offset: 0x00968F80
		public static ULSEvent_sssx eventWSS_Irm_Client_HrInitSignedIL_IpcCreateLicenseFromTemplateID
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_IpcCreateLicenseFromTemplateID == null)
				{
					ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_IpcCreateLicenseFromTemplateID = new ULSEvent_sssx(117141884U);
				}
				return ULSEvent._eventWSS_Irm_Client_HrInitSignedIL_IpcCreateLicenseFromTemplateID;
			}
		}

		// Token: 0x17008F80 RID: 36736
		// (get) Token: 0x0601B9F3 RID: 113139 RVA: 0x0096AD9D File Offset: 0x00968F9D
		public static ULSEvent_s eventSPFD_AADError
		{
			get
			{
				if (ULSEvent._eventSPFD_AADError == null)
				{
					ULSEvent._eventSPFD_AADError = new ULSEvent_s(117141885U);
				}
				return ULSEvent._eventSPFD_AADError;
			}
		}

		// Token: 0x17008F81 RID: 36737
		// (get) Token: 0x0601B9F4 RID: 113140 RVA: 0x0096ADBA File Offset: 0x00968FBA
		public static ULSEvent_s eventSPFD_AADAuthorizationError
		{
			get
			{
				if (ULSEvent._eventSPFD_AADAuthorizationError == null)
				{
					ULSEvent._eventSPFD_AADAuthorizationError = new ULSEvent_s(117141886U);
				}
				return ULSEvent._eventSPFD_AADAuthorizationError;
			}
		}

		// Token: 0x17008F82 RID: 36738
		// (get) Token: 0x0601B9F5 RID: 113141 RVA: 0x0096ADD7 File Offset: 0x00968FD7
		public static ULSEvent_s eventSPFD_AADAuthenticationError
		{
			get
			{
				if (ULSEvent._eventSPFD_AADAuthenticationError == null)
				{
					ULSEvent._eventSPFD_AADAuthenticationError = new ULSEvent_s(117141887U);
				}
				return ULSEvent._eventSPFD_AADAuthenticationError;
			}
		}

		// Token: 0x17008F83 RID: 36739
		// (get) Token: 0x0601B9F6 RID: 113142 RVA: 0x0096ADF4 File Offset: 0x00968FF4
		public static ULSEvent_s eventSPFD_FDError
		{
			get
			{
				if (ULSEvent._eventSPFD_FDError == null)
				{
					ULSEvent._eventSPFD_FDError = new ULSEvent_s(117141888U);
				}
				return ULSEvent._eventSPFD_FDError;
			}
		}

		// Token: 0x17008F84 RID: 36740
		// (get) Token: 0x0601B9F7 RID: 113143 RVA: 0x0096AE11 File Offset: 0x00969011
		public static ULSEvent_s eventSPFD_Timeout_ReadApi
		{
			get
			{
				if (ULSEvent._eventSPFD_Timeout_ReadApi == null)
				{
					ULSEvent._eventSPFD_Timeout_ReadApi = new ULSEvent_s(117141889U);
				}
				return ULSEvent._eventSPFD_Timeout_ReadApi;
			}
		}

		// Token: 0x17008F85 RID: 36741
		// (get) Token: 0x0601B9F8 RID: 113144 RVA: 0x0096AE2E File Offset: 0x0096902E
		public static ULSEvent_s eventSPFD_Throttled_ReadApi
		{
			get
			{
				if (ULSEvent._eventSPFD_Throttled_ReadApi == null)
				{
					ULSEvent._eventSPFD_Throttled_ReadApi = new ULSEvent_s(117141890U);
				}
				return ULSEvent._eventSPFD_Throttled_ReadApi;
			}
		}

		// Token: 0x17008F86 RID: 36742
		// (get) Token: 0x0601B9F9 RID: 113145 RVA: 0x0096AE4B File Offset: 0x0096904B
		public static ULSEvent_s eventSPFD_Timeout_LinkCheck
		{
			get
			{
				if (ULSEvent._eventSPFD_Timeout_LinkCheck == null)
				{
					ULSEvent._eventSPFD_Timeout_LinkCheck = new ULSEvent_s(117141891U);
				}
				return ULSEvent._eventSPFD_Timeout_LinkCheck;
			}
		}

		// Token: 0x17008F87 RID: 36743
		// (get) Token: 0x0601B9FA RID: 113146 RVA: 0x0096AE68 File Offset: 0x00969068
		public static ULSEvent_s eventSPFD_Throttled_LinkCheck
		{
			get
			{
				if (ULSEvent._eventSPFD_Throttled_LinkCheck == null)
				{
					ULSEvent._eventSPFD_Throttled_LinkCheck = new ULSEvent_s(117141892U);
				}
				return ULSEvent._eventSPFD_Throttled_LinkCheck;
			}
		}

		// Token: 0x17008F88 RID: 36744
		// (get) Token: 0x0601B9FB RID: 113147 RVA: 0x0096AE85 File Offset: 0x00969085
		public static ULSEvent_ssss eventWSS_SpUxGetPolicyTipError
		{
			get
			{
				if (ULSEvent._eventWSS_SpUxGetPolicyTipError == null)
				{
					ULSEvent._eventWSS_SpUxGetPolicyTipError = new ULSEvent_ssss(117141893U);
				}
				return ULSEvent._eventWSS_SpUxGetPolicyTipError;
			}
		}

		// Token: 0x17008F89 RID: 36745
		// (get) Token: 0x0601B9FC RID: 113148 RVA: 0x0096AEA2 File Offset: 0x009690A2
		public static ULSEvent_ssss eventWSS_SpUxOverridePolicyTipError
		{
			get
			{
				if (ULSEvent._eventWSS_SpUxOverridePolicyTipError == null)
				{
					ULSEvent._eventWSS_SpUxOverridePolicyTipError = new ULSEvent_ssss(117141894U);
				}
				return ULSEvent._eventWSS_SpUxOverridePolicyTipError;
			}
		}

		// Token: 0x17008F8A RID: 36746
		// (get) Token: 0x0601B9FD RID: 113149 RVA: 0x0096AEBF File Offset: 0x009690BF
		public static ULSEvent_x eventWSS_Irm_HrGetRmsTemplates_GetSubscriptionCertServerUrl
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrGetRmsTemplates_GetSubscriptionCertServerUrl == null)
				{
					ULSEvent._eventWSS_Irm_HrGetRmsTemplates_GetSubscriptionCertServerUrl = new ULSEvent_x(117141895U);
				}
				return ULSEvent._eventWSS_Irm_HrGetRmsTemplates_GetSubscriptionCertServerUrl;
			}
		}

		// Token: 0x17008F8B RID: 36747
		// (get) Token: 0x0601B9FE RID: 113150 RVA: 0x0096AEDC File Offset: 0x009690DC
		public static ULSEvent_ eventWSS_Irm_HrGetRmsTemplates_SubscriptionCertServerUrlEmpty
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrGetRmsTemplates_SubscriptionCertServerUrlEmpty == null)
				{
					ULSEvent._eventWSS_Irm_HrGetRmsTemplates_SubscriptionCertServerUrlEmpty = new ULSEvent_(117141896U);
				}
				return ULSEvent._eventWSS_Irm_HrGetRmsTemplates_SubscriptionCertServerUrlEmpty;
			}
		}

		// Token: 0x17008F8C RID: 36748
		// (get) Token: 0x0601B9FF RID: 113151 RVA: 0x0096AEF9 File Offset: 0x009690F9
		public static ULSEvent_s eventWSS_Irm_HrGetRmsTemplates_EnsureClientForSubscription
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrGetRmsTemplates_EnsureClientForSubscription == null)
				{
					ULSEvent._eventWSS_Irm_HrGetRmsTemplates_EnsureClientForSubscription = new ULSEvent_s(117141897U);
				}
				return ULSEvent._eventWSS_Irm_HrGetRmsTemplates_EnsureClientForSubscription;
			}
		}

		// Token: 0x17008F8D RID: 36749
		// (get) Token: 0x0601BA00 RID: 113152 RVA: 0x0096AF16 File Offset: 0x00969116
		public static ULSEvent_x eventWSS_Irm_HrGetRmsTemplates_GetIrmIpcClientFailed
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrGetRmsTemplates_GetIrmIpcClientFailed == null)
				{
					ULSEvent._eventWSS_Irm_HrGetRmsTemplates_GetIrmIpcClientFailed = new ULSEvent_x(117141898U);
				}
				return ULSEvent._eventWSS_Irm_HrGetRmsTemplates_GetIrmIpcClientFailed;
			}
		}

		// Token: 0x17008F8E RID: 36750
		// (get) Token: 0x0601BA01 RID: 113153 RVA: 0x0096AF33 File Offset: 0x00969133
		public static ULSEvent_x eventWSS_Irm_HrGetRmsTemplates_InitTemplateListFailed
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrGetRmsTemplates_InitTemplateListFailed == null)
				{
					ULSEvent._eventWSS_Irm_HrGetRmsTemplates_InitTemplateListFailed = new ULSEvent_x(117141899U);
				}
				return ULSEvent._eventWSS_Irm_HrGetRmsTemplates_InitTemplateListFailed;
			}
		}

		// Token: 0x17008F8F RID: 36751
		// (get) Token: 0x0601BA02 RID: 113154 RVA: 0x0096AF50 File Offset: 0x00969150
		public static ULSEvent_ eventWSS_Irm_HrGetRmsTemplates_RmsTemplateListEmpty
		{
			get
			{
				if (ULSEvent._eventWSS_Irm_HrGetRmsTemplates_RmsTemplateListEmpty == null)
				{
					ULSEvent._eventWSS_Irm_HrGetRmsTemplates_RmsTemplateListEmpty = new ULSEvent_(117141900U);
				}
				return ULSEvent._eventWSS_Irm_HrGetRmsTemplates_RmsTemplateListEmpty;
			}
		}

		// Token: 0x17008F90 RID: 36752
		// (get) Token: 0x0601BA03 RID: 113155 RVA: 0x0096AF6D File Offset: 0x0096916D
		public static ULSEvent_ss eventWSS_DistributedCacheCustomProviderError
		{
			get
			{
				if (ULSEvent._eventWSS_DistributedCacheCustomProviderError == null)
				{
					ULSEvent._eventWSS_DistributedCacheCustomProviderError = new ULSEvent_ss(117141901U);
				}
				return ULSEvent._eventWSS_DistributedCacheCustomProviderError;
			}
		}

		// Token: 0x17008F91 RID: 36753
		// (get) Token: 0x0601BA04 RID: 113156 RVA: 0x0096AF8A File Offset: 0x0096918A
		public static ULSEvent_s eventWSS_WNS_Send_Notification_Failed
		{
			get
			{
				if (ULSEvent._eventWSS_WNS_Send_Notification_Failed == null)
				{
					ULSEvent._eventWSS_WNS_Send_Notification_Failed = new ULSEvent_s(117141902U);
				}
				return ULSEvent._eventWSS_WNS_Send_Notification_Failed;
			}
		}

		// Token: 0x17008F92 RID: 36754
		// (get) Token: 0x0601BA05 RID: 113157 RVA: 0x0096AFA7 File Offset: 0x009691A7
		public static ULSEvent_sss eventWSS_AsyncFeatureActivationFailure
		{
			get
			{
				if (ULSEvent._eventWSS_AsyncFeatureActivationFailure == null)
				{
					ULSEvent._eventWSS_AsyncFeatureActivationFailure = new ULSEvent_sss(117141903U);
				}
				return ULSEvent._eventWSS_AsyncFeatureActivationFailure;
			}
		}

		// Token: 0x17008F93 RID: 36755
		// (get) Token: 0x0601BA06 RID: 113158 RVA: 0x0096AFC4 File Offset: 0x009691C4
		public static ULSEvent_s eventKillSwitch_Error
		{
			get
			{
				if (ULSEvent._eventKillSwitch_Error == null)
				{
					ULSEvent._eventKillSwitch_Error = new ULSEvent_s(117141904U);
				}
				return ULSEvent._eventKillSwitch_Error;
			}
		}

		// Token: 0x17008F94 RID: 36756
		// (get) Token: 0x0601BA07 RID: 113159 RVA: 0x0096AFE1 File Offset: 0x009691E1
		public static ULSEvent_s eventKillSwitch_Info
		{
			get
			{
				if (ULSEvent._eventKillSwitch_Info == null)
				{
					ULSEvent._eventKillSwitch_Info = new ULSEvent_s(117141905U);
				}
				return ULSEvent._eventKillSwitch_Info;
			}
		}

		// Token: 0x17008F95 RID: 36757
		// (get) Token: 0x0601BA08 RID: 113160 RVA: 0x0096AFFE File Offset: 0x009691FE
		public static ULSEvent_sss eventWSS_EndOfSupportNotification
		{
			get
			{
				if (ULSEvent._eventWSS_EndOfSupportNotification == null)
				{
					ULSEvent._eventWSS_EndOfSupportNotification = new ULSEvent_sss(117141906U);
				}
				return ULSEvent._eventWSS_EndOfSupportNotification;
			}
		}

		// Token: 0x17008F96 RID: 36758
		// (get) Token: 0x0601BA09 RID: 113161 RVA: 0x0096B01B File Offset: 0x0096921B
		public static ULSEvent_isi eventULSFloodedEventSuppressedCritical
		{
			get
			{
				if (ULSEvent._eventULSFloodedEventSuppressedCritical == null)
				{
					ULSEvent._eventULSFloodedEventSuppressedCritical = new ULSEvent_isi(71729152U);
				}
				return ULSEvent._eventULSFloodedEventSuppressedCritical;
			}
		}

		// Token: 0x17008F97 RID: 36759
		// (get) Token: 0x0601BA0A RID: 113162 RVA: 0x0096B038 File Offset: 0x00969238
		public static ULSEvent_isi eventULSFloodedEventSuppressedError
		{
			get
			{
				if (ULSEvent._eventULSFloodedEventSuppressedError == null)
				{
					ULSEvent._eventULSFloodedEventSuppressedError = new ULSEvent_isi(71729153U);
				}
				return ULSEvent._eventULSFloodedEventSuppressedError;
			}
		}

		// Token: 0x17008F98 RID: 36760
		// (get) Token: 0x0601BA0B RID: 113163 RVA: 0x0096B055 File Offset: 0x00969255
		public static ULSEvent_isi eventULSFloodedEventSuppressedWarning
		{
			get
			{
				if (ULSEvent._eventULSFloodedEventSuppressedWarning == null)
				{
					ULSEvent._eventULSFloodedEventSuppressedWarning = new ULSEvent_isi(71729154U);
				}
				return ULSEvent._eventULSFloodedEventSuppressedWarning;
			}
		}

		// Token: 0x17008F99 RID: 36761
		// (get) Token: 0x0601BA0C RID: 113164 RVA: 0x0096B072 File Offset: 0x00969272
		public static ULSEvent_isi eventULSFloodedEventSuppressedInformational
		{
			get
			{
				if (ULSEvent._eventULSFloodedEventSuppressedInformational == null)
				{
					ULSEvent._eventULSFloodedEventSuppressedInformational = new ULSEvent_isi(71729155U);
				}
				return ULSEvent._eventULSFloodedEventSuppressedInformational;
			}
		}

		// Token: 0x17008F9A RID: 36762
		// (get) Token: 0x0601BA0D RID: 113165 RVA: 0x0096B08F File Offset: 0x0096928F
		public static ULSEvent_isi eventULSFloodedEventSuppressedVerbose
		{
			get
			{
				if (ULSEvent._eventULSFloodedEventSuppressedVerbose == null)
				{
					ULSEvent._eventULSFloodedEventSuppressedVerbose = new ULSEvent_isi(71729156U);
				}
				return ULSEvent._eventULSFloodedEventSuppressedVerbose;
			}
		}

		// Token: 0x17008F9B RID: 36763
		// (get) Token: 0x0601BA0E RID: 113166 RVA: 0x0096B0AC File Offset: 0x009692AC
		public static ULSEvent_sxss eventULSFailedToGetLogPath
		{
			get
			{
				if (ULSEvent._eventULSFailedToGetLogPath == null)
				{
					ULSEvent._eventULSFailedToGetLogPath = new ULSEvent_sxss(71729157U);
				}
				return ULSEvent._eventULSFailedToGetLogPath;
			}
		}

		// Token: 0x17008F9C RID: 36764
		// (get) Token: 0x0601BA0F RID: 113167 RVA: 0x0096B0C9 File Offset: 0x009692C9
		public static ULSEvent_sxss eventULSInvalidUsageLogDirectory
		{
			get
			{
				if (ULSEvent._eventULSInvalidUsageLogDirectory == null)
				{
					ULSEvent._eventULSInvalidUsageLogDirectory = new ULSEvent_sxss(71729158U);
				}
				return ULSEvent._eventULSInvalidUsageLogDirectory;
			}
		}

		// Token: 0x17008F9D RID: 36765
		// (get) Token: 0x0601BA10 RID: 113168 RVA: 0x0096B0E6 File Offset: 0x009692E6
		public static ULSEvent_ eventULSUsageRetentionLimitReached
		{
			get
			{
				if (ULSEvent._eventULSUsageRetentionLimitReached == null)
				{
					ULSEvent._eventULSUsageRetentionLimitReached = new ULSEvent_(71729159U);
				}
				return ULSEvent._eventULSUsageRetentionLimitReached;
			}
		}

		// Token: 0x17008F9E RID: 36766
		// (get) Token: 0x0601BA11 RID: 113169 RVA: 0x0096B103 File Offset: 0x00969303
		public static ULSEvent_I eventULSNotEnoughStorageForLogDirectory
		{
			get
			{
				if (ULSEvent._eventULSNotEnoughStorageForLogDirectory == null)
				{
					ULSEvent._eventULSNotEnoughStorageForLogDirectory = new ULSEvent_I(71729160U);
				}
				return ULSEvent._eventULSNotEnoughStorageForLogDirectory;
			}
		}

		// Token: 0x17008F9F RID: 36767
		// (get) Token: 0x0601BA12 RID: 113170 RVA: 0x0096B120 File Offset: 0x00969320
		public static ULSEvent_ eventULSTraceServiceStarted
		{
			get
			{
				if (ULSEvent._eventULSTraceServiceStarted == null)
				{
					ULSEvent._eventULSTraceServiceStarted = new ULSEvent_(71729161U);
				}
				return ULSEvent._eventULSTraceServiceStarted;
			}
		}

		// Token: 0x17008FA0 RID: 36768
		// (get) Token: 0x0601BA13 RID: 113171 RVA: 0x0096B13D File Offset: 0x0096933D
		public static ULSEvent_ eventULSTraceServiceStopped
		{
			get
			{
				if (ULSEvent._eventULSTraceServiceStopped == null)
				{
					ULSEvent._eventULSTraceServiceStopped = new ULSEvent_(71729162U);
				}
				return ULSEvent._eventULSTraceServiceStopped;
			}
		}

		// Token: 0x17008FA1 RID: 36769
		// (get) Token: 0x0601BA14 RID: 113172 RVA: 0x0096B15A File Offset: 0x0096935A
		public static ULSEvent_sxs eventULSFailedToCreateTraceLog
		{
			get
			{
				if (ULSEvent._eventULSFailedToCreateTraceLog == null)
				{
					ULSEvent._eventULSFailedToCreateTraceLog = new ULSEvent_sxs(71729163U);
				}
				return ULSEvent._eventULSFailedToCreateTraceLog;
			}
		}

		// Token: 0x17008FA2 RID: 36770
		// (get) Token: 0x0601BA15 RID: 113173 RVA: 0x0096B177 File Offset: 0x00969377
		public static ULSEvent_sxs eventULSFailedToCreateUsageLog
		{
			get
			{
				if (ULSEvent._eventULSFailedToCreateUsageLog == null)
				{
					ULSEvent._eventULSFailedToCreateUsageLog = new ULSEvent_sxs(71729164U);
				}
				return ULSEvent._eventULSFailedToCreateUsageLog;
			}
		}

		// Token: 0x17008FA3 RID: 36771
		// (get) Token: 0x0601BA16 RID: 113174 RVA: 0x0096B194 File Offset: 0x00969394
		public static ULSEvent_i eventULSNotEnoughFreeSpace
		{
			get
			{
				if (ULSEvent._eventULSNotEnoughFreeSpace == null)
				{
					ULSEvent._eventULSNotEnoughFreeSpace = new ULSEvent_i(71729165U);
				}
				return ULSEvent._eventULSNotEnoughFreeSpace;
			}
		}

		// Token: 0x17008FA4 RID: 36772
		// (get) Token: 0x0601BA17 RID: 113175 RVA: 0x0096B1B1 File Offset: 0x009693B1
		public static ULSEvent_ eventULSTraceServiceResumed
		{
			get
			{
				if (ULSEvent._eventULSTraceServiceResumed == null)
				{
					ULSEvent._eventULSTraceServiceResumed = new ULSEvent_(71729166U);
				}
				return ULSEvent._eventULSTraceServiceResumed;
			}
		}

		// Token: 0x17008FA5 RID: 36773
		// (get) Token: 0x0601BA18 RID: 113176 RVA: 0x0096B1CE File Offset: 0x009693CE
		public static ULSEvent_xs eventULSUnableToStopUsageLogging
		{
			get
			{
				if (ULSEvent._eventULSUnableToStopUsageLogging == null)
				{
					ULSEvent._eventULSUnableToStopUsageLogging = new ULSEvent_xs(71729167U);
				}
				return ULSEvent._eventULSUnableToStopUsageLogging;
			}
		}

		// Token: 0x17008FA6 RID: 36774
		// (get) Token: 0x0601BA19 RID: 113177 RVA: 0x0096B1EB File Offset: 0x009693EB
		public static ULSEvent_xs eventULSUnableToStopLogging
		{
			get
			{
				if (ULSEvent._eventULSUnableToStopLogging == null)
				{
					ULSEvent._eventULSUnableToStopLogging = new ULSEvent_xs(71729168U);
				}
				return ULSEvent._eventULSUnableToStopLogging;
			}
		}

		// Token: 0x17008FA7 RID: 36775
		// (get) Token: 0x0601BA1A RID: 113178 RVA: 0x0096B208 File Offset: 0x00969408
		public static ULSEvent_ eventULSUsageLogResumed
		{
			get
			{
				if (ULSEvent._eventULSUsageLogResumed == null)
				{
					ULSEvent._eventULSUsageLogResumed = new ULSEvent_(71729169U);
				}
				return ULSEvent._eventULSUsageLogResumed;
			}
		}

		// Token: 0x17008FA8 RID: 36776
		// (get) Token: 0x0601BA1B RID: 113179 RVA: 0x0096B225 File Offset: 0x00969425
		public static ULSEvent_i eventULSTraceLogReachingMaxStorage
		{
			get
			{
				if (ULSEvent._eventULSTraceLogReachingMaxStorage == null)
				{
					ULSEvent._eventULSTraceLogReachingMaxStorage = new ULSEvent_i(71729170U);
				}
				return ULSEvent._eventULSTraceLogReachingMaxStorage;
			}
		}

		// Token: 0x17008FA9 RID: 36777
		// (get) Token: 0x0601BA1C RID: 113180 RVA: 0x0096B242 File Offset: 0x00969442
		public static ULSEvent_i eventULSUsageLogReachingMaxStorage
		{
			get
			{
				if (ULSEvent._eventULSUsageLogReachingMaxStorage == null)
				{
					ULSEvent._eventULSUsageLogReachingMaxStorage = new ULSEvent_i(71729171U);
				}
				return ULSEvent._eventULSUsageLogReachingMaxStorage;
			}
		}

		// Token: 0x17008FAA RID: 36778
		// (get) Token: 0x0601BA1D RID: 113181 RVA: 0x0096B25F File Offset: 0x0096945F
		public static ULSEvent_ eventULSTraceRetentionLimitReached
		{
			get
			{
				if (ULSEvent._eventULSTraceRetentionLimitReached == null)
				{
					ULSEvent._eventULSTraceRetentionLimitReached = new ULSEvent_(71729172U);
				}
				return ULSEvent._eventULSTraceRetentionLimitReached;
			}
		}

		// Token: 0x04014ED1 RID: 85713
		private static ULSEvent_s _eventSearchServiceStarted;

		// Token: 0x04014ED2 RID: 85714
		private static ULSEvent_s _eventSearchServiceStopped;

		// Token: 0x04014ED3 RID: 85715
		private static ULSEvent_s _eventSearchGathererOutOfMemory;

		// Token: 0x04014ED4 RID: 85716
		private static ULSEvent_ss _eventSearchSystemException;

		// Token: 0x04014ED5 RID: 85717
		private static ULSEvent_s _eventSearchGathererConfigError;

		// Token: 0x04014ED6 RID: 85718
		private static ULSEvent_s _eventSearchGathererTransactionCreateError;

		// Token: 0x04014ED7 RID: 85719
		private static ULSEvent_ss _eventSearchGathererCrawlNotStarted;

		// Token: 0x04014ED8 RID: 85720
		private static ULSEvent_ss _eventSearchGathererAdviseFailed;

		// Token: 0x04014ED9 RID: 85721
		private static ULSEvent_ss _eventSearchGathererTransactionFailed;

		// Token: 0x04014EDA RID: 85722
		private static ULSEvent_s _eventSearchGathererObjectInitFailed;

		// Token: 0x04014EDB RID: 85723
		private static ULSEvent_ss _eventSearchGathererPluginInitFailed;

		// Token: 0x04014EDC RID: 85724
		private static ULSEvent_s _eventSearchGathererServiceInitFailed;

		// Token: 0x04014EDD RID: 85725
		private static ULSEvent_ss _eventSearchGathererCrawlSeedFailed;

		// Token: 0x04014EDE RID: 85726
		private static ULSEvent_ss _eventSearchGathererRegistryValueMissing;

		// Token: 0x04014EDF RID: 85727
		private static ULSEvent_ss _eventSearchGathererStatusChangeFailed;

		// Token: 0x04014EE0 RID: 85728
		private static ULSEvent_s _eventSearchGathererResetStart;

		// Token: 0x04014EE1 RID: 85729
		private static ULSEvent_s _eventSearchGathererPauseStart;

		// Token: 0x04014EE2 RID: 85730
		private static ULSEvent_s _eventSearchGathererResumed;

		// Token: 0x04014EE3 RID: 85731
		private static ULSEvent_ss _eventSearchGathererNoCrawlSeeds;

		// Token: 0x04014EE4 RID: 85732
		private static ULSEvent_s _eventSearchGathererFromNotSet;

		// Token: 0x04014EE5 RID: 85733
		private static ULSEvent_s _eventSearchGathererStopStart;

		// Token: 0x04014EE6 RID: 85734
		private static ULSEvent_s _eventSearchGathererDiskFull;

		// Token: 0x04014EE7 RID: 85735
		private static ULSEvent_ss _eventSearchGathererPluginManagerInitFailed;

		// Token: 0x04014EE8 RID: 85736
		private static ULSEvent_s _eventSearchGathererAppInitFailed;

		// Token: 0x04014EE9 RID: 85737
		private static ULSEvent_s _eventSearchGathererDaemonTerminated;

		// Token: 0x04014EEA RID: 85738
		private static ULSEvent_sss _eventSearchGathererProtocolHandlerLoadFailed;

		// Token: 0x04014EEB RID: 85739
		private static ULSEvent_sss _eventSearchGathererProtocolHandlerInitFailed;

		// Token: 0x04014EEC RID: 85740
		private static ULSEvent_s _eventSearchGathererInvalidNetworkAccessAccount;

		// Token: 0x04014EED RID: 85741
		private static ULSEvent_sssss _eventSearchGathererLocalGroupNotExpanded;

		// Token: 0x04014EEE RID: 85742
		private static ULSEvent_ss _eventSearchGathererLocalGroupsCacheFlushed;

		// Token: 0x04014EEF RID: 85743
		private static ULSEvent_ss _eventSearchGathererPausedForDiskFull;

		// Token: 0x04014EF0 RID: 85744
		private static ULSEvent_s _eventSearchIndexerLoadFail;

		// Token: 0x04014EF1 RID: 85745
		private static ULSEvent_ss _eventSearchPluginException;

		// Token: 0x04014EF2 RID: 85746
		private static ULSEvent_s _eventSearchPluginDatasourceError;

		// Token: 0x04014EF3 RID: 85747
		private static ULSEvent_s _eventSearchPluginDatabaseError;

		// Token: 0x04014EF4 RID: 85748
		private static ULSEvent_ssss _eventSearchPerfCountersNotLoaded;

		// Token: 0x04014EF5 RID: 85749
		private static ULSEvent_ssss _eventSearchPerfCountersRegistryFailure;

		// Token: 0x04014EF6 RID: 85750
		private static ULSEvent_sss _eventSearchPerfCountersAlreadyExist;

		// Token: 0x04014EF7 RID: 85751
		private static ULSEvent_s _eventSearchSqlDumperError;

		// Token: 0x04014EF8 RID: 85752
		private static ULSEvent_sssss _eventSearchDatabaseOutOfSpace;

		// Token: 0x04014EF9 RID: 85753
		private static ULSEvent_s _eventSearchDatabaseSessionError;

		// Token: 0x04014EFA RID: 85754
		private static ULSEvent_sssss _eventSearchDatabaseError;

		// Token: 0x04014EFB RID: 85755
		private static ULSEvent_sss _eventRelegateQueryComponent;

		// Token: 0x04014EFC RID: 85756
		private static ULSEvent_sss _eventQueryRetryFailed;

		// Token: 0x04014EFD RID: 85757
		private static ULSEvent_s _eventCannotRelegateLastQueryComponent;

		// Token: 0x04014EFE RID: 85758
		private static ULSEvent_ss _eventRestoreQueryComponent;

		// Token: 0x04014EFF RID: 85759
		private static ULSEvent_s _eventSearchGathererDatabaseConnectionStringNotAvailable;

		// Token: 0x04014F00 RID: 85760
		private static ULSEvent_s _eventSearchGathererMetadataDBSchemaVersionError;

		// Token: 0x04014F01 RID: 85761
		private static ULSEvent_s _eventSearchGathererMetadataDBAccessError;

		// Token: 0x04014F02 RID: 85762
		private static ULSEvent_s _eventSearchGathererDBSchemaVersionError;

		// Token: 0x04014F03 RID: 85763
		private static ULSEvent_s _eventSearchGathererAdminDBSchemaVersionError;

		// Token: 0x04014F04 RID: 85764
		private static ULSEvent_sss _eventSearchIndexerInitIndexDownlevelFailed;

		// Token: 0x04014F05 RID: 85765
		private static ULSEvent_ss _eventSearchIndexerForceMergeFailedForRankingInfo;

		// Token: 0x04014F06 RID: 85766
		private static ULSEvent_ss _eventSearchIndexerLocalPropagationFailedForRankingInfo;

		// Token: 0x04014F07 RID: 85767
		private static ULSEvent_ssss _eventSearchIndexerCorruptIndexComponent;

		// Token: 0x04014F08 RID: 85768
		private static ULSEvent_ss _eventSearchIndexerMasterMergeReasonExternal;

		// Token: 0x04014F09 RID: 85769
		private static ULSEvent_sss _eventSearchIndexerMasterMergeReasonIndexLimit;

		// Token: 0x04014F0A RID: 85770
		private static ULSEvent_sss _eventSearchIndexerMasterMergeReasonExpectedDocs;

		// Token: 0x04014F0B RID: 85771
		private static ULSEvent_sss _eventSearchIndexerMasterMergeReasonNumber;

		// Token: 0x04014F0C RID: 85772
		private static ULSEvent_ss _eventSearchIndexerMasterMergeRestarted;

		// Token: 0x04014F0D RID: 85773
		private static ULSEvent_ss _eventSearchIndexerLowDiskSpace;

		// Token: 0x04014F0E RID: 85774
		private static ULSEvent_sss _eventSearchIndexerMasterMergeCantRestart;

		// Token: 0x04014F0F RID: 85775
		private static ULSEvent_sss _eventSearchIndexerMasterMergeCantStart;

		// Token: 0x04014F10 RID: 85776
		private static ULSEvent_ss _eventSearchIndexerMasterMergeAbortedLowDisk;

		// Token: 0x04014F11 RID: 85777
		private static ULSEvent_sss _eventSearchIndexerMasterMergeAborted;

		// Token: 0x04014F12 RID: 85778
		private static ULSEvent_ss _eventSearchIndexerMasterMergeCompleted;

		// Token: 0x04014F13 RID: 85779
		private static ULSEvent_sss _eventSearchIndexerUnableToLoadThesaurus;

		// Token: 0x04014F14 RID: 85780
		private static ULSEvent_ss _eventSearchIndexerThesaurusBOMMissing;

		// Token: 0x04014F15 RID: 85781
		private static ULSEvent_sss _eventSearchIndexerThesaurusBadFileFormat;

		// Token: 0x04014F16 RID: 85782
		private static ULSEvent_ss _eventSearchIndexerThesaurusBadFileFormatGlobal;

		// Token: 0x04014F17 RID: 85783
		private static ULSEvent_ss _eventSearchIndexerThesaurusUnableToLoadGlobal;

		// Token: 0x04014F18 RID: 85784
		private static ULSEvent_ss _eventSearchQueryUnableToCreateItem;

		// Token: 0x04014F19 RID: 85785
		private static ULSEvent_sss _eventSearchPropagationCommunicatonError;

		// Token: 0x04014F1A RID: 85786
		private static ULSEvent_s _eventSearchIndexerIndexCorruptionAfterRestart;

		// Token: 0x04014F1B RID: 85787
		private static ULSEvent_ss _eventAdminAudit_FullCrawlStarted;

		// Token: 0x04014F1C RID: 85788
		private static ULSEvent_ss _eventAdminAudit_IncCrawlStarted;

		// Token: 0x04014F1D RID: 85789
		private static ULSEvent_ss _eventAdminAudit_CrawlPaused;

		// Token: 0x04014F1E RID: 85790
		private static ULSEvent_ss _eventAdminAudit_CrawlStopped;

		// Token: 0x04014F1F RID: 85791
		private static ULSEvent_ss _eventAdminAudit_CrawlResumed;

		// Token: 0x04014F20 RID: 85792
		private static ULSEvent_ss _eventAdminAudit_StartAddressAdded;

		// Token: 0x04014F21 RID: 85793
		private static ULSEvent_ss _eventAdminAudit_StartAddressRemoved;

		// Token: 0x04014F22 RID: 85794
		private static ULSEvent_ss _eventAdminAudit_ScheduleModified;

		// Token: 0x04014F23 RID: 85795
		private static ULSEvent_ss _eventAdminAudit_ContentSourceSettingsModified;

		// Token: 0x04014F24 RID: 85796
		private static ULSEvent_ss _eventAdminAudit_ContentSourceAdded;

		// Token: 0x04014F25 RID: 85797
		private static ULSEvent_ss _eventAdminAudit_ContentSourceRemoved;

		// Token: 0x04014F26 RID: 85798
		private static ULSEvent_ss _eventAdminAudit_RuleAdded;

		// Token: 0x04014F27 RID: 85799
		private static ULSEvent_ss _eventAdminAudit_RuleRemoved;

		// Token: 0x04014F28 RID: 85800
		private static ULSEvent_ss _eventAdminAudit_RuleModified;

		// Token: 0x04014F29 RID: 85801
		private static ULSEvent_siis _eventAdminAudit_RuleOrderChanged;

		// Token: 0x04014F2A RID: 85802
		private static ULSEvent_ssss _eventSearchGathererHostUnavailable;

		// Token: 0x04014F2B RID: 85803
		private static ULSEvent_ss _eventQueryComponentAbandoned;

		// Token: 0x04014F2C RID: 85804
		private static ULSEvent_s _eventSearchDefaultIndexLocationNotFound;

		// Token: 0x04014F2D RID: 85805
		private static ULSEvent_ssss _eventSearchGathererDeletesPending;

		// Token: 0x04014F2E RID: 85806
		private static ULSEvent_sss _eventSearchIndexerMasterMergeTooManyRetries;

		// Token: 0x04014F2F RID: 85807
		private static ULSEvent_ssss _eventSearchGathererRecrawlsPending;

		// Token: 0x04014F30 RID: 85808
		private static ULSEvent_ss _eventSearchAdminComponentFailed;

		// Token: 0x04014F31 RID: 85809
		private static ULSEvent_s _eventGathererCSSConnector_FailedToConnectToCSS;

		// Token: 0x04014F32 RID: 85810
		private static ULSEvent_s _eventGathererCSSConnector_ConnectedToCSS;

		// Token: 0x04014F33 RID: 85811
		private static ULSEvent_s _eventQueryStart;

		// Token: 0x04014F34 RID: 85812
		private static ULSEvent_ssiiiiiiiiiiiiiis _eventQueryStop;

		// Token: 0x04014F35 RID: 85813
		private static ULSEvent_ _eventTripoliQueryStart;

		// Token: 0x04014F36 RID: 85814
		private static ULSEvent_ _eventTripoliQueryStop;

		// Token: 0x04014F37 RID: 85815
		private static ULSEvent_ _eventPropertyStoreQueryStart;

		// Token: 0x04014F38 RID: 85816
		private static ULSEvent_ _eventPropertyStoreQueryStop;

		// Token: 0x04014F39 RID: 85817
		private static ULSEvent_ _eventDuplicatesRemovalStart;

		// Token: 0x04014F3A RID: 85818
		private static ULSEvent_ _eventDuplicatesRemovalStop;

		// Token: 0x04014F3B RID: 85819
		private static ULSEvent_ _eventSecurityTrimmingStart;

		// Token: 0x04014F3C RID: 85820
		private static ULSEvent_ _eventSecurityTrimmingStop;

		// Token: 0x04014F3D RID: 85821
		private static ULSEvent_ssiiiiii _eventCrawlProgress;

		// Token: 0x04014F3E RID: 85822
		private static ULSEvent_siiiiiiiiiiiiiiisiiii _eventCrawledDocumentStats;

		// Token: 0x04014F3F RID: 85823
		private static ULSEvent_siiiii _eventCrawlerPing;

		// Token: 0x04014F40 RID: 85824
		private static ULSEvent_s _eventQueryComponentRelegated;

		// Token: 0x04014F41 RID: 85825
		private static ULSEvent_s _eventQueryComponentUnrelegated;

		// Token: 0x04014F42 RID: 85826
		private static ULSEvent_si _eventQueryComponentError;

		// Token: 0x04014F43 RID: 85827
		private static ULSEvent_s _eventQueryComponentSuccess;

		// Token: 0x04014F44 RID: 85828
		private static ULSEvent_s _eventQueryComponentUnrelegationRetry;

		// Token: 0x04014F45 RID: 85829
		private static ULSEvent_s _eventQueryProcessorTopologyViewTrace;

		// Token: 0x04014F46 RID: 85830
		private static ULSEvent_sssiiiiiiiiiiiiiiiiiiiiiiiiiii _eventFTQueryDone;

		// Token: 0x04014F47 RID: 85831
		private static ULSEvent_s _eventSearchContentPluginInit_CSSAddressesNotSet;

		// Token: 0x04014F48 RID: 85832
		private static ULSEvent_s _eventSearchContentPluginInit_DefaultFlowNotSet;

		// Token: 0x04014F49 RID: 85833
		private static ULSEvent_s _eventSearchContentPluginInit_TempDataLocationNotSet;

		// Token: 0x04014F4A RID: 85834
		private static ULSEvent_ssssiii _eventUIQueryDone;

		// Token: 0x04014F4B RID: 85835
		private static ULSEvent_Dssiiiisssss _eventUIQueryTimingsReceived;

		// Token: 0x04014F4C RID: 85836
		private static ULSEvent_Dsssssiii _eventUIQueryVerboseTimingsReceived;

		// Token: 0x04014F4D RID: 85837
		private static ULSEvent_ssssii _eventWebPartQueryDone;

		// Token: 0x04014F4E RID: 85838
		private static ULSEvent_Dsssssii _eventWebPartQueryTimingsReceived;

		// Token: 0x04014F4F RID: 85839
		private static ULSEvent_sssiiisis _eventOMQueryDone;

		// Token: 0x04014F50 RID: 85840
		private static ULSEvent_Dssiiiissssss _eventOMQueryTimingsReceived;

		// Token: 0x04014F51 RID: 85841
		private static ULSEvent_Dssssiiisis _eventOMQueryVerboseTimingsReceived;

		// Token: 0x04014F52 RID: 85842
		private static ULSEvent_ssss _eventQueryError;

		// Token: 0x04014F53 RID: 85843
		private static ULSEvent_Dsssss _eventQueryErrorReceived;

		// Token: 0x04014F54 RID: 85844
		private static ULSEvent_si _eventSearchPluginInternalError;

		// Token: 0x04014F55 RID: 85845
		private static ULSEvent_s _eventSearchPluginConfigReadError;

		// Token: 0x04014F56 RID: 85846
		private static ULSEvent_ss _eventSearchPluginConnectError;

		// Token: 0x04014F57 RID: 85847
		private static ULSEvent_s _eventSearchPluginWorkerThreadError;

		// Token: 0x04014F58 RID: 85848
		private static ULSEvent_s _eventSearchPluginPerfMonError;

		// Token: 0x04014F59 RID: 85849
		private static ULSEvent_sss _eventSearchWordBreakerFailedToLoad;

		// Token: 0x04014F5A RID: 85850
		private static ULSEvent_sss _eventSearchStemmerFailedToLoad;

		// Token: 0x04014F5B RID: 85851
		private static ULSEvent_sss _eventSearchDYMSuggestedFailedToLoad;

		// Token: 0x04014F5C RID: 85852
		private static ULSEvent_sss _eventSearchSpellingAlterationStemmerFailedToLoad;

		// Token: 0x04014F5D RID: 85853
		private static ULSEvent_sss _eventSearchSpeechRecognizerFailedToLoad;

		// Token: 0x04014F5E RID: 85854
		private static ULSEvent_sss _eventSearchComponentTransitionBegun;

		// Token: 0x04014F5F RID: 85855
		private static ULSEvent_ssss _eventSearchComponentTransitionCompleted;

		// Token: 0x04014F60 RID: 85856
		private static ULSEvent_ssss _eventSearchComponentTransitionCancelled;

		// Token: 0x04014F61 RID: 85857
		private static ULSEvent_sssss _eventSearchComponentTransitionWarning;

		// Token: 0x04014F62 RID: 85858
		private static ULSEvent_sssss _eventSearchComponentTransitionFailed;

		// Token: 0x04014F63 RID: 85859
		private static ULSEvent_s _eventSearchInternalDeadlockDetected;

		// Token: 0x04014F64 RID: 85860
		private static ULSEvent_s _eventSearchApplicationNeedsRemount;

		// Token: 0x04014F65 RID: 85861
		private static ULSEvent_sssss _eventLowDownTimeOSSUpgradeFailed;

		// Token: 0x04014F66 RID: 85862
		private static ULSEvent_ssssss _eventLowDownTimeOSSSynchronizationFailed;

		// Token: 0x04014F67 RID: 85863
		private static ULSEvent_s _eventSearchGathererAdminDBSchemaVersionPatchError;

		// Token: 0x04014F68 RID: 85864
		private static ULSEvent_s _eventSearchGathererMetadataDBSchemaVersionPatchError;

		// Token: 0x04014F69 RID: 85865
		private static ULSEvent_s _eventSearchGathererDBSchemaVersionPatchError;

		// Token: 0x04014F6A RID: 85866
		private static ULSEvent_ss _eventSearchServerPropagationWarningReport;

		// Token: 0x04014F6B RID: 85867
		private static ULSEvent_sss _eventSearchComponentInvalidIndexPath;

		// Token: 0x04014F6C RID: 85868
		private static ULSEvent_sss _eventSearchComponentIndexPathUnauthorized;

		// Token: 0x04014F6D RID: 85869
		private static ULSEvent_s _eventSearchDBSizeCloseToLimit;

		// Token: 0x04014F6E RID: 85870
		private static ULSEvent_ss _eventAdminAudit_SiteHitRuleAdded;

		// Token: 0x04014F6F RID: 85871
		private static ULSEvent_ss _eventAdminAudit_SiteHitRuleModified;

		// Token: 0x04014F70 RID: 85872
		private static ULSEvent_ss _eventAdminAudit_SiteHitRuleRemoved;

		// Token: 0x04014F71 RID: 85873
		private static ULSEvent_siis _eventAdminAudit_SiteHitRulePriorityModified;

		// Token: 0x04014F72 RID: 85874
		private static ULSEvent_ss _eventAdminAudit_FederatedLocationAdded;

		// Token: 0x04014F73 RID: 85875
		private static ULSEvent_ss _eventAdminAudit_FederatedLocationModified;

		// Token: 0x04014F74 RID: 85876
		private static ULSEvent_ss _eventAdminAudit_FederatedLocationRemoved;

		// Token: 0x04014F75 RID: 85877
		private static ULSEvent_sss _eventAdminAudit_ServerNameMappingAdded;

		// Token: 0x04014F76 RID: 85878
		private static ULSEvent_ss _eventAdminAudit_ServerNameMappingRemoved;

		// Token: 0x04014F77 RID: 85879
		private static ULSEvent_ss _eventAdminAudit_FileTypeAdded;

		// Token: 0x04014F78 RID: 85880
		private static ULSEvent_ss _eventAdminAudit_FileTypeRemoved;

		// Token: 0x04014F79 RID: 85881
		private static ULSEvent_s _eventAdminAudit_FileTypeAllRemoved;

		// Token: 0x04014F7A RID: 85882
		private static ULSEvent_sss _eventSearchGathererChangeLogError;

		// Token: 0x04014F7B RID: 85883
		private static ULSEvent_iiii _eventCrawlerHit;

		// Token: 0x04014F7C RID: 85884
		private static ULSEvent_sssis _eventSearchFlowDone;

		// Token: 0x04014F7D RID: 85885
		private static ULSEvent_ssssis _eventSearchOperatorDone;

		// Token: 0x04014F7E RID: 85886
		private static ULSEvent_ssis _eventIndexLookupDone;

		// Token: 0x04014F7F RID: 85887
		private static ULSEvent_s _eventSearchFoundationQueryProcessingComponentStarted;

		// Token: 0x04014F80 RID: 85888
		private static ULSEvent_s _eventSearchFoundationQueryProcessingComponentStopped;

		// Token: 0x04014F81 RID: 85889
		private static ULSEvent_sssssssssssss _eventQueryTags;

		// Token: 0x04014F82 RID: 85890
		private static ULSEvent_sss _eventQueryTagCustom;

		// Token: 0x04014F83 RID: 85891
		private static ULSEvent_Dssiiiissssss _eventOMQueryBucketTimingsReceived;

		// Token: 0x04014F84 RID: 85892
		private static ULSEvent_siiiiiiii _eventCrawlMonitoring;

		// Token: 0x04014F85 RID: 85893
		private static ULSEvent_ssiiiii _eventCrawlCurrentLoad;

		// Token: 0x04014F86 RID: 85894
		private static ULSEvent_GsGGs _eventQPQueryStarted;

		// Token: 0x04014F87 RID: 85895
		private static ULSEvent_GsGGsi _eventQPQueryDone;

		// Token: 0x04014F88 RID: 85896
		private static ULSEvent_Gsssssi _eventQPPerformanceCounter;

		// Token: 0x04014F89 RID: 85897
		private static ULSEvent_ssss _eventQueryThrottled;

		// Token: 0x04014F8A RID: 85898
		private static ULSEvent_sssi _eventDiagnosticsCounter;

		// Token: 0x04014F8B RID: 85899
		private static ULSEvent_ssssss _eventFlowTimeout;

		// Token: 0x04014F8C RID: 85900
		private static ULSEvent_s _eventOverDocCountLimit;

		// Token: 0x04014F8D RID: 85901
		private static ULSEvent_s _eventNearDocCountLimit;

		// Token: 0x04014F8E RID: 85902
		private static ULSEvent_sss _eventSearchGathererCrawlTargetUnavailable;

		// Token: 0x04014F8F RID: 85903
		private static ULSEvent_is _eventWSSDebugError;

		// Token: 0x04014F90 RID: 85904
		private static ULSEvent_is _eventWSSDebugWarning;

		// Token: 0x04014F91 RID: 85905
		private static ULSEvent_is _eventWSSDebugInformation;

		// Token: 0x04014F92 RID: 85906
		private static ULSEvent_s _eventULS2120;

		// Token: 0x04014F93 RID: 85907
		private static ULSEvent_s _eventULS2121;

		// Token: 0x04014F94 RID: 85908
		private static ULSEvent_s _eventULS2122;

		// Token: 0x04014F95 RID: 85909
		private static ULSEvent_s _eventWSSHealthAnalyzerError_s;

		// Token: 0x04014F96 RID: 85910
		private static ULSEvent_s _eventWSSHealthAnalyzerWarning_s;

		// Token: 0x04014F97 RID: 85911
		private static ULSEvent_s _eventWSSHealthAnalyzerInformation_s;

		// Token: 0x04014F98 RID: 85912
		private static ULSEvent_sss _eventWSSLoginFailed;

		// Token: 0x04014F99 RID: 85913
		private static ULSEvent_s _eventWSSBackupPermFailure;

		// Token: 0x04014F9A RID: 85914
		private static ULSEvent_ss _eventWSSServerNotFound;

		// Token: 0x04014F9B RID: 85915
		private static ULSEvent_s _eventWSSNetworkProtocolFailure;

		// Token: 0x04014F9C RID: 85916
		private static ULSEvent_ _eventWSSNoADPerm;

		// Token: 0x04014F9D RID: 85917
		private static ULSEvent_s _eventWSSNoADOU;

		// Token: 0x04014F9E RID: 85918
		private static ULSEvent_s _eventWSSUnsupportedSQLVersion;

		// Token: 0x04014F9F RID: 85919
		private static ULSEvent_sss _eventWSSDatabaseFull;

		// Token: 0x04014FA0 RID: 85920
		private static ULSEvent_ss _eventWSSUncleanDatabase;

		// Token: 0x04014FA1 RID: 85921
		private static ULSEvent_sss _eventWSSDatabaseNotFound;

		// Token: 0x04014FA2 RID: 85922
		private static ULSEvent_s _eventULS3861;

		// Token: 0x04014FA3 RID: 85923
		private static ULSEvent_s _eventULS3863;

		// Token: 0x04014FA4 RID: 85924
		private static ULSEvent_s _eventULS3899;

		// Token: 0x04014FA5 RID: 85925
		private static ULSEvent_ss _eventWSSDatabaseReadOnly;

		// Token: 0x04014FA6 RID: 85926
		private static ULSEvent_ss _eventWSSWrongCollation;

		// Token: 0x04014FA7 RID: 85927
		private static ULSEvent_s _eventULS5006;

		// Token: 0x04014FA8 RID: 85928
		private static ULSEvent_s _eventULS5007;

		// Token: 0x04014FA9 RID: 85929
		private static ULSEvent_s _eventULS5008;

		// Token: 0x04014FAA RID: 85930
		private static ULSEvent_s _eventULS5009;

		// Token: 0x04014FAB RID: 85931
		private static ULSEvent_s _eventULS5010;

		// Token: 0x04014FAC RID: 85932
		private static ULSEvent_s _eventULS5011;

		// Token: 0x04014FAD RID: 85933
		private static ULSEvent_s _eventULS5012;

		// Token: 0x04014FAE RID: 85934
		private static ULSEvent_ssss _eventWSS_Irm_HrEncryptDecrypt_HrIsProtected_Threw;

		// Token: 0x04014FAF RID: 85935
		private static ULSEvent_ssss _eventWSS_Irm_HrEncryptDecrypt_HrInit_Threw;

		// Token: 0x04014FB0 RID: 85936
		private static ULSEvent_ssss _eventWSS_Irm_HrEncryptDecrypt_HrProtect_Threw;

		// Token: 0x04014FB1 RID: 85937
		private static ULSEvent_ssss _eventWSS_Irm_HrEncryptDecrypt_HrUnprotect_Threw;

		// Token: 0x04014FB2 RID: 85938
		private static ULSEvent_sssssx _eventWSS_Irm_HrEncryptDecrypt_HrProtect_Failed;

		// Token: 0x04014FB3 RID: 85939
		private static ULSEvent_sssssx _eventWSS_Irm_HrEncryptDecrypt_HrUnprotect_Failed;

		// Token: 0x04014FB4 RID: 85940
		private static ULSEvent_ss _eventWSS_Irm_HrInitProtector_HrInit_Start;

		// Token: 0x04014FB5 RID: 85941
		private static ULSEvent_ss _eventWSS_Irm_HrInitProtector_HrInit_Threw;

		// Token: 0x04014FB6 RID: 85942
		private static ULSEvent_ssx _eventWSS_Irm_HrInitProtector_HrInit_Failed;

		// Token: 0x04014FB7 RID: 85943
		private static ULSEvent_ss _eventWSS_Irm_HrInitProtector_HrInit_Stop;

		// Token: 0x04014FB8 RID: 85944
		private static ULSEvent_ss _eventWSS_Irm_HrInitProtectors_Protector_Start;

		// Token: 0x04014FB9 RID: 85945
		private static ULSEvent_s _eventWSS_Irm_HrInitProtectors_Protector_InvalidCLSID;

		// Token: 0x04014FBA RID: 85946
		private static ULSEvent_ssx _eventWSS_Irm_HrInitProtectors_Protector_CoCreate1_Failed;

		// Token: 0x04014FBB RID: 85947
		private static ULSEvent_ssx _eventWSS_Irm_HrInitProtectors_Protector_CoCreate2_Failed;

		// Token: 0x04014FBC RID: 85948
		private static ULSEvent_ssx _eventWSS_Irm_HrInitProtectors_Protector_QI_Failed;

		// Token: 0x04014FBD RID: 85949
		private static ULSEvent_ss _eventWSS_Irm_HrInitProtectors_Protector_Stop;

		// Token: 0x04014FBE RID: 85950
		private static ULSEvent_sx _eventWSS_Irm_HrInitProtectors_Protector_GetExt_Failed;

		// Token: 0x04014FBF RID: 85951
		private static ULSEvent_s _eventWSS_Irm_HrEncryptDecrypt_Protector_InitFailed;

		// Token: 0x04014FC0 RID: 85952
		private static ULSEvent_ix _eventWSS_Irm_Client_DrmGetServLoc_ELSE;

		// Token: 0x04014FC1 RID: 85953
		private static ULSEvent_ssx _eventWSS_Irm_Client_HrSetSignedIL;

		// Token: 0x04014FC2 RID: 85954
		private static ULSEvent_ssx _eventWSS_Irm_Client_HrSetServerEUL;

		// Token: 0x04014FC3 RID: 85955
		private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitSignedIL;

		// Token: 0x04014FC4 RID: 85956
		private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitEULCert_ELSE;

		// Token: 0x04014FC5 RID: 85957
		private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitEncryptors;

		// Token: 0x04014FC6 RID: 85958
		private static ULSEvent_ssssssx _eventWSS_Irm_Client_HrAddRight_DRMAddRightWithUser;

		// Token: 0x04014FC7 RID: 85959
		private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitSignedIL_DRMSetAppSpecData;

		// Token: 0x04014FC8 RID: 85960
		private static ULSEvent_sssx _eventWSS_Irm_Client_HrInitSignedIL_DRMSetNameAndDescription;

		// Token: 0x04014FC9 RID: 85961
		private static ULSEvent_sssx _eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_ELSE;

		// Token: 0x04014FCA RID: 85962
		private static ULSEvent_sssx _eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SrNF;

		// Token: 0x04014FCB RID: 85963
		private static ULSEvent_sssx _eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SvNF;

		// Token: 0x04014FCC RID: 85964
		private static ULSEvent_sssx _eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_AF;

		// Token: 0x04014FCD RID: 85965
		private static ULSEvent_sssx _eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_CLC;

		// Token: 0x04014FCE RID: 85966
		private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_OOM;

		// Token: 0x04014FCF RID: 85967
		private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_NMA;

		// Token: 0x04014FD0 RID: 85968
		private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_NGA;

		// Token: 0x04014FD1 RID: 85969
		private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_SNF;

		// Token: 0x04014FD2 RID: 85970
		private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitEULCert_DRMAcquireLicense_LAF;

		// Token: 0x04014FD3 RID: 85971
		private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitEncryptors_HrGuidListFromIL;

		// Token: 0x04014FD4 RID: 85972
		private static ULSEvent_x _eventWSS_Irm_Client_HrInit_HrInitPublishingUser;

		// Token: 0x04014FD5 RID: 85973
		private static ULSEvent_x _eventWSS_Irm_Client_HrInit_HrInitServiceLoc;

		// Token: 0x04014FD6 RID: 85974
		private static ULSEvent_x _eventWSS_Irm_Client_HrInit_HrInitILTemplate;

		// Token: 0x04014FD7 RID: 85975
		private static ULSEvent_x _eventWSS_Irm_Client_HrInit_RetryFail;

		// Token: 0x04014FD8 RID: 85976
		private static ULSEvent_ _eventWSS_Irm_Client_SetRequestingUser_UserEmailIsEmpty;

		// Token: 0x04014FD9 RID: 85977
		private static ULSEvent_ssss _eventWSSNotEnoughPermission;

		// Token: 0x04014FDA RID: 85978
		private static ULSEvent_s _eventULS5215;

		// Token: 0x04014FDB RID: 85979
		private static ULSEvent_s _eventULS5218;

		// Token: 0x04014FDC RID: 85980
		private static ULSEvent_s _eventULS5219;

		// Token: 0x04014FDD RID: 85981
		private static ULSEvent_s _eventULS5220;

		// Token: 0x04014FDE RID: 85982
		private static ULSEvent_s _eventULS5399;

		// Token: 0x04014FDF RID: 85983
		private static ULSEvent_s _eventULS5428;

		// Token: 0x04014FE0 RID: 85984
		private static ULSEvent_s _eventULS5435;

		// Token: 0x04014FE1 RID: 85985
		private static ULSEvent_s _eventULS5446;

		// Token: 0x04014FE2 RID: 85986
		private static ULSEvent_s _eventULS5447;

		// Token: 0x04014FE3 RID: 85987
		private static ULSEvent_s _eventULS5448;

		// Token: 0x04014FE4 RID: 85988
		private static ULSEvent_s _eventULS5449;

		// Token: 0x04014FE5 RID: 85989
		private static ULSEvent_s _eventULS5450;

		// Token: 0x04014FE6 RID: 85990
		private static ULSEvent_s _eventULS5451;

		// Token: 0x04014FE7 RID: 85991
		private static ULSEvent_s _eventULS5452;

		// Token: 0x04014FE8 RID: 85992
		private static ULSEvent_s _eventULS5453;

		// Token: 0x04014FE9 RID: 85993
		private static ULSEvent_s _eventULS5474;

		// Token: 0x04014FEA RID: 85994
		private static ULSEvent_s _eventULS5475;

		// Token: 0x04014FEB RID: 85995
		private static ULSEvent_s _eventULS5476;

		// Token: 0x04014FEC RID: 85996
		private static ULSEvent_s _eventULS5477;

		// Token: 0x04014FED RID: 85997
		private static ULSEvent_s _eventULS5478;

		// Token: 0x04014FEE RID: 85998
		private static ULSEvent_s _eventULS5479;

		// Token: 0x04014FEF RID: 85999
		private static ULSEvent_s _eventULS5480;

		// Token: 0x04014FF0 RID: 86000
		private static ULSEvent_s _eventULS5481;

		// Token: 0x04014FF1 RID: 86001
		private static ULSEvent_s _eventULS5499;

		// Token: 0x04014FF2 RID: 86002
		private static ULSEvent_s _eventULS5501;

		// Token: 0x04014FF3 RID: 86003
		private static ULSEvent_s _eventULS5502;

		// Token: 0x04014FF4 RID: 86004
		private static ULSEvent_s _eventULS5503;

		// Token: 0x04014FF5 RID: 86005
		private static ULSEvent_s _eventULS5504;

		// Token: 0x04014FF6 RID: 86006
		private static ULSEvent_s _eventULS5505;

		// Token: 0x04014FF7 RID: 86007
		private static ULSEvent_s _eventULS5506;

		// Token: 0x04014FF8 RID: 86008
		private static ULSEvent_s _eventULS5508;

		// Token: 0x04014FF9 RID: 86009
		private static ULSEvent_s _eventULS5509;

		// Token: 0x04014FFA RID: 86010
		private static ULSEvent_s _eventULS5512;

		// Token: 0x04014FFB RID: 86011
		private static ULSEvent_s _eventULS5513;

		// Token: 0x04014FFC RID: 86012
		private static ULSEvent_s _eventULS5514;

		// Token: 0x04014FFD RID: 86013
		private static ULSEvent_s _eventULS5515;

		// Token: 0x04014FFE RID: 86014
		private static ULSEvent_is _eventULS5586;

		// Token: 0x04014FFF RID: 86015
		private static ULSEvent_s _eventULS5588;

		// Token: 0x04015000 RID: 86016
		private static ULSEvent_s _eventULS5589;

		// Token: 0x04015001 RID: 86017
		private static ULSEvent_ss _eventULS5592;

		// Token: 0x04015002 RID: 86018
		private static ULSEvent_s _eventULS5617;

		// Token: 0x04015003 RID: 86019
		private static ULSEvent_s _eventULS5629;

		// Token: 0x04015004 RID: 86020
		private static ULSEvent_s _eventULS5635;

		// Token: 0x04015005 RID: 86021
		private static ULSEvent_s _eventULS5636;

		// Token: 0x04015006 RID: 86022
		private static ULSEvent_is _eventULS5644;

		// Token: 0x04015007 RID: 86023
		private static ULSEvent_is _eventULS5645;

		// Token: 0x04015008 RID: 86024
		private static ULSEvent_s _eventULS5711;

		// Token: 0x04015009 RID: 86025
		private static ULSEvent_s _eventULS5712;

		// Token: 0x0401500A RID: 86026
		private static ULSEvent_s _eventULS5719;

		// Token: 0x0401500B RID: 86027
		private static ULSEvent_sss _eventWSSDuplicateUniqueIndex;

		// Token: 0x0401500C RID: 86028
		private static ULSEvent_sss _eventWSSPrimaryKeyViolation;

		// Token: 0x0401500D RID: 86029
		private static ULSEvent_s _eventULS5764;

		// Token: 0x0401500E RID: 86030
		private static ULSEvent_s _eventULS5765;

		// Token: 0x0401500F RID: 86031
		private static ULSEvent_s _eventULS5766;

		// Token: 0x04015010 RID: 86032
		private static ULSEvent_s _eventULS5767;

		// Token: 0x04015011 RID: 86033
		private static ULSEvent_ss _eventULS5770;

		// Token: 0x04015012 RID: 86034
		private static ULSEvent_sssx _eventWSS_Irm_Client_HrInitSignedIL_IpcCreateLicenseFromScratch;

		// Token: 0x04015013 RID: 86035
		private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitEULCert_IpcCreateLicense;

		// Token: 0x04015014 RID: 86036
		private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitEULCert_IpcSerializeLicense;

		// Token: 0x04015015 RID: 86037
		private static ULSEvent_ssx _eventWSS_Irm_Client_HrInitEncryptors_IpcGetKey;

		// Token: 0x04015016 RID: 86038
		private static ULSEvent_x _eventWSS_Irm_Client_HrGuidListFromIL_IpcGetLicenseProperty;

		// Token: 0x04015017 RID: 86039
		private static ULSEvent_ _eventWSS_Irm_Client_HrIpcAddRight_EmptyUserEmail;

		// Token: 0x04015018 RID: 86040
		private static ULSEvent_x _eventWSS_Irm_Client_HrIpcAddRight_IpcGetLicenseProperty;

		// Token: 0x04015019 RID: 86041
		private static ULSEvent_x _eventWSS_Irm_IpcClient_HrInit_Stop;

		// Token: 0x0401501A RID: 86042
		private static ULSEvent_x _eventWSS_Irm_IpcClient_HrInitILTemplate_Stop;

		// Token: 0x0401501B RID: 86043
		private static ULSEvent_x _eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplateIssuerList;

		// Token: 0x0401501C RID: 86044
		private static ULSEvent_x _eventWSS_Irm_IpcClient_HrInitILTemplate_TemplateIssuerCount;

		// Token: 0x0401501D RID: 86045
		private static ULSEvent_x _eventWSS_Irm_IpcClient_HrInitILTemplate_CreateLicenseFromScratch;

		// Token: 0x0401501E RID: 86046
		private static ULSEvent_sx _eventWSS_Irm_IpcClient_HrInitSignedIL_SetLicenseRefUrl;

		// Token: 0x0401501F RID: 86047
		private static ULSEvent_x _eventWSS_Irm_IpcClient_HrInitEULCert_AddAdminRight;

		// Token: 0x04015020 RID: 86048
		private static ULSEvent_s _eventWSS_Irm_IpcClient_HrInitILTemplate_RmsConnectionInfo;

		// Token: 0x04015021 RID: 86049
		private static ULSEvent_x _eventWSS_Irm_HrEncryptDecrypt_GetSubscriptionCertServerUrl;

		// Token: 0x04015022 RID: 86050
		private static ULSEvent_ _eventWSS_Irm_HrEncryptDecrypt_SubscriptionCertServerUrlEmpty;

		// Token: 0x04015023 RID: 86051
		private static ULSEvent_s _eventWSS_Irm_HrEncryptDecrypt_EnsureClientForSubscription;

		// Token: 0x04015024 RID: 86052
		private static ULSEvent_ix _eventWSS_Irm_HrEncryptDecrypt_EnsureClientFail;

		// Token: 0x04015025 RID: 86053
		private static ULSEvent_ix _eventWSS_Irm_HrEncryptDecrypt_IrmDocumentInitFail;

		// Token: 0x04015026 RID: 86054
		private static ULSEvent_x _eventWSS_Irm_Client_HrInit_HrInitIpcDll;

		// Token: 0x04015027 RID: 86055
		private static ULSEvent_x _eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplateIssuerList_Online;

		// Token: 0x04015028 RID: 86056
		private static ULSEvent_ _eventWSS_Irm_IpcClient_HrInitILTemplate_SetCertificateContext;

		// Token: 0x04015029 RID: 86057
		private static ULSEvent_ _eventWSS_Irm_IpcClient_HrInitILTemplate_GetTemplatesNeedsOnlineAccess;

		// Token: 0x0401502A RID: 86058
		private static ULSEvent_x _eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertOpenStore_Fail;

		// Token: 0x0401502B RID: 86059
		private static ULSEvent_sx _eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertFindCertificateInStore_Fail;

		// Token: 0x0401502C RID: 86060
		private static ULSEvent_x _eventWSS_Irm_IpcClient_HrInitClientAuthCert_Fail;

		// Token: 0x0401502D RID: 86061
		private static ULSEvent_s _eventWSS_Irm_IpcClient_HrInitClientAuthCert_CertFindCertificateInStore_Success;

		// Token: 0x0401502E RID: 86062
		private static ULSEvent_ss _eventWSSCreateSiteFailed;

		// Token: 0x0401502F RID: 86063
		private static ULSEvent_ss _eventWSSCannotReadADObject;

		// Token: 0x04015030 RID: 86064
		private static ULSEvent_s _eventULS6143;

		// Token: 0x04015031 RID: 86065
		private static ULSEvent_s _eventWSSCannotWriteConfigCache;

		// Token: 0x04015032 RID: 86066
		private static ULSEvent_sss _eventWSSAAMUpdateFailed;

		// Token: 0x04015033 RID: 86067
		private static ULSEvent_sss _eventWSSJobExecutionFailed;

		// Token: 0x04015034 RID: 86068
		private static ULSEvent_sssx _eventWSS_Irm_Client_HrInitSignedIL_DRMGetSignedIL_SE;

		// Token: 0x04015035 RID: 86069
		private static ULSEvent_sssx _eventWSS_Irm_Client_HrInitSignedIL2_DRMGetSignedIL_SE;

		// Token: 0x04015036 RID: 86070
		private static ULSEvent_ss _eventULS6463;

		// Token: 0x04015037 RID: 86071
		private static ULSEvent_ss _eventULS6464;

		// Token: 0x04015038 RID: 86072
		private static ULSEvent_s _eventULS6465;

		// Token: 0x04015039 RID: 86073
		private static ULSEvent_ _eventULS6478;

		// Token: 0x0401503A RID: 86074
		private static ULSEvent_ssss _eventWSSCannotWriteRegistry;

		// Token: 0x0401503B RID: 86075
		private static ULSEvent_ssss _eventWSSCannotWriteFile;

		// Token: 0x0401503C RID: 86076
		private static ULSEvent_s _eventWSSAppPoolUsingKerberos;

		// Token: 0x0401503D RID: 86077
		private static ULSEvent_s _eventULS6592;

		// Token: 0x0401503E RID: 86078
		private static ULSEvent_s _eventULS6593;

		// Token: 0x0401503F RID: 86079
		private static ULSEvent_s _eventULS6594;

		// Token: 0x04015040 RID: 86080
		private static ULSEvent_s _eventULS6595;

		// Token: 0x04015041 RID: 86081
		private static ULSEvent_s _eventULS6599;

		// Token: 0x04015042 RID: 86082
		private static ULSEvent_ss _eventULS6606;

		// Token: 0x04015043 RID: 86083
		private static ULSEvent_ss _eventULS6607;

		// Token: 0x04015044 RID: 86084
		private static ULSEvent_ss _eventULS6608;

		// Token: 0x04015045 RID: 86085
		private static ULSEvent_ss _eventULS6609;

		// Token: 0x04015046 RID: 86086
		private static ULSEvent_s _eventULS6610;

		// Token: 0x04015047 RID: 86087
		private static ULSEvent_s _eventULS6614;

		// Token: 0x04015048 RID: 86088
		private static ULSEvent_s _eventULS6615;

		// Token: 0x04015049 RID: 86089
		private static ULSEvent_s _eventULS6616;

		// Token: 0x0401504A RID: 86090
		private static ULSEvent_s _eventULS6617;

		// Token: 0x0401504B RID: 86091
		private static ULSEvent_s _eventULS6620;

		// Token: 0x0401504C RID: 86092
		private static ULSEvent_s _eventULS6621;

		// Token: 0x0401504D RID: 86093
		private static ULSEvent_s _eventULS6622;

		// Token: 0x0401504E RID: 86094
		private static ULSEvent_s _eventULS6623;

		// Token: 0x0401504F RID: 86095
		private static ULSEvent_s _eventULS6624;

		// Token: 0x04015050 RID: 86096
		private static ULSEvent_s _eventULS6625;

		// Token: 0x04015051 RID: 86097
		private static ULSEvent_s _eventULS6626;

		// Token: 0x04015052 RID: 86098
		private static ULSEvent_s _eventULS6629;

		// Token: 0x04015053 RID: 86099
		private static ULSEvent_ss _eventULS6630;

		// Token: 0x04015054 RID: 86100
		private static ULSEvent_s _eventULS6631;

		// Token: 0x04015055 RID: 86101
		private static ULSEvent_s _eventULS6633;

		// Token: 0x04015056 RID: 86102
		private static ULSEvent_ss _eventULS6634;

		// Token: 0x04015057 RID: 86103
		private static ULSEvent_s _eventULS6635;

		// Token: 0x04015058 RID: 86104
		private static ULSEvent_s _eventULS6636;

		// Token: 0x04015059 RID: 86105
		private static ULSEvent_s _eventWSSEventManagerError;

		// Token: 0x0401505A RID: 86106
		private static ULSEvent_ss _eventULS6753;

		// Token: 0x0401505B RID: 86107
		private static ULSEvent_ss _eventULS6754;

		// Token: 0x0401505C RID: 86108
		private static ULSEvent_ss _eventULS6755;

		// Token: 0x0401505D RID: 86109
		private static ULSEvent_ss _eventULS6756;

		// Token: 0x0401505E RID: 86110
		private static ULSEvent_ss _eventULS6757;

		// Token: 0x0401505F RID: 86111
		private static ULSEvent_ss _eventULS6758;

		// Token: 0x04015060 RID: 86112
		private static ULSEvent_ss _eventULS6759;

		// Token: 0x04015061 RID: 86113
		private static ULSEvent_s _eventULS6768;

		// Token: 0x04015062 RID: 86114
		private static ULSEvent_s _eventULS6769;

		// Token: 0x04015063 RID: 86115
		private static ULSEvent_s _eventULS6772;

		// Token: 0x04015064 RID: 86116
		private static ULSEvent_s _eventWSS_EMail_Bad_Host;

		// Token: 0x04015065 RID: 86117
		private static ULSEvent_s _eventWSS_EMail_Cannot_Connect;

		// Token: 0x04015066 RID: 86118
		private static ULSEvent_s _eventWSS_EMail_SMTP_Error;

		// Token: 0x04015067 RID: 86119
		private static ULSEvent_ss _eventULS6870;

		// Token: 0x04015068 RID: 86120
		private static ULSEvent_s _eventULS6871;

		// Token: 0x04015069 RID: 86121
		private static ULSEvent_s _eventULS6872;

		// Token: 0x0401506A RID: 86122
		private static ULSEvent_s _eventULS6873;

		// Token: 0x0401506B RID: 86123
		private static ULSEvent_s _eventULS6874;

		// Token: 0x0401506C RID: 86124
		private static ULSEvent_sss _eventULS6875;

		// Token: 0x0401506D RID: 86125
		private static ULSEvent_s _eventULS7022;

		// Token: 0x0401506E RID: 86126
		private static ULSEvent_ssss _eventWSSServiceProvisionFailed;

		// Token: 0x0401506F RID: 86127
		private static ULSEvent_ _eventWSSBackupTimerCreationFailure;

		// Token: 0x04015070 RID: 86128
		private static ULSEvent_ss _eventULS7037;

		// Token: 0x04015071 RID: 86129
		private static ULSEvent_ss _eventULS7038;

		// Token: 0x04015072 RID: 86130
		private static ULSEvent_s _eventULS7039;

		// Token: 0x04015073 RID: 86131
		private static ULSEvent_ss _eventULS7040;

		// Token: 0x04015074 RID: 86132
		private static ULSEvent_s _eventULS7041;

		// Token: 0x04015075 RID: 86133
		private static ULSEvent_ssss _eventULS7042;

		// Token: 0x04015076 RID: 86134
		private static ULSEvent_s _eventULS7043;

		// Token: 0x04015077 RID: 86135
		private static ULSEvent_si _eventULS7045;

		// Token: 0x04015078 RID: 86136
		private static ULSEvent_s _eventULS7047;

		// Token: 0x04015079 RID: 86137
		private static ULSEvent_ss _eventULS7049;

		// Token: 0x0401507A RID: 86138
		private static ULSEvent_s _eventULS7050;

		// Token: 0x0401507B RID: 86139
		private static ULSEvent_s _eventWSSSecondStageRecycleFull;

		// Token: 0x0401507C RID: 86140
		private static ULSEvent_s _eventULS7399;

		// Token: 0x0401507D RID: 86141
		private static ULSEvent_s _eventULS7883;

		// Token: 0x0401507E RID: 86142
		private static ULSEvent_s _eventULS7884;

		// Token: 0x0401507F RID: 86143
		private static ULSEvent_s _eventULS7885;

		// Token: 0x04015080 RID: 86144
		private static ULSEvent_s _eventULS7886;

		// Token: 0x04015081 RID: 86145
		private static ULSEvent_s _eventULS7935;

		// Token: 0x04015082 RID: 86146
		private static ULSEvent_s _eventULS7936;

		// Token: 0x04015083 RID: 86147
		private static ULSEvent_s _eventULS7937;

		// Token: 0x04015084 RID: 86148
		private static ULSEvent_s _eventULS7942;

		// Token: 0x04015085 RID: 86149
		private static ULSEvent_s _eventULS7943;

		// Token: 0x04015086 RID: 86150
		private static ULSEvent_s _eventULS7944;

		// Token: 0x04015087 RID: 86151
		private static ULSEvent_s _eventULS7945;

		// Token: 0x04015088 RID: 86152
		private static ULSEvent_s _eventULS7946;

		// Token: 0x04015089 RID: 86153
		private static ULSEvent_ _eventULS7947;

		// Token: 0x0401508A RID: 86154
		private static ULSEvent_ _eventULS7948;

		// Token: 0x0401508B RID: 86155
		private static ULSEvent_ _eventULS7949;

		// Token: 0x0401508C RID: 86156
		private static ULSEvent_ _eventULS7950;

		// Token: 0x0401508D RID: 86157
		private static ULSEvent_ _eventULS7951;

		// Token: 0x0401508E RID: 86158
		private static ULSEvent_s _eventULS8018;

		// Token: 0x0401508F RID: 86159
		private static ULSEvent_s _eventWSS_CannotFindAspClrVersion;

		// Token: 0x04015090 RID: 86160
		private static ULSEvent_s _eventWSS_IisInstanceIdInUse;

		// Token: 0x04015091 RID: 86161
		private static ULSEvent_s _eventWSS_ErrorRestartingTimerService;

		// Token: 0x04015092 RID: 86162
		private static ULSEvent_ss _eventWSSFailedTrimAuditLog_ss;

		// Token: 0x04015093 RID: 86163
		private static ULSEvent_ss _eventWSSAuditLogTrimInformation_ss;

		// Token: 0x04015094 RID: 86164
		private static ULSEvent_ss _eventWSSAuditLogTooBig_ss;

		// Token: 0x04015095 RID: 86165
		private static ULSEvent_sss _eventWSS_PasswordManagement_WillSoonChange;

		// Token: 0x04015096 RID: 86166
		private static ULSEvent_ssss _eventWSS_PasswordManagement_WillSoonExpire;

		// Token: 0x04015097 RID: 86167
		private static ULSEvent_ss _eventWSSAuditLogTrimmingCancelled_ss;

		// Token: 0x04015098 RID: 86168
		private static ULSEvent_s _eventWSS_PasswordManagement_MissingSmtpServer;

		// Token: 0x04015099 RID: 86169
		private static ULSEvent_s _eventWSS_SubmitFileMoveFailed_s;

		// Token: 0x0401509A RID: 86170
		private static ULSEvent_s _eventULS2152;

		// Token: 0x0401509B RID: 86171
		private static ULSEvent_ss _eventWSSFailedConnectedApplicationAddressRefreshJob;

		// Token: 0x0401509C RID: 86172
		private static ULSEvent_ss _eventWSS_ThrottlingStart;

		// Token: 0x0401509D RID: 86173
		private static ULSEvent_ss _eventWSS_PerformanceCounterUpdateFailure;

		// Token: 0x0401509E RID: 86174
		private static ULSEvent_ _eventULS2155;

		// Token: 0x0401509F RID: 86175
		private static ULSEvent_s _eventWSSFarmUpgradeLockReleaseFailed;

		// Token: 0x040150A0 RID: 86176
		private static ULSEvent_s _eventWSSFarmUpgradeLockAcquireFailed;

		// Token: 0x040150A1 RID: 86177
		private static ULSEvent_s _eventULS8055;

		// Token: 0x040150A2 RID: 86178
		private static ULSEvent_ss _eventWSSAuditLogTrimmedWithoutRecord_ss;

		// Token: 0x040150A3 RID: 86179
		private static ULSEvent_sss _eventWSSAuditLogTrimmedTooBig_sss;

		// Token: 0x040150A4 RID: 86180
		private static ULSEvent_ssss _eventWSS_PasswordManagement_HasExpired;

		// Token: 0x040150A5 RID: 86181
		private static ULSEvent_sss _eventAAMNotConfigured;

		// Token: 0x040150A6 RID: 86182
		private static ULSEvent_s _eventWSS_ServerUnhealthy;

		// Token: 0x040150A7 RID: 86183
		private static ULSEvent_ss _eventWSS_DiskQuotaWarning;

		// Token: 0x040150A8 RID: 86184
		private static ULSEvent_sss _eventWSS_ThrottlingStop;

		// Token: 0x040150A9 RID: 86185
		private static ULSEvent_ _eventBSqmDispatcherStarted;

		// Token: 0x040150AA RID: 86186
		private static ULSEvent_sss _eventWSSFarmBackupRestoreInformation;

		// Token: 0x040150AB RID: 86187
		private static ULSEvent_ssss _eventWSSSiteCollectionBackupRestoreInformation;

		// Token: 0x040150AC RID: 86188
		private static ULSEvent_s _eventULS8066;

		// Token: 0x040150AD RID: 86189
		private static ULSEvent_ss _eventWSSUpgradeWorkItemFailed_ss;

		// Token: 0x040150AE RID: 86190
		private static ULSEvent_ss _eventWSSLocalAccountInFarmWarning;

		// Token: 0x040150AF RID: 86191
		private static ULSEvent_sss _eventWSSAddedDelegatedAdmin;

		// Token: 0x040150B0 RID: 86192
		private static ULSEvent_s _eventWSS_TopologyService_GetEndpoints_Error;

		// Token: 0x040150B1 RID: 86193
		private static ULSEvent_s _eventWSS_TopologyService_EnumerateSharedServiceApplications_Error;

		// Token: 0x040150B2 RID: 86194
		private static ULSEvent_s _eventWSSUsageError_ss;

		// Token: 0x040150B3 RID: 86195
		private static ULSEvent_s _eventWSSUsageWarning_ss;

		// Token: 0x040150B4 RID: 86196
		private static ULSEvent_s _eventWSS_CertificateValidationPolicyRefreshFailure;

		// Token: 0x040150B5 RID: 86197
		private static ULSEvent_s _eventSharedServices_NoOnlineServiceInstancesInLocalFarm;

		// Token: 0x040150B6 RID: 86198
		private static ULSEvent_ss _eventSharedServices_NoOnlineServiceInstancesInRemoteFarm;

		// Token: 0x040150B7 RID: 86199
		private static ULSEvent_ss _eventBdcMetadataException;

		// Token: 0x040150B8 RID: 86200
		private static ULSEvent_sss _eventBdcDatabaseAdapterConnectionException;

		// Token: 0x040150B9 RID: 86201
		private static ULSEvent_ssss _eventBdcDatabaseAdapterExecutionException;

		// Token: 0x040150BA RID: 86202
		private static ULSEvent_ssss _eventBdcWebServiceProxyGenerationException;

		// Token: 0x040150BB RID: 86203
		private static ULSEvent_sssss _eventBdcWebServiceAdapterExecutionException;

		// Token: 0x040150BC RID: 86204
		private static ULSEvent_sssss _eventBdcWebServiceAdapterWebException;

		// Token: 0x040150BD RID: 86205
		private static ULSEvent_ss _eventBdcServiceApplicationProxyUnexpectedException;

		// Token: 0x040150BE RID: 86206
		private static ULSEvent_ss _eventBdcServiceSqlException;

		// Token: 0x040150BF RID: 86207
		private static ULSEvent_sss _eventWSSAddedFarmAdmin;

		// Token: 0x040150C0 RID: 86208
		private static ULSEvent_ss _eventWSS_OnProcessIdentityChangedEventFailure;

		// Token: 0x040150C1 RID: 86209
		private static ULSEvent_ss _eventWSS_OnDependentProcessIdentityChangedEventFailure;

		// Token: 0x040150C2 RID: 86210
		private static ULSEvent_ _eventSharedServices_Claim_NoLocalSigningCertificate;

		// Token: 0x040150C3 RID: 86211
		private static ULSEvent_s _eventSharedServices_Claim_CantCreateSigningCredential;

		// Token: 0x040150C4 RID: 86212
		private static ULSEvent_s _eventSharedServices_Claim_CantEstablishEndPointForContext;

		// Token: 0x040150C5 RID: 86213
		private static ULSEvent_s _eventSharedServices_Claim_CantIssueSecurityToken;

		// Token: 0x040150C6 RID: 86214
		private static ULSEvent_sss _eventSharedServices_Claim_ClaimProviderError;

		// Token: 0x040150C7 RID: 86215
		private static ULSEvent_s _eventWSS_PasswordManagement_AdminServiceDown;

		// Token: 0x040150C8 RID: 86216
		private static ULSEvent_ss _eventSharedServices_NoDefaultServiceEndpoint;

		// Token: 0x040150C9 RID: 86217
		private static ULSEvent_ssss _eventWSS_UsageProviderChange;

		// Token: 0x040150CA RID: 86218
		private static ULSEvent_ssss _eventWSS_CertificateValidationErrorsEncountered;

		// Token: 0x040150CB RID: 86219
		private static ULSEvent_ssisisiis _eventSharedServices_RoundRobinServiceLoadBalancerFailureEvent;

		// Token: 0x040150CC RID: 86220
		private static ULSEvent_ss _eventRequestManagement_PingValidationFailedLow;

		// Token: 0x040150CD RID: 86221
		private static ULSEvent_ss _eventRequestManagement_PingValidationFailedMedium;

		// Token: 0x040150CE RID: 86222
		private static ULSEvent_ss _eventRequestManagement_PingValidationFailedHigh;

		// Token: 0x040150CF RID: 86223
		private static ULSEvent_sss _eventRequestManagement_PingValidationPassed;

		// Token: 0x040150D0 RID: 86224
		private static ULSEvent_s _eventWSS_UsageTableExceededMaxBytes;

		// Token: 0x040150D1 RID: 86225
		private static ULSEvent_ss _eventWSS_ThrottlingSecondStage;

		// Token: 0x040150D2 RID: 86226
		private static ULSEvent_s _eventWSS_CertificateValidationExceededThreshold;

		// Token: 0x040150D3 RID: 86227
		private static ULSEvent_ss _eventWSSSqlServerFailoverDetected;

		// Token: 0x040150D4 RID: 86228
		private static ULSEvent_ss _eventWSSSqlServerFailbackDetected;

		// Token: 0x040150D5 RID: 86229
		private static ULSEvent_s _eventWSS_AuditSiteCollectionAdminAdded;

		// Token: 0x040150D6 RID: 86230
		private static ULSEvent_s _eventWSS_AuditSiteCollectionAdminRemoved;

		// Token: 0x040150D7 RID: 86231
		private static ULSEvent_s _eventWSS_AuditSiteCollectionCreated;

		// Token: 0x040150D8 RID: 86232
		private static ULSEvent_s _eventWSS_AuditSiteCollectionAdminChangeRequested;

		// Token: 0x040150D9 RID: 86233
		private static ULSEvent_s _eventWSS_AuditSiteCollectionCreationRequested;

		// Token: 0x040150DA RID: 86234
		private static ULSEvent_s _eventWSS_FailedToLoadAssemblyWithDifferentGrantSet;

		// Token: 0x040150DB RID: 86235
		private static ULSEvent_ss _eventWSS_AntivirusFailure;

		// Token: 0x040150DC RID: 86236
		private static ULSEvent_ssss _eventWSS_LicenseRenewalTimerJobExecutionFailed;

		// Token: 0x040150DD RID: 86237
		private static ULSEvent_sss _eventWSS_AppStateSyncTimerJobExecutionFailed;

		// Token: 0x040150DE RID: 86238
		private static ULSEvent_sss _eventWSS_FastRevocationTimerJobExecutionFailed;

		// Token: 0x040150DF RID: 86239
		private static ULSEvent_sss _eventWSS_InternalAppStateSyncTimerJobExecutionFailed;

		// Token: 0x040150E0 RID: 86240
		private static ULSEvent_s _eventWSS_DistributedCacheHostIsDown;

		// Token: 0x040150E1 RID: 86241
		private static ULSEvent_s _eventWSS_DistributedCacheItemsEviction;

		// Token: 0x040150E2 RID: 86242
		private static ULSEvent_s _eventWSS_DistributedCacheItemsWillSoonEvict;

		// Token: 0x040150E3 RID: 86243
		private static ULSEvent_sss _eventAppLifecycle_SecretRollFailed;

		// Token: 0x040150E4 RID: 86244
		private static ULSEvent_s _eventWSS_ContextTokenRequestFailed;

		// Token: 0x040150E5 RID: 86245
		private static ULSEvent_ss _eventSPSQLLatencyProvider_Failures;

		// Token: 0x040150E6 RID: 86246
		private static ULSEvent_ss _eventSPSQLLatencyProvider_Latency;

		// Token: 0x040150E7 RID: 86247
		private static ULSEvent_s _eventWSSSiteCreationResult;

		// Token: 0x040150E8 RID: 86248
		private static ULSEvent_ _eventWSS_WnsNotificationFailure;

		// Token: 0x040150E9 RID: 86249
		private static ULSEvent_sss _eventWSS_ScanFailureOnFile;

		// Token: 0x040150EA RID: 86250
		private static ULSEvent_s _eventAuthentication_TokenRefreshFailed_EventId_8347;

		// Token: 0x040150EB RID: 86251
		private static ULSEvent_sis _eventSiteVersionUpgradedWithErrors;

		// Token: 0x040150EC RID: 86252
		private static ULSEvent_sis _eventSiteVersionUpgradedWithSuccess;

		// Token: 0x040150ED RID: 86253
		private static ULSEvent_ss _eventAuthentication_CookieSignatureValidationFailed;

		// Token: 0x040150EE RID: 86254
		private static ULSEvent_s _eventAuthentication_FederatedDirectoryOperationFailed;

		// Token: 0x040150EF RID: 86255
		private static ULSEvent_s _eventAuthorization_DynamicClaimsCheckTimeout;

		// Token: 0x040150F0 RID: 86256
		private static ULSEvent_s _eventAuthorization_DynamicClaimsCheckFailure;

		// Token: 0x040150F1 RID: 86257
		private static ULSEvent_s _eventAuthorization_ClaimMapCacheInitFailure;

		// Token: 0x040150F2 RID: 86258
		private static ULSEvent_ssx _eventAuthorization_DynamicClaimsInitFailure;

		// Token: 0x040150F3 RID: 86259
		private static ULSEvent_ssxsis _eventProcessBoot;

		// Token: 0x040150F4 RID: 86260
		private static ULSEvent_DD _eventCPUSpike;

		// Token: 0x040150F5 RID: 86261
		private static ULSEvent_s _eventAuth_Assert;

		// Token: 0x040150F6 RID: 86262
		private static ULSEvent_s _eventAuthentication_SecurityTokenServiceTimedOut;

		// Token: 0x040150F7 RID: 86263
		private static ULSEvent_ss _eventWSS_ScanAllZeroFile;

		// Token: 0x040150F8 RID: 86264
		private static ULSEvent_sxs _eventSPFarmUpdate;

		// Token: 0x040150F9 RID: 86265
		private static ULSEvent_sxs _eventSPConfigurationDatabaseUpdate;

		// Token: 0x040150FA RID: 86266
		private static ULSEvent_sxs _eventSPWebApplicationUpdate;

		// Token: 0x040150FB RID: 86267
		private static ULSEvent_sxs _eventSPContentDatabaseUpdate;

		// Token: 0x040150FC RID: 86268
		private static ULSEvent_s _eventABSBlobContainerMismatch;

		// Token: 0x040150FD RID: 86269
		private static ULSEvent_sss _eventWSSAzureLoginFailed;

		// Token: 0x040150FE RID: 86270
		private static ULSEvent_s _eventAlwaysOnFeatureOff;

		// Token: 0x040150FF RID: 86271
		private static ULSEvent_s _eventAlwaysOffFeatureOn;

		// Token: 0x04015100 RID: 86272
		private static ULSEvent_s _eventBlockSyncClient_NullObject;

		// Token: 0x04015101 RID: 86273
		private static ULSEvent_s _eventBlockSyncClient_NoDomainGuid;

		// Token: 0x04015102 RID: 86274
		private static ULSEvent_sxss _eventGCFullApproaching;

		// Token: 0x04015103 RID: 86275
		private static ULSEvent_sxsss _eventGCFullPrepCompleted;

		// Token: 0x04015104 RID: 86276
		private static ULSEvent_sxss _eventGCFullStarting;

		// Token: 0x04015105 RID: 86277
		private static ULSEvent_sxssss _eventGCFullCompleted;

		// Token: 0x04015106 RID: 86278
		private static ULSEvent_sxss _eventGCFullTriggeredPrematurely;

		// Token: 0x04015107 RID: 86279
		private static ULSEvent_s _eventWSS_Irm_IpcClient_HrInitTemplateList_RmsConnectionInfo;

		// Token: 0x04015108 RID: 86280
		private static ULSEvent_ _eventWSS_Irm_IpcClient_HrInitTemplateList_SetCertificateContext;

		// Token: 0x04015109 RID: 86281
		private static ULSEvent_x _eventWSS_Irm_IpcClient_HrInitTemplateList_GetTemplateList_Online;

		// Token: 0x0401510A RID: 86282
		private static ULSEvent_x _eventWSS_Irm_IpcClient_HrInitTemplateList_Stop;

		// Token: 0x0401510B RID: 86283
		private static ULSEvent_sssx _eventWSS_Irm_Client_HrInitSignedIL_IpcCreateLicenseFromTemplateID;

		// Token: 0x0401510C RID: 86284
		private static ULSEvent_s _eventSPFD_AADError;

		// Token: 0x0401510D RID: 86285
		private static ULSEvent_s _eventSPFD_AADAuthorizationError;

		// Token: 0x0401510E RID: 86286
		private static ULSEvent_s _eventSPFD_AADAuthenticationError;

		// Token: 0x0401510F RID: 86287
		private static ULSEvent_s _eventSPFD_FDError;

		// Token: 0x04015110 RID: 86288
		private static ULSEvent_s _eventSPFD_Timeout_ReadApi;

		// Token: 0x04015111 RID: 86289
		private static ULSEvent_s _eventSPFD_Throttled_ReadApi;

		// Token: 0x04015112 RID: 86290
		private static ULSEvent_s _eventSPFD_Timeout_LinkCheck;

		// Token: 0x04015113 RID: 86291
		private static ULSEvent_s _eventSPFD_Throttled_LinkCheck;

		// Token: 0x04015114 RID: 86292
		private static ULSEvent_ssss _eventWSS_SpUxGetPolicyTipError;

		// Token: 0x04015115 RID: 86293
		private static ULSEvent_ssss _eventWSS_SpUxOverridePolicyTipError;

		// Token: 0x04015116 RID: 86294
		private static ULSEvent_x _eventWSS_Irm_HrGetRmsTemplates_GetSubscriptionCertServerUrl;

		// Token: 0x04015117 RID: 86295
		private static ULSEvent_ _eventWSS_Irm_HrGetRmsTemplates_SubscriptionCertServerUrlEmpty;

		// Token: 0x04015118 RID: 86296
		private static ULSEvent_s _eventWSS_Irm_HrGetRmsTemplates_EnsureClientForSubscription;

		// Token: 0x04015119 RID: 86297
		private static ULSEvent_x _eventWSS_Irm_HrGetRmsTemplates_GetIrmIpcClientFailed;

		// Token: 0x0401511A RID: 86298
		private static ULSEvent_x _eventWSS_Irm_HrGetRmsTemplates_InitTemplateListFailed;

		// Token: 0x0401511B RID: 86299
		private static ULSEvent_ _eventWSS_Irm_HrGetRmsTemplates_RmsTemplateListEmpty;

		// Token: 0x0401511C RID: 86300
		private static ULSEvent_ss _eventWSS_DistributedCacheCustomProviderError;

		// Token: 0x0401511D RID: 86301
		private static ULSEvent_s _eventWSS_WNS_Send_Notification_Failed;

		// Token: 0x0401511E RID: 86302
		private static ULSEvent_sss _eventWSS_AsyncFeatureActivationFailure;

		// Token: 0x0401511F RID: 86303
		private static ULSEvent_s _eventKillSwitch_Error;

		// Token: 0x04015120 RID: 86304
		private static ULSEvent_s _eventKillSwitch_Info;

		// Token: 0x04015121 RID: 86305
		private static ULSEvent_sss _eventWSS_EndOfSupportNotification;

		// Token: 0x04015122 RID: 86306
		private static ULSEvent_isi _eventULSFloodedEventSuppressedCritical;

		// Token: 0x04015123 RID: 86307
		private static ULSEvent_isi _eventULSFloodedEventSuppressedError;

		// Token: 0x04015124 RID: 86308
		private static ULSEvent_isi _eventULSFloodedEventSuppressedWarning;

		// Token: 0x04015125 RID: 86309
		private static ULSEvent_isi _eventULSFloodedEventSuppressedInformational;

		// Token: 0x04015126 RID: 86310
		private static ULSEvent_isi _eventULSFloodedEventSuppressedVerbose;

		// Token: 0x04015127 RID: 86311
		private static ULSEvent_sxss _eventULSFailedToGetLogPath;

		// Token: 0x04015128 RID: 86312
		private static ULSEvent_sxss _eventULSInvalidUsageLogDirectory;

		// Token: 0x04015129 RID: 86313
		private static ULSEvent_ _eventULSUsageRetentionLimitReached;

		// Token: 0x0401512A RID: 86314
		private static ULSEvent_I _eventULSNotEnoughStorageForLogDirectory;

		// Token: 0x0401512B RID: 86315
		private static ULSEvent_ _eventULSTraceServiceStarted;

		// Token: 0x0401512C RID: 86316
		private static ULSEvent_ _eventULSTraceServiceStopped;

		// Token: 0x0401512D RID: 86317
		private static ULSEvent_sxs _eventULSFailedToCreateTraceLog;

		// Token: 0x0401512E RID: 86318
		private static ULSEvent_sxs _eventULSFailedToCreateUsageLog;

		// Token: 0x0401512F RID: 86319
		private static ULSEvent_i _eventULSNotEnoughFreeSpace;

		// Token: 0x04015130 RID: 86320
		private static ULSEvent_ _eventULSTraceServiceResumed;

		// Token: 0x04015131 RID: 86321
		private static ULSEvent_xs _eventULSUnableToStopUsageLogging;

		// Token: 0x04015132 RID: 86322
		private static ULSEvent_xs _eventULSUnableToStopLogging;

		// Token: 0x04015133 RID: 86323
		private static ULSEvent_ _eventULSUsageLogResumed;

		// Token: 0x04015134 RID: 86324
		private static ULSEvent_i _eventULSTraceLogReachingMaxStorage;

		// Token: 0x04015135 RID: 86325
		private static ULSEvent_i _eventULSUsageLogReachingMaxStorage;

		// Token: 0x04015136 RID: 86326
		private static ULSEvent_ _eventULSTraceRetentionLimitReached;
	}
}
