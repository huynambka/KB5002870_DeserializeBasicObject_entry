using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cobalt.PerformanceTracing;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.FileSync;

namespace Microsoft.FileServices;

internal class SkySyncWrapper : ISkySync
{
	private class VroomSyncView : SyncViewBase
	{
		public static ISyncView Instance = (ISyncView)(object)new VroomSyncView();

		public override ISyncView SummaryView => MinimalSyncView.Instance;

		protected VroomSyncView()
			: base("Vroom", (ViewFieldInfo[])(object)new ViewFieldInfo[32]
			{
				ViewFieldInfo.CheckedOutFileInfo,
				ViewFieldInfo.CobaltInfo,
				ViewFieldInfo.DateCreated,
				ViewFieldInfo.DateCreatedOnClient,
				ViewFieldInfo.DateModified,
				ViewFieldInfo.DateModifiedOnClient,
				ViewFieldInfo.DocumentStream,
				ViewFieldInfo.ETag,
				ViewFieldInfo.FolderChildCount,
				ViewFieldInfo.Hash,
				ViewFieldInfo.ItemChildCount,
				ViewFieldInfo.ItemType,
				ViewFieldInfo.ID,
				ViewFieldInfo.LastBITSCommit,
				ViewFieldInfo.ModifierIdentity,
				ViewFieldInfo.ParentResourceID,
				ViewFieldInfo.Path,
				ViewFieldInfo.Permissions,
				ViewFieldInfo.ProgId,
				ViewFieldInfo.RelationshipName,
				ViewFieldInfo.ResourceID,
				ViewFieldInfo.TotalSize,
				ViewFieldInfo.VersionToken,
				ViewFieldInfo.WriteValidationToken,
				ViewFieldInfo.SharedWithUsers,
				ViewFieldInfo.UnifiedCompliancePolicyUIAction,
				ViewFieldInfo.Author,
				ViewFieldInfo.AppAuthor,
				ViewFieldInfo.DatePictureTaken,
				ViewFieldInfo.SharingLevel,
				ViewFieldInfo.MediaServiceFastMetadata,
				ViewFieldInfo.VirusStatus
			})
		{
		}
	}

