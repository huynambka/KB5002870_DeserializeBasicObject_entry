using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BD0 RID: 7120
	[DataContract]
	internal class IRReference : IRStorageEntityBase
	{
		// Token: 0x17005638 RID: 22072
		// (get) Token: 0x06011A5C RID: 72284 RVA: 0x006D54BA File Offset: 0x006D36BA
		// (set) Token: 0x06011A5D RID: 72285 RVA: 0x006D54C4 File Offset: 0x006D36C4
		[DataMember]
		internal Guid ReferenceId
		{
			get
			{
				return this.referenceId;
			}
			set
			{
				this.referenceId = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<Guid>(() => new IRReference().ReferenceId));
			}
		}

		// Token: 0x17005639 RID: 22073
		// (get) Token: 0x06011A5E RID: 72286 RVA: 0x006D5522 File Offset: 0x006D3722
		// (set) Token: 0x06011A5F RID: 72287 RVA: 0x006D552C File Offset: 0x006D372C
		[DataMember]
		internal string Title
		{
			get
			{
				return this.title;
			}
			set
			{
				this.title = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().Title));
			}
		}

		// Token: 0x1700563A RID: 22074
		// (get) Token: 0x06011A60 RID: 72288 RVA: 0x006D558A File Offset: 0x006D378A
		// (set) Token: 0x06011A61 RID: 72289 RVA: 0x006D5594 File Offset: 0x006D3794
		[DataMember]
		internal bool Inaccessible
		{
			get
			{
				return this.inaccessible;
			}
			set
			{
				this.inaccessible = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<bool>(() => new IRReference().Inaccessible));
			}
		}

		// Token: 0x1700563B RID: 22075
		// (get) Token: 0x06011A62 RID: 72290 RVA: 0x006D55F2 File Offset: 0x006D37F2
		// (set) Token: 0x06011A63 RID: 72291 RVA: 0x006D55FC File Offset: 0x006D37FC
		[DataMember]
		internal DateTime InaccessibleDateTime
		{
			get
			{
				return this.inaccessibleDateTime;
			}
			set
			{
				this.inaccessibleDateTime = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<DateTime>(() => new IRReference().InaccessibleDateTime));
			}
		}

		// Token: 0x1700563C RID: 22076
		// (get) Token: 0x06011A64 RID: 72292 RVA: 0x006D565A File Offset: 0x006D385A
		// (set) Token: 0x06011A65 RID: 72293 RVA: 0x006D5664 File Offset: 0x006D3864
		[DataMember]
		internal DateTime LastSyncDateTime
		{
			get
			{
				return this.lastSyncDateTime;
			}
			set
			{
				this.lastSyncDateTime = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<DateTime>(() => new IRReference().LastSyncDateTime));
			}
		}

		// Token: 0x1700563D RID: 22077
		// (get) Token: 0x06011A66 RID: 72294 RVA: 0x006D56C2 File Offset: 0x006D38C2
		// (set) Token: 0x06011A67 RID: 72295 RVA: 0x006D56CC File Offset: 0x006D38CC
		[DataMember]
		internal Guid OwnerTenantId
		{
			get
			{
				return this.ownerTenantId;
			}
			set
			{
				this.ownerTenantId = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<Guid>(() => new IRReference().OwnerTenantId));
			}
		}

		// Token: 0x1700563E RID: 22078
		// (get) Token: 0x06011A68 RID: 72296 RVA: 0x006D572A File Offset: 0x006D392A
		// (set) Token: 0x06011A69 RID: 72297 RVA: 0x006D5734 File Offset: 0x006D3934
		[DataMember]
		internal string OwnerTenantName
		{
			get
			{
				return this.ownerTenantName;
			}
			set
			{
				this.ownerTenantName = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().OwnerTenantName));
			}
		}

		// Token: 0x1700563F RID: 22079
		// (get) Token: 0x06011A6A RID: 72298 RVA: 0x006D5792 File Offset: 0x006D3992
		// (set) Token: 0x06011A6B RID: 72299 RVA: 0x006D579C File Offset: 0x006D399C
		[DataMember]
		internal string OwnerID
		{
			get
			{
				return this.ownerID;
			}
			set
			{
				this.ownerID = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().OwnerID));
			}
		}

		// Token: 0x17005640 RID: 22080
		// (get) Token: 0x06011A6C RID: 72300 RVA: 0x006D57FA File Offset: 0x006D39FA
		// (set) Token: 0x06011A6D RID: 72301 RVA: 0x006D5804 File Offset: 0x006D3A04
		[DataMember]
		internal string OwnerDisplayName
		{
			get
			{
				return this.ownerDisplayName;
			}
			set
			{
				this.ownerDisplayName = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().OwnerDisplayName));
			}
		}

		// Token: 0x17005641 RID: 22081
		// (get) Token: 0x06011A6E RID: 72302 RVA: 0x006D5862 File Offset: 0x006D3A62
		// (set) Token: 0x06011A6F RID: 72303 RVA: 0x006D586C File Offset: 0x006D3A6C
		[DataMember]
		internal string OwnerSipAddress
		{
			get
			{
				return this.ownerSipAddress;
			}
			set
			{
				this.ownerSipAddress = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().OwnerSipAddress));
			}
		}

		// Token: 0x17005642 RID: 22082
		// (get) Token: 0x06011A70 RID: 72304 RVA: 0x006D58CA File Offset: 0x006D3ACA
		// (set) Token: 0x06011A71 RID: 72305 RVA: 0x006D58D4 File Offset: 0x006D3AD4
		[DataMember]
		internal Guid RemoteItemSiteId
		{
			get
			{
				return this.remoteItemSiteId;
			}
			set
			{
				this.remoteItemSiteId = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<Guid>(() => new IRReference().RemoteItemSiteId));
			}
		}

		// Token: 0x17005643 RID: 22083
		// (get) Token: 0x06011A72 RID: 72306 RVA: 0x006D5932 File Offset: 0x006D3B32
		// (set) Token: 0x06011A73 RID: 72307 RVA: 0x006D593C File Offset: 0x006D3B3C
		[DataMember]
		internal Guid RemoteItemWebId
		{
			get
			{
				return this.remoteItemWebId;
			}
			set
			{
				this.remoteItemWebId = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<Guid>(() => new IRReference().RemoteItemWebId));
			}
		}

		// Token: 0x17005644 RID: 22084
		// (get) Token: 0x06011A74 RID: 72308 RVA: 0x006D599A File Offset: 0x006D3B9A
		// (set) Token: 0x06011A75 RID: 72309 RVA: 0x006D59A4 File Offset: 0x006D3BA4
		[DataMember]
		internal int RemoteItemItemId
		{
			get
			{
				return this.remoteItemItemId;
			}
			set
			{
				this.remoteItemItemId = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<int>(() => new IRReference().RemoteItemItemId));
			}
		}

		// Token: 0x17005645 RID: 22085
		// (get) Token: 0x06011A76 RID: 72310 RVA: 0x006D5A02 File Offset: 0x006D3C02
		// (set) Token: 0x06011A77 RID: 72311 RVA: 0x006D5A0C File Offset: 0x006D3C0C
		[DataMember]
		internal string RemoteItemFileType
		{
			get
			{
				return this.remoteItemFileType;
			}
			set
			{
				this.remoteItemFileType = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().RemoteItemFileType));
			}
		}

		// Token: 0x17005646 RID: 22086
		// (get) Token: 0x06011A78 RID: 72312 RVA: 0x006D5A6A File Offset: 0x006D3C6A
		// (set) Token: 0x06011A79 RID: 72313 RVA: 0x006D5A74 File Offset: 0x006D3C74
		[DataMember]
		internal string RemoteItemFileSystemObjectType
		{
			get
			{
				return this.remoteItemFileSystemObjectType;
			}
			set
			{
				this.remoteItemFileSystemObjectType = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().RemoteItemFileSystemObjectType));
			}
		}

		// Token: 0x17005647 RID: 22087
		// (get) Token: 0x06011A7A RID: 72314 RVA: 0x006D5AD2 File Offset: 0x006D3CD2
		// (set) Token: 0x06011A7B RID: 72315 RVA: 0x006D5ADC File Offset: 0x006D3CDC
		[DataMember]
		internal double RemoteItemSize
		{
			get
			{
				return this.remoteItemSize;
			}
			set
			{
				this.remoteItemSize = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<double>(() => new IRReference().RemoteItemSize));
			}
		}

		// Token: 0x17005648 RID: 22088
		// (get) Token: 0x06011A7C RID: 72316 RVA: 0x006D5B3A File Offset: 0x006D3D3A
		// (set) Token: 0x06011A7D RID: 72317 RVA: 0x006D5B44 File Offset: 0x006D3D44
		[DataMember]
		internal Guid RemoteItemCreatorTenantId
		{
			get
			{
				return this.remoteItemCreatorTenantId;
			}
			set
			{
				this.remoteItemCreatorTenantId = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<Guid>(() => new IRReference().RemoteItemCreatorTenantId));
			}
		}

		// Token: 0x17005649 RID: 22089
		// (get) Token: 0x06011A7E RID: 72318 RVA: 0x006D5BA2 File Offset: 0x006D3DA2
		// (set) Token: 0x06011A7F RID: 72319 RVA: 0x006D5BAC File Offset: 0x006D3DAC
		[DataMember]
		internal string RemoteItemCreatorTenantName
		{
			get
			{
				return this.remoteItemCreatorTenantName;
			}
			set
			{
				this.remoteItemCreatorTenantName = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().RemoteItemCreatorTenantName));
			}
		}

		// Token: 0x1700564A RID: 22090
		// (get) Token: 0x06011A80 RID: 72320 RVA: 0x006D5C0A File Offset: 0x006D3E0A
		// (set) Token: 0x06011A81 RID: 72321 RVA: 0x006D5C14 File Offset: 0x006D3E14
		[DataMember]
		internal string RemoteItemCreatorID
		{
			get
			{
				return this.remoteItemCreatorID;
			}
			set
			{
				this.remoteItemCreatorID = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().RemoteItemCreatorID));
			}
		}

		// Token: 0x1700564B RID: 22091
		// (get) Token: 0x06011A82 RID: 72322 RVA: 0x006D5C72 File Offset: 0x006D3E72
		// (set) Token: 0x06011A83 RID: 72323 RVA: 0x006D5C7C File Offset: 0x006D3E7C
		[DataMember]
		internal string RemoteItemCreatorDisplayName
		{
			get
			{
				return this.remoteItemCreatorDisplayName;
			}
			set
			{
				this.remoteItemCreatorDisplayName = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().RemoteItemCreatorDisplayName));
			}
		}

		// Token: 0x1700564C RID: 22092
		// (get) Token: 0x06011A84 RID: 72324 RVA: 0x006D5CDA File Offset: 0x006D3EDA
		// (set) Token: 0x06011A85 RID: 72325 RVA: 0x006D5CE4 File Offset: 0x006D3EE4
		[DataMember]
		internal string RemoteItemCreatorSipAddress
		{
			get
			{
				return this.remoteItemCreatorSipAddress;
			}
			set
			{
				this.remoteItemCreatorSipAddress = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().RemoteItemCreatorSipAddress));
			}
		}

		// Token: 0x1700564D RID: 22093
		// (get) Token: 0x06011A86 RID: 72326 RVA: 0x006D5D42 File Offset: 0x006D3F42
		// (set) Token: 0x06011A87 RID: 72327 RVA: 0x006D5D4C File Offset: 0x006D3F4C
		[DataMember]
		internal DateTime RemoteItemCreatedDateTime
		{
			get
			{
				return this.remoteItemCreatedDateTime;
			}
			set
			{
				this.remoteItemCreatedDateTime = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<DateTime>(() => new IRReference().RemoteItemCreatedDateTime));
			}
		}

		// Token: 0x1700564E RID: 22094
		// (get) Token: 0x06011A88 RID: 72328 RVA: 0x006D5DAA File Offset: 0x006D3FAA
		// (set) Token: 0x06011A89 RID: 72329 RVA: 0x006D5DB4 File Offset: 0x006D3FB4
		[DataMember]
		internal Guid RemoteItemModifierTenantId
		{
			get
			{
				return this.remoteItemModifierTenantId;
			}
			set
			{
				this.remoteItemModifierTenantId = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<Guid>(() => new IRReference().RemoteItemModifierTenantId));
			}
		}

		// Token: 0x1700564F RID: 22095
		// (get) Token: 0x06011A8A RID: 72330 RVA: 0x006D5E12 File Offset: 0x006D4012
		// (set) Token: 0x06011A8B RID: 72331 RVA: 0x006D5E1C File Offset: 0x006D401C
		[DataMember]
		internal string RemoteItemModifierTenantName
		{
			get
			{
				return this.remoteItemModifierTenantName;
			}
			set
			{
				this.remoteItemModifierTenantName = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().RemoteItemModifierTenantName));
			}
		}

		// Token: 0x17005650 RID: 22096
		// (get) Token: 0x06011A8C RID: 72332 RVA: 0x006D5E7A File Offset: 0x006D407A
		// (set) Token: 0x06011A8D RID: 72333 RVA: 0x006D5E84 File Offset: 0x006D4084
		[DataMember]
		internal string RemoteItemModifierID
		{
			get
			{
				return this.remoteItemModifierID;
			}
			set
			{
				this.remoteItemModifierID = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().RemoteItemModifierID));
			}
		}

		// Token: 0x17005651 RID: 22097
		// (get) Token: 0x06011A8E RID: 72334 RVA: 0x006D5EE2 File Offset: 0x006D40E2
		// (set) Token: 0x06011A8F RID: 72335 RVA: 0x006D5EEC File Offset: 0x006D40EC
		[DataMember]
		internal string RemoteItemModifierDisplayName
		{
			get
			{
				return this.remoteItemModifierDisplayName;
			}
			set
			{
				this.remoteItemModifierDisplayName = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().RemoteItemModifierDisplayName));
			}
		}

		// Token: 0x17005652 RID: 22098
		// (get) Token: 0x06011A90 RID: 72336 RVA: 0x006D5F4A File Offset: 0x006D414A
		// (set) Token: 0x06011A91 RID: 72337 RVA: 0x006D5F54 File Offset: 0x006D4154
		[DataMember]
		internal string RemoteItemModifierSipAddress
		{
			get
			{
				return this.remoteItemModifierSipAddress;
			}
			set
			{
				this.remoteItemModifierSipAddress = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().RemoteItemModifierSipAddress));
			}
		}

		// Token: 0x17005653 RID: 22099
		// (get) Token: 0x06011A92 RID: 72338 RVA: 0x006D5FB2 File Offset: 0x006D41B2
		// (set) Token: 0x06011A93 RID: 72339 RVA: 0x006D5FBC File Offset: 0x006D41BC
		[DataMember]
		internal DateTime RemoteItemModifiedDateTime
		{
			get
			{
				return this.remoteItemModifiedDateTime;
			}
			set
			{
				this.remoteItemModifiedDateTime = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<DateTime>(() => new IRReference().RemoteItemModifiedDateTime));
			}
		}

		// Token: 0x17005654 RID: 22100
		// (get) Token: 0x06011A94 RID: 72340 RVA: 0x006D601A File Offset: 0x006D421A
		// (set) Token: 0x06011A95 RID: 72341 RVA: 0x006D6024 File Offset: 0x006D4224
		[DataMember]
		internal DateTime RemoteItemLastAccessedDateTime
		{
			get
			{
				return this.remoteItemLastAccessedDateTime;
			}
			set
			{
				this.remoteItemLastAccessedDateTime = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<DateTime>(() => new IRReference().RemoteItemLastAccessedDateTime));
			}
		}

		// Token: 0x17005655 RID: 22101
		// (get) Token: 0x06011A96 RID: 72342 RVA: 0x006D6082 File Offset: 0x006D4282
		// (set) Token: 0x06011A97 RID: 72343 RVA: 0x006D608C File Offset: 0x006D428C
		[DataMember]
		internal Guid RemoteItemParentUniqueId
		{
			get
			{
				return this.remoteItemParentUniqueId;
			}
			set
			{
				this.remoteItemParentUniqueId = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<Guid>(() => new IRReference().RemoteItemParentUniqueId));
			}
		}

		// Token: 0x17005656 RID: 22102
		// (get) Token: 0x06011A98 RID: 72344 RVA: 0x006D60EA File Offset: 0x006D42EA
		// (set) Token: 0x06011A99 RID: 72345 RVA: 0x006D60F4 File Offset: 0x006D42F4
		[DataMember]
		internal string RemoteItemWebTemplate
		{
			get
			{
				return this.remoteItemWebTemplate;
			}
			set
			{
				this.remoteItemWebTemplate = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().RemoteItemWebTemplate));
			}
		}

		// Token: 0x17005657 RID: 22103
		// (get) Token: 0x06011A9A RID: 72346 RVA: 0x006D6152 File Offset: 0x006D4352
		// (set) Token: 0x06011A9B RID: 72347 RVA: 0x006D615C File Offset: 0x006D435C
		[DataMember]
		internal int RemoteItemWebTemplateId
		{
			get
			{
				return this.remoteItemWebTemplateId;
			}
			set
			{
				this.remoteItemWebTemplateId = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<int>(() => new IRReference().RemoteItemWebTemplateId));
			}
		}

		// Token: 0x17005658 RID: 22104
		// (get) Token: 0x06011A9C RID: 72348 RVA: 0x006D61BA File Offset: 0x006D43BA
		// (set) Token: 0x06011A9D RID: 72349 RVA: 0x006D61C4 File Offset: 0x006D43C4
		[DataMember]
		internal int ChildCount
		{
			get
			{
				return this.childCount;
			}
			set
			{
				this.childCount = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<int>(() => new IRReference().ChildCount));
			}
		}

		// Token: 0x17005659 RID: 22105
		// (get) Token: 0x06011A9E RID: 72350 RVA: 0x006D6222 File Offset: 0x006D4422
		// (set) Token: 0x06011A9F RID: 72351 RVA: 0x006D622C File Offset: 0x006D442C
		[DataMember]
		internal string CoverID
		{
			get
			{
				return this.coverID;
			}
			set
			{
				this.coverID = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().CoverID));
			}
		}

		// Token: 0x1700565A RID: 22106
		// (get) Token: 0x06011AA0 RID: 72352 RVA: 0x006D628A File Offset: 0x006D448A
		// (set) Token: 0x06011AA1 RID: 72353 RVA: 0x006D6294 File Offset: 0x006D4494
		[DataMember]
		internal string Hashes
		{
			get
			{
				return this.hashes;
			}
			set
			{
				this.hashes = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().Hashes));
			}
		}

		// Token: 0x1700565B RID: 22107
		// (get) Token: 0x06011AA2 RID: 72354 RVA: 0x006D62F2 File Offset: 0x006D44F2
		// (set) Token: 0x06011AA3 RID: 72355 RVA: 0x006D62FC File Offset: 0x006D44FC
		[DataMember]
		internal string MimeType
		{
			get
			{
				return this.mimeType;
			}
			set
			{
				this.mimeType = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().MimeType));
			}
		}

		// Token: 0x1700565C RID: 22108
		// (get) Token: 0x06011AA4 RID: 72356 RVA: 0x006D635A File Offset: 0x006D455A
		// (set) Token: 0x06011AA5 RID: 72357 RVA: 0x006D6364 File Offset: 0x006D4564
		[DataMember]
		internal Guid SWMSharedByTenantId
		{
			get
			{
				return this.sWMSharedByTenantId;
			}
			set
			{
				this.sWMSharedByTenantId = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<Guid>(() => new IRReference().SWMSharedByTenantId));
			}
		}

		// Token: 0x1700565D RID: 22109
		// (get) Token: 0x06011AA6 RID: 72358 RVA: 0x006D63C2 File Offset: 0x006D45C2
		// (set) Token: 0x06011AA7 RID: 72359 RVA: 0x006D63CC File Offset: 0x006D45CC
		[DataMember]
		internal string SWMSharedByTenantName
		{
			get
			{
				return this.sWMSharedByTenantName;
			}
			set
			{
				this.sWMSharedByTenantName = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().SWMSharedByTenantName));
			}
		}

		// Token: 0x1700565E RID: 22110
		// (get) Token: 0x06011AA8 RID: 72360 RVA: 0x006D642A File Offset: 0x006D462A
		// (set) Token: 0x06011AA9 RID: 72361 RVA: 0x006D6434 File Offset: 0x006D4634
		[DataMember]
		internal string SWMSharedById
		{
			get
			{
				return this.sWMSharedById;
			}
			set
			{
				this.sWMSharedById = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().SWMSharedById));
			}
		}

		// Token: 0x1700565F RID: 22111
		// (get) Token: 0x06011AAA RID: 72362 RVA: 0x006D6492 File Offset: 0x006D4692
		// (set) Token: 0x06011AAB RID: 72363 RVA: 0x006D649C File Offset: 0x006D469C
		[DataMember]
		internal string SWMSharedByDisplayName
		{
			get
			{
				return this.sWMSharedByDisplayName;
			}
			set
			{
				this.sWMSharedByDisplayName = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().SWMSharedByDisplayName));
			}
		}

		// Token: 0x17005660 RID: 22112
		// (get) Token: 0x06011AAC RID: 72364 RVA: 0x006D64FA File Offset: 0x006D46FA
		// (set) Token: 0x06011AAD RID: 72365 RVA: 0x006D6504 File Offset: 0x006D4704
		[DataMember]
		internal string SWMSharedBySipAddress
		{
			get
			{
				return this.sWMSharedBySipAddress;
			}
			set
			{
				this.sWMSharedBySipAddress = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().SWMSharedBySipAddress));
			}
		}

		// Token: 0x17005661 RID: 22113
		// (get) Token: 0x06011AAE RID: 72366 RVA: 0x006D6562 File Offset: 0x006D4762
		// (set) Token: 0x06011AAF RID: 72367 RVA: 0x006D656C File Offset: 0x006D476C
		[DataMember]
		internal DateTime SWMSharedByDateTime
		{
			get
			{
				return this.sWMSharedByDateTime;
			}
			set
			{
				this.sWMSharedByDateTime = value;
				if (value == default(DateTime))
				{
					base.ChangedFields.Remove(ItemReferenceUtil.GetMemberName<DateTime>(() => new IRReference().SWMSharedByDateTime));
					return;
				}
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<DateTime>(() => new IRReference().SWMSharedByDateTime));
			}
		}

		// Token: 0x17005662 RID: 22114
		// (get) Token: 0x06011AB0 RID: 72368 RVA: 0x006D6626 File Offset: 0x006D4826
		// (set) Token: 0x06011AB1 RID: 72369 RVA: 0x006D6630 File Offset: 0x006D4830
		[DataMember]
		internal string SWMSharingInitiatorId
		{
			get
			{
				return this.sWMSharingInitiatorId;
			}
			set
			{
				this.sWMSharingInitiatorId = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().SWMSharingInitiatorId));
			}
		}

		// Token: 0x17005663 RID: 22115
		// (get) Token: 0x06011AB2 RID: 72370 RVA: 0x006D668E File Offset: 0x006D488E
		// (set) Token: 0x06011AB3 RID: 72371 RVA: 0x006D6698 File Offset: 0x006D4898
		[DataMember]
		internal string SWMSharingInitiatorDisplayName
		{
			get
			{
				return this.sWMSharingInitiatorDisplayName;
			}
			set
			{
				this.sWMSharingInitiatorDisplayName = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().SWMSharingInitiatorDisplayName));
			}
		}

		// Token: 0x17005664 RID: 22116
		// (get) Token: 0x06011AB4 RID: 72372 RVA: 0x006D66F6 File Offset: 0x006D48F6
		// (set) Token: 0x06011AB5 RID: 72373 RVA: 0x006D6700 File Offset: 0x006D4900
		[DataMember]
		internal string SWMSharingInitiatorSipAddress
		{
			get
			{
				return this.sWMSharingInitiatorSipAddress;
			}
			set
			{
				this.sWMSharingInitiatorSipAddress = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().SWMSharingInitiatorSipAddress));
			}
		}

		// Token: 0x17005665 RID: 22117
		// (get) Token: 0x06011AB6 RID: 72374 RVA: 0x006D675E File Offset: 0x006D495E
		// (set) Token: 0x06011AB7 RID: 72375 RVA: 0x006D6768 File Offset: 0x006D4968
		[DataMember]
		internal DateTime SWMSharingInitiatedDateTime
		{
			get
			{
				return this.sWMSharingInitiatedDateTime;
			}
			set
			{
				this.sWMSharingInitiatedDateTime = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<DateTime>(() => new IRReference().SWMSharingInitiatedDateTime));
			}
		}

		// Token: 0x17005666 RID: 22118
		// (get) Token: 0x06011AB8 RID: 72376 RVA: 0x006D67C6 File Offset: 0x006D49C6
		// (set) Token: 0x06011AB9 RID: 72377 RVA: 0x006D67D0 File Offset: 0x006D49D0
		[DataMember]
		internal bool SWMHidden
		{
			get
			{
				return this.sWMHidden;
			}
			set
			{
				this.sWMHidden = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<bool>(() => new IRReference().SWMHidden));
			}
		}

		// Token: 0x17005667 RID: 22119
		// (get) Token: 0x06011ABA RID: 72378 RVA: 0x006D682E File Offset: 0x006D4A2E
		// (set) Token: 0x06011ABB RID: 72379 RVA: 0x006D6838 File Offset: 0x006D4A38
		[DataMember]
		internal string SWMRole
		{
			get
			{
				return this.sWMRole;
			}
			set
			{
				this.sWMRole = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().SWMRole));
			}
		}

		// Token: 0x17005668 RID: 22120
		// (get) Token: 0x06011ABC RID: 72380 RVA: 0x006D6896 File Offset: 0x006D4A96
		// (set) Token: 0x06011ABD RID: 72381 RVA: 0x006D68A0 File Offset: 0x006D4AA0
		[DataMember]
		internal DateTime SWMLastModifiedDateTime
		{
			get
			{
				return this.sWMLastModifiedDateTime;
			}
			set
			{
				this.sWMLastModifiedDateTime = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<DateTime>(() => new IRReference().SWMLastModifiedDateTime));
			}
		}

		// Token: 0x17005669 RID: 22121
		// (get) Token: 0x06011ABE RID: 72382 RVA: 0x006D68FE File Offset: 0x006D4AFE
		// (set) Token: 0x06011ABF RID: 72383 RVA: 0x006D6908 File Offset: 0x006D4B08
		[DataMember]
		internal int VideoBitrate
		{
			get
			{
				return this.videoBitrate;
			}
			set
			{
				this.videoBitrate = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<int>(() => new IRReference().VideoBitrate));
			}
		}

		// Token: 0x1700566A RID: 22122
		// (get) Token: 0x06011AC0 RID: 72384 RVA: 0x006D6966 File Offset: 0x006D4B66
		// (set) Token: 0x06011AC1 RID: 72385 RVA: 0x006D6970 File Offset: 0x006D4B70
		[DataMember]
		internal int VideoDuration
		{
			get
			{
				return this.videoDuration;
			}
			set
			{
				this.videoDuration = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<int>(() => new IRReference().VideoDuration));
			}
		}

		// Token: 0x1700566B RID: 22123
		// (get) Token: 0x06011AC2 RID: 72386 RVA: 0x006D69CE File Offset: 0x006D4BCE
		// (set) Token: 0x06011AC3 RID: 72387 RVA: 0x006D69D8 File Offset: 0x006D4BD8
		[DataMember]
		internal int VideoHeight
		{
			get
			{
				return this.videoHeight;
			}
			set
			{
				this.videoHeight = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<int>(() => new IRReference().VideoHeight));
			}
		}

		// Token: 0x1700566C RID: 22124
		// (get) Token: 0x06011AC4 RID: 72388 RVA: 0x006D6A36 File Offset: 0x006D4C36
		// (set) Token: 0x06011AC5 RID: 72389 RVA: 0x006D6A40 File Offset: 0x006D4C40
		[DataMember]
		internal int VideoWidth
		{
			get
			{
				return this.videoWidth;
			}
			set
			{
				this.videoWidth = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<int>(() => new IRReference().VideoWidth));
			}
		}

		// Token: 0x1700566D RID: 22125
		// (get) Token: 0x06011AC6 RID: 72390 RVA: 0x006D6A9E File Offset: 0x006D4C9E
		// (set) Token: 0x06011AC7 RID: 72391 RVA: 0x006D6AA8 File Offset: 0x006D4CA8
		[DataMember]
		internal int PhotoHeight
		{
			get
			{
				return this.photoHeight;
			}
			set
			{
				this.photoHeight = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<int>(() => new IRReference().PhotoHeight));
			}
		}

		// Token: 0x1700566E RID: 22126
		// (get) Token: 0x06011AC8 RID: 72392 RVA: 0x006D6B06 File Offset: 0x006D4D06
		// (set) Token: 0x06011AC9 RID: 72393 RVA: 0x006D6B10 File Offset: 0x006D4D10
		[DataMember]
		internal int PhotoWidth
		{
			get
			{
				return this.photoWidth;
			}
			set
			{
				this.photoWidth = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<int>(() => new IRReference().PhotoWidth));
			}
		}

		// Token: 0x1700566F RID: 22127
		// (get) Token: 0x06011ACA RID: 72394 RVA: 0x006D6B6E File Offset: 0x006D4D6E
		// (set) Token: 0x06011ACB RID: 72395 RVA: 0x006D6B78 File Offset: 0x006D4D78
		[DataMember]
		internal DateTime PhotoTakenDateTime
		{
			get
			{
				return this.photoTakenDateTime;
			}
			set
			{
				this.photoTakenDateTime = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<DateTime>(() => new IRReference().PhotoTakenDateTime));
			}
		}

		// Token: 0x17005670 RID: 22128
		// (get) Token: 0x06011ACC RID: 72396 RVA: 0x006D6BD6 File Offset: 0x006D4DD6
		// (set) Token: 0x06011ACD RID: 72397 RVA: 0x006D6BE0 File Offset: 0x006D4DE0
		[DataMember]
		internal string PhotoCameraMake
		{
			get
			{
				return this.photoCameraMake;
			}
			set
			{
				this.photoCameraMake = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().PhotoCameraMake));
			}
		}

		// Token: 0x17005671 RID: 22129
		// (get) Token: 0x06011ACE RID: 72398 RVA: 0x006D6C3E File Offset: 0x006D4E3E
		// (set) Token: 0x06011ACF RID: 72399 RVA: 0x006D6C48 File Offset: 0x006D4E48
		[DataMember]
		internal string PhotoCameraModel
		{
			get
			{
				return this.photoCameraModel;
			}
			set
			{
				this.photoCameraModel = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().PhotoCameraModel));
			}
		}

		// Token: 0x17005672 RID: 22130
		// (get) Token: 0x06011AD0 RID: 72400 RVA: 0x006D6CA6 File Offset: 0x006D4EA6
		// (set) Token: 0x06011AD1 RID: 72401 RVA: 0x006D6CB0 File Offset: 0x006D4EB0
		[DataMember]
		internal double PhotoFNumber
		{
			get
			{
				return this.photoFNumber;
			}
			set
			{
				this.photoFNumber = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<double>(() => new IRReference().PhotoFNumber));
			}
		}

		// Token: 0x17005673 RID: 22131
		// (get) Token: 0x06011AD2 RID: 72402 RVA: 0x006D6D0E File Offset: 0x006D4F0E
		// (set) Token: 0x06011AD3 RID: 72403 RVA: 0x006D6D18 File Offset: 0x006D4F18
		[DataMember]
		internal double PhotoExposureDenominator
		{
			get
			{
				return this.photoExposureDenominator;
			}
			set
			{
				this.photoExposureDenominator = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<double>(() => new IRReference().PhotoExposureDenominator));
			}
		}

		// Token: 0x17005674 RID: 22132
		// (get) Token: 0x06011AD4 RID: 72404 RVA: 0x006D6D76 File Offset: 0x006D4F76
		// (set) Token: 0x06011AD5 RID: 72405 RVA: 0x006D6D80 File Offset: 0x006D4F80
		[DataMember]
		internal double PhotoExposureNumerator
		{
			get
			{
				return this.photoExposureNumerator;
			}
			set
			{
				this.photoExposureNumerator = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<double>(() => new IRReference().PhotoExposureNumerator));
			}
		}

		// Token: 0x17005675 RID: 22133
		// (get) Token: 0x06011AD6 RID: 72406 RVA: 0x006D6DDE File Offset: 0x006D4FDE
		// (set) Token: 0x06011AD7 RID: 72407 RVA: 0x006D6DE8 File Offset: 0x006D4FE8
		[DataMember]
		internal double PhotoFocalLength
		{
			get
			{
				return this.photoFocalLength;
			}
			set
			{
				this.photoFocalLength = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<double>(() => new IRReference().PhotoFocalLength));
			}
		}

		// Token: 0x17005676 RID: 22134
		// (get) Token: 0x06011AD8 RID: 72408 RVA: 0x006D6E46 File Offset: 0x006D5046
		// (set) Token: 0x06011AD9 RID: 72409 RVA: 0x006D6E50 File Offset: 0x006D5050
		[DataMember]
		internal int PhotoISO
		{
			get
			{
				return this.photoISO;
			}
			set
			{
				this.photoISO = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<int>(() => new IRReference().PhotoISO));
			}
		}

		// Token: 0x17005677 RID: 22135
		// (get) Token: 0x06011ADA RID: 72410 RVA: 0x006D6EAE File Offset: 0x006D50AE
		// (set) Token: 0x06011ADB RID: 72411 RVA: 0x006D6EB8 File Offset: 0x006D50B8
		[DataMember]
		internal string AudioAlbum
		{
			get
			{
				return this.audioAlbum;
			}
			set
			{
				this.audioAlbum = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().AudioAlbum));
			}
		}

		// Token: 0x17005678 RID: 22136
		// (get) Token: 0x06011ADC RID: 72412 RVA: 0x006D6F16 File Offset: 0x006D5116
		// (set) Token: 0x06011ADD RID: 72413 RVA: 0x006D6F20 File Offset: 0x006D5120
		[DataMember]
		internal string AudioAlbumArtist
		{
			get
			{
				return this.audioAlbumArtist;
			}
			set
			{
				this.audioAlbumArtist = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().AudioAlbumArtist));
			}
		}

		// Token: 0x17005679 RID: 22137
		// (get) Token: 0x06011ADE RID: 72414 RVA: 0x006D6F7E File Offset: 0x006D517E
		// (set) Token: 0x06011ADF RID: 72415 RVA: 0x006D6F88 File Offset: 0x006D5188
		[DataMember]
		internal string AudioArtist
		{
			get
			{
				return this.audioArtist;
			}
			set
			{
				this.audioArtist = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().AudioArtist));
			}
		}

		// Token: 0x1700567A RID: 22138
		// (get) Token: 0x06011AE0 RID: 72416 RVA: 0x006D6FE6 File Offset: 0x006D51E6
		// (set) Token: 0x06011AE1 RID: 72417 RVA: 0x006D6FF0 File Offset: 0x006D51F0
		[DataMember]
		internal string AudioBitrate
		{
			get
			{
				return this.audioBitrate;
			}
			set
			{
				this.audioBitrate = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().AudioBitrate));
			}
		}

		// Token: 0x1700567B RID: 22139
		// (get) Token: 0x06011AE2 RID: 72418 RVA: 0x006D704E File Offset: 0x006D524E
		// (set) Token: 0x06011AE3 RID: 72419 RVA: 0x006D7058 File Offset: 0x006D5258
		[DataMember]
		internal string AudioComposers
		{
			get
			{
				return this.audioComposers;
			}
			set
			{
				this.audioComposers = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().AudioComposers));
			}
		}

		// Token: 0x1700567C RID: 22140
		// (get) Token: 0x06011AE4 RID: 72420 RVA: 0x006D70B6 File Offset: 0x006D52B6
		// (set) Token: 0x06011AE5 RID: 72421 RVA: 0x006D70C0 File Offset: 0x006D52C0
		[DataMember]
		internal string AudioCopyright
		{
			get
			{
				return this.audioCopyright;
			}
			set
			{
				this.audioCopyright = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().AudioCopyright));
			}
		}

		// Token: 0x1700567D RID: 22141
		// (get) Token: 0x06011AE6 RID: 72422 RVA: 0x006D711E File Offset: 0x006D531E
		// (set) Token: 0x06011AE7 RID: 72423 RVA: 0x006D7128 File Offset: 0x006D5328
		[DataMember]
		internal int AudioDisc
		{
			get
			{
				return this.audioDisc;
			}
			set
			{
				this.audioDisc = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<int>(() => new IRReference().AudioDisc));
			}
		}

		// Token: 0x1700567E RID: 22142
		// (get) Token: 0x06011AE8 RID: 72424 RVA: 0x006D7186 File Offset: 0x006D5386
		// (set) Token: 0x06011AE9 RID: 72425 RVA: 0x006D7190 File Offset: 0x006D5390
		[DataMember]
		internal int AudioDiscCount
		{
			get
			{
				return this.audioDiscCount;
			}
			set
			{
				this.audioDiscCount = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<int>(() => new IRReference().AudioDiscCount));
			}
		}

		// Token: 0x1700567F RID: 22143
		// (get) Token: 0x06011AEA RID: 72426 RVA: 0x006D71EE File Offset: 0x006D53EE
		// (set) Token: 0x06011AEB RID: 72427 RVA: 0x006D71F8 File Offset: 0x006D53F8
		[DataMember]
		internal int AudioDuration
		{
			get
			{
				return this.audioDuration;
			}
			set
			{
				this.audioDuration = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<int>(() => new IRReference().AudioDuration));
			}
		}

		// Token: 0x17005680 RID: 22144
		// (get) Token: 0x06011AEC RID: 72428 RVA: 0x006D7256 File Offset: 0x006D5456
		// (set) Token: 0x06011AED RID: 72429 RVA: 0x006D7260 File Offset: 0x006D5460
		[DataMember]
		internal string AudioGenre
		{
			get
			{
				return this.audioGenre;
			}
			set
			{
				this.audioGenre = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().AudioGenre));
			}
		}

		// Token: 0x17005681 RID: 22145
		// (get) Token: 0x06011AEE RID: 72430 RVA: 0x006D72BE File Offset: 0x006D54BE
		// (set) Token: 0x06011AEF RID: 72431 RVA: 0x006D72C8 File Offset: 0x006D54C8
		[DataMember]
		internal bool AudioHasDrm
		{
			get
			{
				return this.audioHasDrm;
			}
			set
			{
				this.audioHasDrm = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<bool>(() => new IRReference().AudioHasDrm));
			}
		}

		// Token: 0x17005682 RID: 22146
		// (get) Token: 0x06011AF0 RID: 72432 RVA: 0x006D7326 File Offset: 0x006D5526
		// (set) Token: 0x06011AF1 RID: 72433 RVA: 0x006D7330 File Offset: 0x006D5530
		[DataMember]
		internal bool AudioIsVariableBitrate
		{
			get
			{
				return this.audioIsVariableBitrate;
			}
			set
			{
				this.audioIsVariableBitrate = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<bool>(() => new IRReference().AudioIsVariableBitrate));
			}
		}

		// Token: 0x17005683 RID: 22147
		// (get) Token: 0x06011AF2 RID: 72434 RVA: 0x006D738E File Offset: 0x006D558E
		// (set) Token: 0x06011AF3 RID: 72435 RVA: 0x006D7398 File Offset: 0x006D5598
		[DataMember]
		internal string AudioTitle
		{
			get
			{
				return this.audioTitle;
			}
			set
			{
				this.audioTitle = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().AudioTitle));
			}
		}

		// Token: 0x17005684 RID: 22148
		// (get) Token: 0x06011AF4 RID: 72436 RVA: 0x006D73F6 File Offset: 0x006D55F6
		// (set) Token: 0x06011AF5 RID: 72437 RVA: 0x006D7400 File Offset: 0x006D5600
		[DataMember]
		internal int AudioTrack
		{
			get
			{
				return this.audioTrack;
			}
			set
			{
				this.audioTrack = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<int>(() => new IRReference().AudioTrack));
			}
		}

		// Token: 0x17005685 RID: 22149
		// (get) Token: 0x06011AF6 RID: 72438 RVA: 0x006D745E File Offset: 0x006D565E
		// (set) Token: 0x06011AF7 RID: 72439 RVA: 0x006D7468 File Offset: 0x006D5668
		[DataMember]
		internal int AudioTrackCount
		{
			get
			{
				return this.audioTrackCount;
			}
			set
			{
				this.audioTrackCount = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<int>(() => new IRReference().AudioTrackCount));
			}
		}

		// Token: 0x17005686 RID: 22150
		// (get) Token: 0x06011AF8 RID: 72440 RVA: 0x006D74C6 File Offset: 0x006D56C6
		// (set) Token: 0x06011AF9 RID: 72441 RVA: 0x006D74D0 File Offset: 0x006D56D0
		[DataMember]
		internal int AudioYear
		{
			get
			{
				return this.audioYear;
			}
			set
			{
				this.audioYear = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<int>(() => new IRReference().AudioYear));
			}
		}

		// Token: 0x17005687 RID: 22151
		// (get) Token: 0x06011AFA RID: 72442 RVA: 0x006D752E File Offset: 0x006D572E
		// (set) Token: 0x06011AFB RID: 72443 RVA: 0x006D7538 File Offset: 0x006D5738
		[DataMember]
		internal Guid RemoteItemItemUniqueId
		{
			get
			{
				return this.remoteItemItemUniqueId;
			}
			set
			{
				this.remoteItemItemUniqueId = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<Guid>(() => new IRReference().RemoteItemItemUniqueId));
			}
		}

		// Token: 0x17005688 RID: 22152
		// (get) Token: 0x06011AFC RID: 72444 RVA: 0x006D7596 File Offset: 0x006D5796
		// (set) Token: 0x06011AFD RID: 72445 RVA: 0x006D75A0 File Offset: 0x006D57A0
		[DataMember]
		internal string RemoteItemServerRelativeUrl
		{
			get
			{
				return this.remoteItemServerRelativeUrl;
			}
			set
			{
				this.remoteItemServerRelativeUrl = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().RemoteItemServerRelativeUrl));
			}
		}

		// Token: 0x17005689 RID: 22153
		// (get) Token: 0x06011AFE RID: 72446 RVA: 0x006D75FE File Offset: 0x006D57FE
		// (set) Token: 0x06011AFF RID: 72447 RVA: 0x006D7608 File Offset: 0x006D5808
		[DataMember]
		internal string RemoteItemPath
		{
			get
			{
				return this.remoteItemPath;
			}
			set
			{
				this.remoteItemPath = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().RemoteItemPath));
			}
		}

		// Token: 0x1700568A RID: 22154
		// (get) Token: 0x06011B00 RID: 72448 RVA: 0x006D7666 File Offset: 0x006D5866
		// (set) Token: 0x06011B01 RID: 72449 RVA: 0x006D7670 File Offset: 0x006D5870
		[DataMember]
		internal string RemoteItemParentListViewUrl
		{
			get
			{
				return this.remoteItemParentListViewUrl;
			}
			set
			{
				this.remoteItemParentListViewUrl = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().RemoteItemParentListViewUrl));
			}
		}

		// Token: 0x1700568B RID: 22155
		// (get) Token: 0x06011B02 RID: 72450 RVA: 0x006D76CE File Offset: 0x006D58CE
		// (set) Token: 0x06011B03 RID: 72451 RVA: 0x006D76D8 File Offset: 0x006D58D8
		[DataMember]
		internal string RemoteItemServerRedirectedUrl
		{
			get
			{
				return this.remoteItemServerRedirectedUrl;
			}
			set
			{
				this.remoteItemServerRedirectedUrl = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().RemoteItemServerRedirectedUrl));
			}
		}

		// Token: 0x1700568C RID: 22156
		// (get) Token: 0x06011B04 RID: 72452 RVA: 0x006D7736 File Offset: 0x006D5936
		// (set) Token: 0x06011B05 RID: 72453 RVA: 0x006D7740 File Offset: 0x006D5940
		[DataMember]
		internal string RemoteItemServerRedirectedEmbedUrl
		{
			get
			{
				return this.remoteItemServerRedirectedEmbedUrl;
			}
			set
			{
				this.remoteItemServerRedirectedEmbedUrl = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().RemoteItemServerRedirectedEmbedUrl));
			}
		}

		// Token: 0x1700568D RID: 22157
		// (get) Token: 0x06011B06 RID: 72454 RVA: 0x006D779E File Offset: 0x006D599E
		// (set) Token: 0x06011B07 RID: 72455 RVA: 0x006D77A8 File Offset: 0x006D59A8
		[DataMember]
		internal string RemoteItemServerRedirectedPreviewUrl
		{
			get
			{
				return this.remoteItemServerRedirectedPreviewUrl;
			}
			set
			{
				this.remoteItemServerRedirectedPreviewUrl = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().RemoteItemServerRedirectedPreviewUrl));
			}
		}

		// Token: 0x1700568E RID: 22158
		// (get) Token: 0x06011B08 RID: 72456 RVA: 0x006D7806 File Offset: 0x006D5A06
		// (set) Token: 0x06011B09 RID: 72457 RVA: 0x006D7810 File Offset: 0x006D5A10
		[DataMember]
		internal string RemoteItemSiteUrl
		{
			get
			{
				return this.remoteItemSiteUrl;
			}
			set
			{
				this.remoteItemSiteUrl = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().RemoteItemSiteUrl));
			}
		}

		// Token: 0x1700568F RID: 22159
		// (get) Token: 0x06011B0A RID: 72458 RVA: 0x006D786E File Offset: 0x006D5A6E
		// (set) Token: 0x06011B0B RID: 72459 RVA: 0x006D7878 File Offset: 0x006D5A78
		[DataMember]
		internal string RemoteItemProgId
		{
			get
			{
				return this.remoteItemProgId;
			}
			set
			{
				this.remoteItemProgId = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().RemoteItemProgId));
			}
		}

		// Token: 0x17005690 RID: 22160
		// (get) Token: 0x06011B0C RID: 72460 RVA: 0x006D78D6 File Offset: 0x006D5AD6
		// (set) Token: 0x06011B0D RID: 72461 RVA: 0x006D78E0 File Offset: 0x006D5AE0
		[DataMember]
		internal string RemoteItemLinkingUrl
		{
			get
			{
				return this.remoteItemLinkingUrl;
			}
			set
			{
				this.remoteItemLinkingUrl = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().RemoteItemLinkingUrl));
			}
		}

		// Token: 0x17005691 RID: 22161
		// (get) Token: 0x06011B0E RID: 72462 RVA: 0x006D793E File Offset: 0x006D5B3E
		// (set) Token: 0x06011B0F RID: 72463 RVA: 0x006D7948 File Offset: 0x006D5B48
		[DataMember]
		internal string RemoteItemWebUrl
		{
			get
			{
				return this.remoteItemWebUrl;
			}
			set
			{
				this.remoteItemWebUrl = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().RemoteItemWebUrl));
			}
		}

		// Token: 0x17005692 RID: 22162
		// (get) Token: 0x06011B10 RID: 72464 RVA: 0x006D79A6 File Offset: 0x006D5BA6
		// (set) Token: 0x06011B11 RID: 72465 RVA: 0x006D79B0 File Offset: 0x006D5BB0
		[DataMember]
		internal string RemoteItemListUrl
		{
			get
			{
				return this.remoteItemListUrl;
			}
			set
			{
				this.remoteItemListUrl = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().RemoteItemListUrl));
			}
		}

		// Token: 0x17005693 RID: 22163
		// (get) Token: 0x06011B12 RID: 72466 RVA: 0x006D7A0E File Offset: 0x006D5C0E
		// (set) Token: 0x06011B13 RID: 72467 RVA: 0x006D7A18 File Offset: 0x006D5C18
		[DataMember]
		internal Guid RemoteItemListId
		{
			get
			{
				return this.remoteItemListId;
			}
			set
			{
				this.remoteItemListId = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<Guid>(() => new IRReference().RemoteItemListId));
			}
		}

		// Token: 0x17005694 RID: 22164
		// (get) Token: 0x06011B14 RID: 72468 RVA: 0x006D7A76 File Offset: 0x006D5C76
		// (set) Token: 0x06011B15 RID: 72469 RVA: 0x006D7A80 File Offset: 0x006D5C80
		[DataMember]
		internal DateTime ContentMigrationDateTime
		{
			get
			{
				return this.contentMigrationDateTime;
			}
			set
			{
				this.contentMigrationDateTime = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<DateTime>(() => new IRReference().ContentMigrationDateTime));
			}
		}

		// Token: 0x17005695 RID: 22165
		// (get) Token: 0x06011B16 RID: 72470 RVA: 0x006D7ADE File Offset: 0x006D5CDE
		// (set) Token: 0x06011B17 RID: 72471 RVA: 0x006D7AE8 File Offset: 0x006D5CE8
		[DataMember]
		internal string ClickThroughId
		{
			get
			{
				return this.clickThroughId;
			}
			set
			{
				this.clickThroughId = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReference().ClickThroughId));
			}
		}

		// Token: 0x06011B18 RID: 72472 RVA: 0x006D7B46 File Offset: 0x006D5D46
		public override Guid GetUinqueId()
		{
			return this.ReferenceId;
		}

		// Token: 0x0400B973 RID: 47475
		private Guid referenceId;

		// Token: 0x0400B974 RID: 47476
		private string title;

		// Token: 0x0400B975 RID: 47477
		private bool inaccessible;

		// Token: 0x0400B976 RID: 47478
		private DateTime inaccessibleDateTime;

		// Token: 0x0400B977 RID: 47479
		private DateTime lastSyncDateTime;

		// Token: 0x0400B978 RID: 47480
		private Guid ownerTenantId;

		// Token: 0x0400B979 RID: 47481
		private string ownerTenantName;

		// Token: 0x0400B97A RID: 47482
		private string ownerID;

		// Token: 0x0400B97B RID: 47483
		private string ownerDisplayName;

		// Token: 0x0400B97C RID: 47484
		private string ownerSipAddress;

		// Token: 0x0400B97D RID: 47485
		private Guid remoteItemSiteId;

		// Token: 0x0400B97E RID: 47486
		private Guid remoteItemWebId;

		// Token: 0x0400B97F RID: 47487
		private int remoteItemItemId;

		// Token: 0x0400B980 RID: 47488
		private string remoteItemFileType;

		// Token: 0x0400B981 RID: 47489
		private string remoteItemFileSystemObjectType;

		// Token: 0x0400B982 RID: 47490
		private double remoteItemSize;

		// Token: 0x0400B983 RID: 47491
		private Guid remoteItemCreatorTenantId;

		// Token: 0x0400B984 RID: 47492
		private string remoteItemCreatorTenantName;

		// Token: 0x0400B985 RID: 47493
		private string remoteItemCreatorID;

		// Token: 0x0400B986 RID: 47494
		private string remoteItemCreatorDisplayName;

		// Token: 0x0400B987 RID: 47495
		private string remoteItemCreatorSipAddress;

		// Token: 0x0400B988 RID: 47496
		private DateTime remoteItemCreatedDateTime;

		// Token: 0x0400B989 RID: 47497
		private Guid remoteItemModifierTenantId;

		// Token: 0x0400B98A RID: 47498
		private string remoteItemModifierTenantName;

		// Token: 0x0400B98B RID: 47499
		private string remoteItemModifierID;

		// Token: 0x0400B98C RID: 47500
		private string remoteItemModifierDisplayName;

		// Token: 0x0400B98D RID: 47501
		private string remoteItemModifierSipAddress;

		// Token: 0x0400B98E RID: 47502
		private DateTime remoteItemModifiedDateTime;

		// Token: 0x0400B98F RID: 47503
		private DateTime remoteItemLastAccessedDateTime;

		// Token: 0x0400B990 RID: 47504
		private Guid remoteItemParentUniqueId;

		// Token: 0x0400B991 RID: 47505
		private string remoteItemWebTemplate;

		// Token: 0x0400B992 RID: 47506
		private int remoteItemWebTemplateId;

		// Token: 0x0400B993 RID: 47507
		private int childCount;

		// Token: 0x0400B994 RID: 47508
		private string coverID;

		// Token: 0x0400B995 RID: 47509
		private string hashes;

		// Token: 0x0400B996 RID: 47510
		private string mimeType;

		// Token: 0x0400B997 RID: 47511
		private Guid sWMSharedByTenantId;

		// Token: 0x0400B998 RID: 47512
		private string sWMSharedByTenantName;

		// Token: 0x0400B999 RID: 47513
		private string sWMSharedById;

		// Token: 0x0400B99A RID: 47514
		private string sWMSharedByDisplayName;

		// Token: 0x0400B99B RID: 47515
		private string sWMSharedBySipAddress;

		// Token: 0x0400B99C RID: 47516
		private DateTime sWMSharedByDateTime;

		// Token: 0x0400B99D RID: 47517
		private string sWMSharingInitiatorId;

		// Token: 0x0400B99E RID: 47518
		private string sWMSharingInitiatorDisplayName;

		// Token: 0x0400B99F RID: 47519
		private string sWMSharingInitiatorSipAddress;

		// Token: 0x0400B9A0 RID: 47520
		private DateTime sWMSharingInitiatedDateTime;

		// Token: 0x0400B9A1 RID: 47521
		private bool sWMHidden;

		// Token: 0x0400B9A2 RID: 47522
		private string sWMRole;

		// Token: 0x0400B9A3 RID: 47523
		private DateTime sWMLastModifiedDateTime;

		// Token: 0x0400B9A4 RID: 47524
		private int videoBitrate;

		// Token: 0x0400B9A5 RID: 47525
		private int videoDuration;

		// Token: 0x0400B9A6 RID: 47526
		private int videoHeight;

		// Token: 0x0400B9A7 RID: 47527
		private int videoWidth;

		// Token: 0x0400B9A8 RID: 47528
		private int photoHeight;

		// Token: 0x0400B9A9 RID: 47529
		private int photoWidth;

		// Token: 0x0400B9AA RID: 47530
		private DateTime photoTakenDateTime;

		// Token: 0x0400B9AB RID: 47531
		private string photoCameraMake;

		// Token: 0x0400B9AC RID: 47532
		private string photoCameraModel;

		// Token: 0x0400B9AD RID: 47533
		private double photoFNumber;

		// Token: 0x0400B9AE RID: 47534
		private double photoExposureDenominator;

		// Token: 0x0400B9AF RID: 47535
		private double photoExposureNumerator;

		// Token: 0x0400B9B0 RID: 47536
		private double photoFocalLength;

		// Token: 0x0400B9B1 RID: 47537
		private int photoISO;

		// Token: 0x0400B9B2 RID: 47538
		private string audioAlbum;

		// Token: 0x0400B9B3 RID: 47539
		private string audioAlbumArtist;

		// Token: 0x0400B9B4 RID: 47540
		private string audioArtist;

		// Token: 0x0400B9B5 RID: 47541
		private string audioBitrate;

		// Token: 0x0400B9B6 RID: 47542
		private string audioComposers;

		// Token: 0x0400B9B7 RID: 47543
		private string audioCopyright;

		// Token: 0x0400B9B8 RID: 47544
		private int audioDisc;

		// Token: 0x0400B9B9 RID: 47545
		private int audioDiscCount;

		// Token: 0x0400B9BA RID: 47546
		private int audioDuration;

		// Token: 0x0400B9BB RID: 47547
		private string audioGenre;

		// Token: 0x0400B9BC RID: 47548
		private bool audioHasDrm;

		// Token: 0x0400B9BD RID: 47549
		private bool audioIsVariableBitrate;

		// Token: 0x0400B9BE RID: 47550
		private string audioTitle;

		// Token: 0x0400B9BF RID: 47551
		private int audioTrack;

		// Token: 0x0400B9C0 RID: 47552
		private int audioTrackCount;

		// Token: 0x0400B9C1 RID: 47553
		private int audioYear;

		// Token: 0x0400B9C2 RID: 47554
		private Guid remoteItemItemUniqueId;

		// Token: 0x0400B9C3 RID: 47555
		private string remoteItemServerRelativeUrl;

		// Token: 0x0400B9C4 RID: 47556
		private string remoteItemPath;

		// Token: 0x0400B9C5 RID: 47557
		private string remoteItemParentListViewUrl;

		// Token: 0x0400B9C6 RID: 47558
		private string remoteItemServerRedirectedUrl;

		// Token: 0x0400B9C7 RID: 47559
		private string remoteItemServerRedirectedEmbedUrl;

		// Token: 0x0400B9C8 RID: 47560
		private string remoteItemServerRedirectedPreviewUrl;

		// Token: 0x0400B9C9 RID: 47561
		private string remoteItemSiteUrl;

		// Token: 0x0400B9CA RID: 47562
		private string remoteItemProgId;

		// Token: 0x0400B9CB RID: 47563
		private string remoteItemLinkingUrl;

		// Token: 0x0400B9CC RID: 47564
		private string remoteItemWebUrl;

		// Token: 0x0400B9CD RID: 47565
		private string remoteItemListUrl;

		// Token: 0x0400B9CE RID: 47566
		private Guid remoteItemListId;

		// Token: 0x0400B9CF RID: 47567
		private DateTime contentMigrationDateTime;

		// Token: 0x0400B9D0 RID: 47568
		private string clickThroughId;
	}
}
