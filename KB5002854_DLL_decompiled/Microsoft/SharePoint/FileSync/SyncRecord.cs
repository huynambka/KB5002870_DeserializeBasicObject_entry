using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.FileSync;

internal class SyncRecord : SyncRecordBase
{
	private static Guid s_PreserveOriginatorIdForOneNoteFilesId = new Guid("FA128E21-45E1-4CF2-9FCC-5FD1EAB60FA6");

	public KeyValuePair<string, string>? ModifierIdentity
	{
		get
		{
			if (!base.IsDirty && ContainsField(SyncRecordField.ModifierIdentity))
			{
				return (KeyValuePair<string, string>?)base[SyncRecordField.ModifierIdentity];
			}
			return null;
		}
		set
		{
			base[SyncRecordField.ModifierIdentity] = value;
		}
	}

	public string ProgId
	{
		get
		{
			if (ContainsField(SyncRecordField.ProgId))
			{
				return (string)base[SyncRecordField.ProgId];
			}
			return null;
		}
		set
		{
			base[SyncRecordField.ProgId] = value;
		}
	}

	public DateTime DateModified
	{
		get
		{
			if (ContainsField(SyncRecordField.DateModified))
			{
				return (DateTime)base[SyncRecordField.DateModified];
			}
			return DateTime.MinValue;
		}
		set
		{
			base[SyncRecordField.DateModified] = value;
		}
	}

	public CobaltInformation CobaltInformation
	{
		get
		{
			if (ContainsField(SyncRecordField.CobaltInformation))
			{
				return (CobaltInformation)base[SyncRecordField.CobaltInformation];
			}
			return null;
		}
		set
		{
			base[SyncRecordField.CobaltInformation] = value;
		}
	}

	private static bool ShouldPreserveOriginatorIdForOneNoteFiles => !SPKillSwitch.IsActivated(s_PreserveOriginatorIdForOneNoteFilesId, "06/05/2017", "PreserveOriginatorIdForOneNoteFiles");

	protected SyncRecord(SyncRequestContext syncRequestContext = null)
	{
		base.SyncRequestContext = syncRequestContext;
	}

	public SyncRecord(SPList list)
		: this()
	{
		InitFromList(list, initTotalSize: false);
	}

	public SyncRecord(SPList list, bool initTotalSize)
		: this()
	{
		InitFromList(list, initTotalSize);
	}

	public SyncRecord(SPListItem item, ISyncView view, SyncRequestContext syncRequestContext = null)
		: this(syncRequestContext)
	{
		InitSyncRecord(item, view, recalcHashIfRequired: true);
	}

	public SyncRecord(SPListItem item, ISyncView view, bool recalcHashIfRequired, SyncRequestContext syncRequestContext = null)
		: this(syncRequestContext)
	{
		InitSyncRecord(item, view, recalcHashIfRequired);
	}

	public SyncRecord(SPListItem item, ISyncView view, bool recalcHashIfRequired, bool forceRecalculateHash, SyncRequestContext syncRequestContext = null)
		: this(syncRequestContext)
	{
		base.ForceRecalculateHash = forceRecalculateHash;
		InitSyncRecord(item, view, recalcHashIfRequired);
	}

	private void InitSyncRecord(SPListItem item, ISyncView view, bool recalcHashIfRequired)
	{
		if (item == null)
		{
			throw new SyncArgumentNullException("item");
		}
		base.ItemType = ((SPFileSystemObjectType.Folder != item.FileSystemObjectType) ? SyncItemType.Document : SyncItemType.Folder);
		CopyDataFromListItem(item, view, recalcHashIfRequired);
		base.Key = base.ResourceID;
		base.ParentKey = base.ParentResourceID;
	}

	public static SyncRecord CreateTombstone(SPChangeItem change)
	{
		string resourceId = SyncUtils.ResourceIdFromUniqueId(change.UniqueId);
		string parentResourceId = null;
		if (change.ParentDocId.HasValue)
		{
			parentResourceId = SyncUtils.ResourceIdFromUniqueId(change.ParentDocId.Value);
		}
		return CreateTombstone(SyncUtils.GetItemTypeForFSObjType(change.DocsType), resourceId, parentResourceId, change.ProgId, change.OriginatorId, change.Time, shouldSetExtendedProperties: false, null, 0L, null);
	}

