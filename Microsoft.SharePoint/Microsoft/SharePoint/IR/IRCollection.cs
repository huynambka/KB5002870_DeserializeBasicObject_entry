using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BCF RID: 7119
	[DataContract]
	internal class IRCollection : IRStorageEntityBase
	{
		// Token: 0x17005632 RID: 22066
		// (get) Token: 0x06011A4F RID: 72271 RVA: 0x006D5244 File Offset: 0x006D3444
		// (set) Token: 0x06011A50 RID: 72272 RVA: 0x006D524C File Offset: 0x006D344C
		[DataMember]
		internal Guid CollectionId
		{
			get
			{
				return this.collectionId;
			}
			set
			{
				this.collectionId = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<Guid>(() => new IRCollection().CollectionId));
			}
		}

		// Token: 0x17005633 RID: 22067
		// (get) Token: 0x06011A51 RID: 72273 RVA: 0x006D52AA File Offset: 0x006D34AA
		// (set) Token: 0x06011A52 RID: 72274 RVA: 0x006D52B4 File Offset: 0x006D34B4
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
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRCollection().Title));
			}
		}

		// Token: 0x17005634 RID: 22068
		// (get) Token: 0x06011A53 RID: 72275 RVA: 0x006D5312 File Offset: 0x006D3512
		// (set) Token: 0x06011A54 RID: 72276 RVA: 0x006D531C File Offset: 0x006D351C
		[DataMember]
		internal string CoverId
		{
			get
			{
				return this.coverId;
			}
			set
			{
				this.coverId = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRCollection().CoverId));
			}
		}

		// Token: 0x17005635 RID: 22069
		// (get) Token: 0x06011A55 RID: 72277 RVA: 0x006D537A File Offset: 0x006D357A
		// (set) Token: 0x06011A56 RID: 72278 RVA: 0x006D5384 File Offset: 0x006D3584
		[DataMember]
		internal DateTime CreatedDateTime
		{
			get
			{
				return this.createdDateTime;
			}
			set
			{
				this.createdDateTime = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<DateTime>(() => new IRCollection().CreatedDateTime));
			}
		}

		// Token: 0x17005636 RID: 22070
		// (get) Token: 0x06011A57 RID: 72279 RVA: 0x006D53E2 File Offset: 0x006D35E2
		// (set) Token: 0x06011A58 RID: 72280 RVA: 0x006D53EC File Offset: 0x006D35EC
		[DataMember]
		internal DateTime LastModifiedDateTime
		{
			get
			{
				return this.lastModifiedDateTime;
			}
			set
			{
				this.lastModifiedDateTime = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<DateTime>(() => new IRCollection().LastModifiedDateTime));
			}
		}

		// Token: 0x17005637 RID: 22071
		// (get) Token: 0x06011A59 RID: 72281 RVA: 0x006D544A File Offset: 0x006D364A
		// (set) Token: 0x06011A5A RID: 72282 RVA: 0x006D5454 File Offset: 0x006D3654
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
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<int>(() => new IRCollection().ChildCount));
			}
		}

		// Token: 0x0400B96D RID: 47469
		private Guid collectionId;

		// Token: 0x0400B96E RID: 47470
		private string title;

		// Token: 0x0400B96F RID: 47471
		private string coverId;

		// Token: 0x0400B970 RID: 47472
		private DateTime createdDateTime;

		// Token: 0x0400B971 RID: 47473
		private DateTime lastModifiedDateTime;

		// Token: 0x0400B972 RID: 47474
		private int childCount;
	}
}
