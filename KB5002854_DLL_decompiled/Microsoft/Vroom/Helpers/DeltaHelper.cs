using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using Cobalt.PerformanceTracing;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileSync;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Helpers;

[ServiceImplementation(typeof(IDeltaHelper))]
internal class DeltaHelper : IDeltaHelper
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

	public SkySyncResult ExecuteSync(ISPList list, string token, int maxItemCount, bool emitPermissions)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_019b: Expected O, but got Unknown
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Expected I4, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected O, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Invalid comparison between Unknown and I4
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		SyncToken val = null;
		try
		{
			val = new SyncToken(token, maxItemCount);
			if (val.RawChangeToken != (SPChangeToken)null && val.RawChangeToken.ChangeTime > SPWrapperBase<SPList>.Unwrap(list).CurrentChangeToken.ChangeTime)
			{
				SkySyncResult skySyncResult = new SkySyncResult();
				skySyncResult.ResyncAction = SkySyncResyncAction.ReuploadResync;
				skySyncResult.Status = SkySyncStatus.ResyncRequired;
				return skySyncResult;
			}
		}
		catch (Exception ex)
		{
			SkySyncResult skySyncResult2 = new SkySyncResult();
			skySyncResult2.Exception = (Exception)(object)FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, ex, "Provided sync token is malformed")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36771859u));
			skySyncResult2.Status = SkySyncStatus.Failed;
			return skySyncResult2;
		}
		EnumerationQuery val2 = new EnumerationQuery(val, VroomSyncView.Instance, false);
		try
		{
			SyncRequestContext val3 = new SyncRequestContext(new Dictionary<UriParameterType, string>(), Stream.Null, SPWrapperBase<SPWeb>.Unwrap(list.Web), (HttpContextBase)new HttpContextWrapper(HttpContext.Current), (ThreadTracer)null);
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
			SyncQueryResults val6 = QueryExecutor.ExecuteQuery(SPWrapperBase<SPList>.Unwrap(list), (ISyncQuery)(object)val2, val5);
			((SyncRecordCollection)val6).FinalizeCollection();
			SkySyncResult skySyncResult3 = new SkySyncResult();
			skySyncResult3.HasMoreResults = ((SyncRecordCollection)val6).SyncToken.RawPageToken != null;
			skySyncResult3.Records = (((int)val6.SyncStatus == 1) ? Enumerable.Empty<SyncRecordBase>() : FlattenSkySyncResults((SyncRecordBase)(object)((SyncRecordCollection)val6).RootRecord, emitPermissions));
			skySyncResult3.Status = SkySyncStatus.Success;
			skySyncResult3.Token = SyncToken.GetEncodedString(((SyncRecordCollection)val6).SyncToken, emitPermissions);
			return skySyncResult3;
		}
		catch (SyncUnableToProcessQueryResultsException ex2)
		{
			SyncUnableToProcessQueryResultsException ex3 = ex2;
			if ((ex3.IsDeterministic && ((Enum)((SyncQueryBase)val2).ResyncSupport).HasFlag((Enum)(object)(ResyncSupportFlags)2)) || (!ex3.IsDeterministic && ((Enum)((SyncQueryBase)val2).ResyncSupport).HasFlag((Enum)(object)(ResyncSupportFlags)1)))
			{
				ResyncNeededType resyncNeededType = ex3.ResyncNeededType;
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
			skySyncResult6.Exception = (Exception)(object)ex3;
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

	public string GetCurrentToken(ISPList list, bool emitPermissions)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		return SyncToken.GetEncodedString(new SyncToken((IPagingKnowledge)new ChangeLogPageKnowledge(SPWrapperBase<SPList>.Unwrap(list).CurrentChangeToken), (SyncKnowledge)null), emitPermissions);
	}

	public string GetTombstoneToken(ISPList list, int maxItemCount, bool emitPermissions)
	{
		return SyncToken.GetEncodedString(SyncToken.GetTombstoneEnumerationToken(SPWrapperBase<SPList>.Unwrap(list), maxItemCount), emitPermissions);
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