	public SkySyncResult ExecuteSync(ISPListWrapper listWrapper, string token, int maxItemCount, bool emitPermissions)
	{
		//IL_0189: Expected O, but got Unknown
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Expected I4, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected O, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Invalid comparison between Unknown and I4
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		SyncToken val = null;
		try
		{
			val = new SyncToken(token, maxItemCount);
			if (val.RawChangeToken != (SPChangeToken)null && val.RawChangeToken.ChangeTime > listWrapper.CurrentChangeToken.ChangeTime)
			{
				SkySyncResult skySyncResult = new SkySyncResult();
				skySyncResult.ResyncAction = SkySyncResyncAction.ReuploadResync;
				skySyncResult.Status = SkySyncStatus.ResyncRequired;
				return skySyncResult;
			}
		}
		catch (Exception innerException)
		{
			SkySyncResult skySyncResult2 = new SkySyncResult();
			skySyncResult2.Exception = new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, innerException, "Provided sync token is malformed");
			skySyncResult2.Status = SkySyncStatus.Failed;
			return skySyncResult2;
		}
		EnumerationQuery val2 = new EnumerationQuery(val, VroomSyncView.Instance, false);
		try
		{
			SyncRequestContext val3 = new SyncRequestContext(new Dictionary<UriParameterType, string>(), Stream.Null, ((SPWebWrapper)((SPListWrapper)listWrapper).Web).WrappedWeb, (ThreadTracer)null);
			SyncClientInfo val4 = new SyncClientInfo();
			val4.ReadCapabilities = (SyncRestrictedFeatures)2;
			val3.ClientInfo = val4;
			val3.EmitSharingLevel = true;
			val3.SyncRestrictions = new SyncRestrictions();
			SyncRequestContext val5 = val3;
			if (emitPermissions)
			{
				SyncClientInfo clientInfo = val5.ClientInfo;
				clientInfo.ReadCapabilities = (SyncRestrictedFeatures)(clientInfo.ReadCapabilities | 0x80);
			}
			SyncQueryResults val6 = QueryExecutor.ExecuteQuery(((SPListWrapper)listWrapper).WrappedList, (ISyncQuery)(object)val2, val5);
			((SyncRecordCollection)val6).FinalizeCollection();
			SkySyncResult skySyncResult3 = new SkySyncResult();
			skySyncResult3.HasMoreResults = ((SyncRecordCollection)val6).SyncToken.RawPageToken != null;
			skySyncResult3.Records = (((int)val6.SyncStatus == 1) ? Enumerable.Empty<SyncRecordBase>() : FlattenSkySyncResults((SyncRecordBase)(object)((SyncRecordCollection)val6).RootRecord, emitPermissions));
			skySyncResult3.Status = SkySyncStatus.Success;
			skySyncResult3.Token = SyncToken.GetEncodedString(((SyncRecordCollection)val6).SyncToken, emitPermissions);
			return skySyncResult3;
		}
		catch (SyncUnableToProcessQueryResultsException ex)
		{
			SyncUnableToProcessQueryResultsException ex2 = ex;
			if ((ex2.IsDeterministic && ((Enum)((SyncQueryBase)val2).ResyncSupport).HasFlag((Enum)(object)(ResyncSupportFlags)2)) || (!ex2.IsDeterministic && ((Enum)((SyncQueryBase)val2).ResyncSupport).HasFlag((Enum)(object)(ResyncSupportFlags)1)))
			{
				ResyncNeededType resyncNeededType = ex2.ResyncNeededType;
				switch (resyncNeededType - 1)
				{
				case 1:
				{
					SkySyncResult skySyncResult5 = new SkySyncResult();
					skySyncResult5.ResyncAction = SkySyncResyncAction.DifferentialResync;
					skySyncResult5.Status = SkySyncStatus.ResyncRequired;
					return skySyncResult5;
				}
				case 0:
				{
					SkySyncResult skySyncResult4 = new SkySyncResult();
					skySyncResult4.ResyncAction = SkySyncResyncAction.ReuploadResync;
					skySyncResult4.Status = SkySyncStatus.ResyncRequired;
					return skySyncResult4;
				}
				}
			}
			SkySyncResult skySyncResult6 = new SkySyncResult();
			skySyncResult6.Exception = (Exception)(object)ex2;
			skySyncResult6.Status = SkySyncStatus.Failed;
			return skySyncResult6;
		}
		catch (Exception exception)
		{
			SkySyncResult skySyncResult7 = new SkySyncResult();
			skySyncResult7.Exception = exception;
			skySyncResult7.Status = SkySyncStatus.Failed;
			return skySyncResult7;
		}
	}

	public string GetCurrentToken(ISPListWrapper listWrapper, bool emitPermissions)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		return SyncToken.GetEncodedString(new SyncToken((IPagingKnowledge)new ChangeLogPageKnowledge(listWrapper.CurrentChangeToken), (SyncKnowledge)null), emitPermissions);
	}

	public string GetTombstoneToken(ISPListWrapper listWrapper, int maxItemCount, bool emitPermissions)
	{
		return SyncToken.GetEncodedString(SyncToken.GetTombstoneEnumerationToken(((SPListWrapper)listWrapper).WrappedList, maxItemCount), emitPermissions);
	}

	private static IEnumerable<SyncRecordBase> FlattenSkySyncResults(SyncRecordBase rootRecord, bool permissionMode)
	{
		Stack<SyncRecordBase> recordStack = new Stack<SyncRecordBase>();
		recordStack.Push(rootRecord);
		while (recordStack.Count > 0)
		{
			SyncRecordBase parentSyncRecord = recordStack.Pop();
			if (!permissionMode || parentSyncRecord.IsDeleted || (int)parentSyncRecord.Permissions != 0)
			{
				yield return parentSyncRecord;
			}
			if ((int)parentSyncRecord.ItemType != 2 || parentSyncRecord.Items == null)
			{
				continue;
			}
			foreach (SyncRecordBase item in parentSyncRecord.Items.Reverse())
			{
				recordStack.Push(item);
			}
		}
	}
}
