using System;
using System.IO;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200346B RID: 13419
	internal sealed class SyncChange : SyncRecordBase, IEquatable<SyncChange>
	{
		// Token: 0x0601F514 RID: 128276 RVA: 0x00AC2F23 File Offset: 0x00AC1123
		public SyncChange()
			: this(SyncView.NotSet)
		{
		}

		// Token: 0x0601F515 RID: 128277 RVA: 0x00AC2F2C File Offset: 0x00AC112C
		public SyncChange(SyncView view)
		{
			this.View = view;
			base.IsDeleted = false;
			this.WriteStatus = WriteStatus.Unknown;
			this.DateModified = DateTime.MinValue;
		}

		// Token: 0x0601F516 RID: 128278 RVA: 0x00AC2F55 File Offset: 0x00AC1155
		public SyncChange(SPList list)
			: this()
		{
			base.InitFromList(list, false);
		}

		// Token: 0x0601F517 RID: 128279 RVA: 0x00AC2F68 File Offset: 0x00AC1168
		private SyncChange(SPListItem item, ISyncView view)
			: this()
		{
			if (item == null)
			{
				throw new SyncNotSupportedException("The file or folder doesn't associate with a list item.");
			}
			base.ItemType = ((SPFileSystemObjectType.Folder == item.FileSystemObjectType) ? SyncItemType.Folder : SyncItemType.Document);
			if (base.ItemType != SyncItemType.Folder && base.ItemType != SyncItemType.Document)
			{
				ULS.SendTraceTag(4485442U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncChange: invalid item type[{0}]", new object[] { base.ItemType });
				throw new SyncServerException("Invalid item type");
			}
			base.CopyDataFromListItem(item, view);
			base.Key = base.ResourceID;
			base.ParentKey = base.ParentResourceID;
		}

		// Token: 0x0601F518 RID: 128280 RVA: 0x00AC3005 File Offset: 0x00AC1205
		public SyncChange(ISPFileSyncObject fileSyncObj, ISyncView view, string currentETag)
			: this(fileSyncObj.Item, view)
		{
			base.ETag = currentETag;
		}

		// Token: 0x0601F519 RID: 128281 RVA: 0x00AC301C File Offset: 0x00AC121C
		public SyncChange(SPFile file, string currentETag, SPFileBITSStreamInfo bitsStreamInfo, bool isReplay, SyncRequestContext syncRequestContext)
			: this()
		{
			base.CopyDataFromListItem(file.Item, SyncViews.SkyDriveCrudView.Instance);
			bool flag = (syncRequestContext == null || !syncRequestContext.IsMacBetaClient) && this.ShouldReturnDummyETag(bitsStreamInfo);
			base.CopyDataFromBITSStreamInfo(bitsStreamInfo);
			base.ETag = (flag ? (currentETag + ",") : currentETag);
			this.IsReplay = isReplay;
			if (syncRequestContext != null && syncRequestContext.PerformanceTracer != null)
			{
				this.PerformanceTrace = syncRequestContext.PerformanceTracer.GetCurrentTrace();
			}
		}

		// Token: 0x1700A180 RID: 41344
		// (get) Token: 0x0601F51A RID: 128282 RVA: 0x00AC30A2 File Offset: 0x00AC12A2
		// (set) Token: 0x0601F51B RID: 128283 RVA: 0x00AC30AA File Offset: 0x00AC12AA
		public CrudUpdateType CrudUpdateType { get; set; }

		// Token: 0x1700A181 RID: 41345
		// (get) Token: 0x0601F51C RID: 128284 RVA: 0x00AC30B3 File Offset: 0x00AC12B3
		// (set) Token: 0x0601F51D RID: 128285 RVA: 0x00AC30BB File Offset: 0x00AC12BB
		public bool IsReplay { get; set; }

		// Token: 0x1700A182 RID: 41346
		// (get) Token: 0x0601F51E RID: 128286 RVA: 0x00AC30C4 File Offset: 0x00AC12C4
		// (set) Token: 0x0601F51F RID: 128287 RVA: 0x00AC30CC File Offset: 0x00AC12CC
		public string OldETag { get; set; }

		// Token: 0x1700A183 RID: 41347
		// (get) Token: 0x0601F520 RID: 128288 RVA: 0x00AC30D5 File Offset: 0x00AC12D5
		// (set) Token: 0x0601F521 RID: 128289 RVA: 0x00AC30DD File Offset: 0x00AC12DD
		public WriteMode WriteMode { get; set; }

		// Token: 0x1700A184 RID: 41348
		// (get) Token: 0x0601F522 RID: 128290 RVA: 0x00AC30E6 File Offset: 0x00AC12E6
		// (set) Token: 0x0601F523 RID: 128291 RVA: 0x00AC30EE File Offset: 0x00AC12EE
		public WriteStatus WriteStatus { get; set; }

		// Token: 0x1700A185 RID: 41349
		// (get) Token: 0x0601F524 RID: 128292 RVA: 0x00AC30F7 File Offset: 0x00AC12F7
		// (set) Token: 0x0601F525 RID: 128293 RVA: 0x00AC30FF File Offset: 0x00AC12FF
		public SyncView View { get; set; }

		// Token: 0x1700A186 RID: 41350
		// (get) Token: 0x0601F526 RID: 128294 RVA: 0x00AC3108 File Offset: 0x00AC1308
		// (set) Token: 0x0601F527 RID: 128295 RVA: 0x00AC3110 File Offset: 0x00AC1310
		public MemoryStream DocumentContent { get; set; }

		// Token: 0x1700A187 RID: 41351
		// (get) Token: 0x0601F528 RID: 128296 RVA: 0x00AC3119 File Offset: 0x00AC1319
		// (set) Token: 0x0601F529 RID: 128297 RVA: 0x00AC3136 File Offset: 0x00AC1336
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

		// Token: 0x1700A188 RID: 41352
		// (get) Token: 0x0601F52A RID: 128298 RVA: 0x00AC3145 File Offset: 0x00AC1345
		public long BytesCommitted
		{
			get
			{
				if (this.m_defaultStream != null)
				{
					return this.m_defaultStream.Size;
				}
				return 0L;
			}
		}

		// Token: 0x1700A189 RID: 41353
		// (get) Token: 0x0601F52B RID: 128299 RVA: 0x00AC315D File Offset: 0x00AC135D
		public Guid FragmentSessionID
		{
			get
			{
				if (this.m_defaultStream != null)
				{
					return this.m_defaultStream.FragmentId;
				}
				return Guid.Empty;
			}
		}

		// Token: 0x1700A18A RID: 41354
		// (get) Token: 0x0601F52C RID: 128300 RVA: 0x00AC3178 File Offset: 0x00AC1378
		public long DataSize
		{
			get
			{
				if (this.m_defaultStream != null)
				{
					return this.m_defaultStream.Size;
				}
				return 0L;
			}
		}

		// Token: 0x1700A18B RID: 41355
		// (get) Token: 0x0601F52D RID: 128301 RVA: 0x00AC3190 File Offset: 0x00AC1390
		public DateTime DateModifiedOnClient
		{
			get
			{
				if (base.ContainsField(SyncRecordField.DateModifiedOnClient))
				{
					return (DateTime)base[SyncRecordField.DateModifiedOnClient];
				}
				return DateTime.MinValue;
			}
		}

		// Token: 0x1700A18C RID: 41356
		// (get) Token: 0x0601F52E RID: 128302 RVA: 0x00AC31AD File Offset: 0x00AC13AD
		public DateTime DateCreatedOnClient
		{
			get
			{
				if (base.ContainsField(SyncRecordField.DateCreatedOnClient))
				{
					return (DateTime)base[SyncRecordField.DateCreatedOnClient];
				}
				return DateTime.MinValue;
			}
		}

		// Token: 0x1700A18D RID: 41357
		// (get) Token: 0x0601F52F RID: 128303 RVA: 0x00AC31CA File Offset: 0x00AC13CA
		// (set) Token: 0x0601F530 RID: 128304 RVA: 0x00AC31D2 File Offset: 0x00AC13D2
		internal PerformanceTrace PerformanceTrace { get; private set; }

		// Token: 0x1700A18E RID: 41358
		// (get) Token: 0x0601F531 RID: 128305 RVA: 0x00AC31DB File Offset: 0x00AC13DB
		internal bool IsFileCopyChange
		{
			get
			{
				return base.DefaultStream != null && base.DefaultStream.SourceSegment != null;
			}
		}

		// Token: 0x1700A18F RID: 41359
		// (get) Token: 0x0601F532 RID: 128306 RVA: 0x00AC31F8 File Offset: 0x00AC13F8
		internal byte[] ExpectedFinalDataHash
		{
			get
			{
				if (this.m_defaultStream != null)
				{
					return this.m_defaultStream.ExpectedFinalDataHash;
				}
				return null;
			}
		}

		// Token: 0x0601F533 RID: 128307 RVA: 0x00AC3210 File Offset: 0x00AC1410
		public bool Equals(SyncChange other)
		{
			return !object.ReferenceEquals(other, null) && (object.ReferenceEquals(this, other) || (base.ETag.Equals(other.ETag) && base.InternalID.Equals(other.InternalID) && base.ResourceID.Equals(other.ResourceID) && base.ParentResourceID.Equals(other.ResourceID)));
		}

		// Token: 0x0601F534 RID: 128308 RVA: 0x00AC3284 File Offset: 0x00AC1484
		public override int GetHashCode()
		{
			int num = ((base.ETag == null) ? 0 : base.ETag.GetHashCode());
			int num2 = (base.ContainsField(SyncRecordField.ID) ? 0 : base.InternalID.GetHashCode());
			int num3 = ((base.ResourceID == null) ? 0 : base.ResourceID.GetHashCode());
			int num4 = ((base.ParentResourceID == null) ? 0 : base.ParentResourceID.GetHashCode());
			return num ^ num2 ^ num3 ^ num4;
		}

		// Token: 0x0601F535 RID: 128309 RVA: 0x00AC32FC File Offset: 0x00AC14FC
		private bool ShouldReturnDummyETag(SPFileBITSStreamInfo bitsStreamInfo)
		{
			bool flag = false;
			if (!base.DefaultStream.StreamEqualTo(bitsStreamInfo))
			{
				ULS.SendTraceTag(16876947U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Will return dummy ETag.");
				flag = true;
			}
			return flag;
		}
	}
}