	public static SyncRecord CreateTombstone(SPChangeItem.SPChangeChildInfo change, bool shouldSetExtendedProperties)
	{
		string resourceId = SyncUtils.ResourceIdFromUniqueId(change.DocId);
		string parentResourceId = SyncUtils.ResourceIdFromUniqueId(change.ParentDocId);
		return CreateTombstone(SyncUtils.GetItemTypeForFSObjType(change.DocsType), resourceId, parentResourceId, change.ProgId, change.OriginatorId, change.ParentChange.Time, shouldSetExtendedProperties, change.InternalLeafName, change.InternalSize, change.InternalHash);
	}

	internal static SyncRecord CreateTombstone(SyncItemType type, string resourceId, string parentResourceId, string strProgId, Guid originatorId, DateTime dateModified, bool shouldSetExtendedProperties, string relationShipName, long size, byte[] hash)
	{
		SyncRecord syncRecord = new SyncRecord();
		syncRecord.ItemType = type;
		syncRecord.ResourceID = resourceId;
		syncRecord.ParentResourceID = parentResourceId;
		syncRecord.IsDeleted = true;
		syncRecord.Key = resourceId;
		syncRecord.ParentKey = parentResourceId;
		syncRecord.ProgId = strProgId;
		syncRecord.OriginatorId = originatorId;
		SyncRecord syncRecord2 = syncRecord;
		syncRecord2.DateModified = dateModified;
		if (shouldSetExtendedProperties)
		{
			syncRecord2.RelationshipName = SPResourcePath.FromDecodedUrl(relationShipName);
			syncRecord2.TotalSize = size.ToString(CultureInfo.InvariantCulture);
			syncRecord2.Hash = hash;
		}
		return syncRecord2;
	}

	internal bool GenerateLastCommittedRecordIfNecessary(out SyncRecord lastRecord)
	{
		lastRecord = null;
		if (base.LastBITSCommitStreamInfo == null)
		{
			return false;
		}
		if (!SyncUtils.CompareETags(base.LastBITSCommitStreamInfo.FinalETag, base.ETag))
		{
			return false;
		}
		if (base.DefaultStream.StreamEqualTo(base.LastBITSCommitStreamInfo))
		{
			return false;
		}
		lastRecord = new SyncRecord();
		lastRecord[SyncRecordField.ResourceID] = base[SyncRecordField.ResourceID];
		lastRecord[SyncRecordField.DateCreated] = base[SyncRecordField.DateCreated];
		lastRecord[SyncRecordField.DateModified] = base[SyncRecordField.DateModified];
		lastRecord[SyncRecordField.Path] = base[SyncRecordField.Path];
		lastRecord.CopyDataFromBITSStreamInfo(base.LastBITSCommitStreamInfo);
		lastRecord.DefaultStream.PreAuthURL = base.DefaultStream.PreAuthURL;
		lastRecord.OriginatorId = base.OriginatorId;
		base.OriginatorId = Guid.Empty;
		return true;
	}

	internal void ClearOriginatorIdIfNecessary()
	{
		if (base.LastBITSCommitStreamInfo != null && SyncUtils.CompareETags(base.LastBITSCommitStreamInfo.FinalETag, base.ETag, "ClearOriginatorIdIfNecessary") && !base.DefaultStream.StreamEqualTo(base.LastBITSCommitStreamInfo))
		{
			if (ShouldPreserveOriginatorIdForOneNoteFiles && base.DefaultStream.XorHash == null && (SyncUtils.IsOneNoteFile(base.RelationshipName) || SyncUtils.IsWBXFile(base.RelationshipName)))
			{
				ULS.SendTraceTag(23212957u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Not clearing OriginatorId for OneNote file {0}", base.ResourceID);
			}
			else
			{
				base.OriginatorId = Guid.Empty;
			}
		}
	}
}
