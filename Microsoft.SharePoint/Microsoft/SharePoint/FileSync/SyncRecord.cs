using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200346A RID: 13418
	internal class SyncRecord : SyncRecordBase
	{
		// Token: 0x0601F4FE RID: 128254 RVA: 0x00AC2AAE File Offset: 0x00AC0CAE
		protected SyncRecord(SyncRequestContext syncRequestContext = null)
		{
			base.SyncRequestContext = syncRequestContext;
		}

		// Token: 0x0601F4FF RID: 128255 RVA: 0x00AC2ABD File Offset: 0x00AC0CBD
		public SyncRecord(SPList list)
			: this(null)
		{
			base.InitFromList(list, false);
		}

		// Token: 0x0601F500 RID: 128256 RVA: 0x00AC2ACE File Offset: 0x00AC0CCE
		public SyncRecord(SPList list, bool initTotalSize)
			: this(null)
		{
			base.InitFromList(list, initTotalSize);
		}

		// Token: 0x0601F501 RID: 128257 RVA: 0x00AC2ADF File Offset: 0x00AC0CDF
		public SyncRecord(SPListItem item, ISyncView view, SyncRequestContext syncRequestContext = null)
			: this(syncRequestContext)
		{
			this.InitSyncRecord(item, view, true);
		}

		// Token: 0x0601F502 RID: 128258 RVA: 0x00AC2AF1 File Offset: 0x00AC0CF1
		public SyncRecord(SPListItem item, ISyncView view, bool recalcHashIfRequired, SyncRequestContext syncRequestContext = null)
			: this(syncRequestContext)
		{
			this.InitSyncRecord(item, view, recalcHashIfRequired);
		}

		// Token: 0x0601F503 RID: 128259 RVA: 0x00AC2B04 File Offset: 0x00AC0D04
		public SyncRecord(SPListItem item, ISyncView view, bool recalcHashIfRequired, bool forceRecalculateHash, SyncRequestContext syncRequestContext = null)
			: this(syncRequestContext)
		{
			base.ForceRecalculateHash = forceRecalculateHash;
			this.InitSyncRecord(item, view, recalcHashIfRequired);
		}

		// Token: 0x0601F504 RID: 128260 RVA: 0x00AC2B20 File Offset: 0x00AC0D20
		private void InitSyncRecord(SPListItem item, ISyncView view, bool recalcHashIfRequired)
		{
			if (item == null)
			{
				throw new SyncArgumentNullException("item");
			}
			base.ItemType = ((SPFileSystemObjectType.Folder == item.FileSystemObjectType) ? SyncItemType.Folder : SyncItemType.Document);
			base.CopyDataFromListItem(item, view, recalcHashIfRequired);
			base.Key = base.ResourceID;
			base.ParentKey = base.ParentResourceID;
		}

		// Token: 0x0601F505 RID: 128261 RVA: 0x00AC2B70 File Offset: 0x00AC0D70
		public static SyncRecord CreateTombstone(SPChangeItem change)
		{
			string text = SyncUtils.ResourceIdFromUniqueId(change.UniqueId);
			string text2 = null;
			if (change.ParentDocId != null)
			{
				text2 = SyncUtils.ResourceIdFromUniqueId(change.ParentDocId.Value);
			}
			return SyncRecord.CreateTombstone(SyncUtils.GetItemTypeForFSObjType(change.DocsType), text, text2, change.ProgId, change.OriginatorId, change.Time, false, null, 0L, null);
		}

		// Token: 0x0601F506 RID: 128262 RVA: 0x00AC2BD8 File Offset: 0x00AC0DD8
		public static SyncRecord CreateTombstone(SPChangeItem.SPChangeChildInfo change, bool shouldSetExtendedProperties)
		{
			string text = SyncUtils.ResourceIdFromUniqueId(change.DocId);
			string text2 = SyncUtils.ResourceIdFromUniqueId(change.ParentDocId);
			return SyncRecord.CreateTombstone(SyncUtils.GetItemTypeForFSObjType(change.DocsType), text, text2, change.ProgId, change.OriginatorId, change.ParentChange.Time, shouldSetExtendedProperties, change.InternalLeafName, change.InternalSize, change.InternalHash);
		}

		// Token: 0x0601F507 RID: 128263 RVA: 0x00AC2C3C File Offset: 0x00AC0E3C
		internal static SyncRecord CreateTombstone(SyncItemType type, string resourceId, string parentResourceId, string strProgId, Guid originatorId, DateTime dateModified, bool shouldSetExtendedProperties, string relationShipName, long size, byte[] hash)
		{
			SyncRecord syncRecord = new SyncRecord(null)
			{
				ItemType = type,
				ResourceID = resourceId,
				ParentResourceID = parentResourceId,
				IsDeleted = true,
				Key = resourceId,
				ParentKey = parentResourceId,
				ProgId = strProgId,
				OriginatorId = originatorId
			};
			syncRecord.DateModified = dateModified;
			if (shouldSetExtendedProperties)
			{
				syncRecord.RelationshipName = SPResourcePath.FromDecodedUrl(relationShipName);
				syncRecord.TotalSize = size.ToString(CultureInfo.InvariantCulture);
				syncRecord.Hash = hash;
			}
			return syncRecord;
		}

		// Token: 0x1700A17B RID: 41339
		// (get) Token: 0x0601F508 RID: 128264 RVA: 0x00AC2CC0 File Offset: 0x00AC0EC0
		// (set) Token: 0x0601F509 RID: 128265 RVA: 0x00AC2CF6 File Offset: 0x00AC0EF6
		public KeyValuePair<string, string>? ModifierIdentity
		{
			get
			{
				if (!base.IsDirty && base.ContainsField(SyncRecordField.ModifierIdentity))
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

		// Token: 0x1700A17C RID: 41340
		// (get) Token: 0x0601F50A RID: 128266 RVA: 0x00AC2D06 File Offset: 0x00AC0F06
		// (set) Token: 0x0601F50B RID: 128267 RVA: 0x00AC2D21 File Offset: 0x00AC0F21
		public string ProgId
		{
			get
			{
				if (base.ContainsField(SyncRecordField.ProgId))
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

		// Token: 0x1700A17D RID: 41341
		// (get) Token: 0x0601F50C RID: 128268 RVA: 0x00AC2D2C File Offset: 0x00AC0F2C
		// (set) Token: 0x0601F50D RID: 128269 RVA: 0x00AC2D49 File Offset: 0x00AC0F49
		public DateTime DateModified
		{
			get
			{
				if (base.ContainsField(SyncRecordField.DateModified))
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

		// Token: 0x1700A17E RID: 41342
		// (get) Token: 0x0601F50E RID: 128270 RVA: 0x00AC2D58 File Offset: 0x00AC0F58
		// (set) Token: 0x0601F50F RID: 128271 RVA: 0x00AC2D73 File Offset: 0x00AC0F73
		public CobaltInformation CobaltInformation
		{
			get
			{
				if (base.ContainsField(SyncRecordField.CobaltInformation))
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

		// Token: 0x0601F510 RID: 128272 RVA: 0x00AC2D80 File Offset: 0x00AC0F80
		internal bool GenerateLastCommittedRecordIfNecessary(out SyncRecord lastRecord)
		{
			lastRecord = null;
			if (base.LastBITSCommitStreamInfo == null)
			{
				return false;
			}
			if (!SyncUtils.CompareETags(base.LastBITSCommitStreamInfo.FinalETag, base.ETag, null))
			{
				return false;
			}
			if (base.DefaultStream.StreamEqualTo(base.LastBITSCommitStreamInfo))
			{
				return false;
			}
			lastRecord = new SyncRecord(null);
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

		// Token: 0x0601F511 RID: 128273 RVA: 0x00AC2E50 File Offset: 0x00AC1050
		internal void ClearOriginatorIdIfNecessary()
		{
			if (base.LastBITSCommitStreamInfo != null && SyncUtils.CompareETags(base.LastBITSCommitStreamInfo.FinalETag, base.ETag, "ClearOriginatorIdIfNecessary") && !base.DefaultStream.StreamEqualTo(base.LastBITSCommitStreamInfo))
			{
				if (SyncRecord.ShouldPreserveOriginatorIdForOneNoteFiles && base.DefaultStream.XorHash == null && (SyncUtils.IsOneNoteFile(base.RelationshipName) || SyncUtils.IsWBXFile(base.RelationshipName)))
				{
					ULS.SendTraceTag(23212957U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Not clearing OriginatorId for OneNote file {0}", new object[] { base.ResourceID });
					return;
				}
				base.OriginatorId = Guid.Empty;
			}
		}

		// Token: 0x1700A17F RID: 41343
		// (get) Token: 0x0601F512 RID: 128274 RVA: 0x00AC2EF9 File Offset: 0x00AC10F9
		private static bool ShouldPreserveOriginatorIdForOneNoteFiles
		{
			get
			{
				return !SPKillSwitch.IsActivated(SyncRecord.s_PreserveOriginatorIdForOneNoteFilesId, "06/05/2017", "PreserveOriginatorIdForOneNoteFiles");
			}
		}

		// Token: 0x04019BEB RID: 105451
		private static Guid s_PreserveOriginatorIdForOneNoteFilesId = new Guid("FA128E21-45E1-4CF2-9FCC-5FD1EAB60FA6");
	}
}
