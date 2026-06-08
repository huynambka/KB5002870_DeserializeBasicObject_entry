using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BD1 RID: 7121
	[DataContract]
	internal class IRReferenceCollection : IRStorageEntityBase
	{
		// Token: 0x17005696 RID: 22166
		// (get) Token: 0x06011B1A RID: 72474 RVA: 0x006D7B56 File Offset: 0x006D5D56
		// (set) Token: 0x06011B1B RID: 72475 RVA: 0x006D7B60 File Offset: 0x006D5D60
		[DataMember]
		internal Guid ReferenceCollectionId
		{
			get
			{
				return this.referenceCollectionId;
			}
			set
			{
				this.referenceCollectionId = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<Guid>(() => new IRReferenceCollection().ReferenceCollectionId));
			}
		}

		// Token: 0x17005697 RID: 22167
		// (get) Token: 0x06011B1C RID: 72476 RVA: 0x006D7BBE File Offset: 0x006D5DBE
		// (set) Token: 0x06011B1D RID: 72477 RVA: 0x006D7BC8 File Offset: 0x006D5DC8
		[DataMember]
		internal string CollectionId
		{
			get
			{
				return this.collectionId;
			}
			set
			{
				this.collectionId = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReferenceCollection().CollectionId));
			}
		}

		// Token: 0x17005698 RID: 22168
		// (get) Token: 0x06011B1E RID: 72478 RVA: 0x006D7C26 File Offset: 0x006D5E26
		// (set) Token: 0x06011B1F RID: 72479 RVA: 0x006D7C30 File Offset: 0x006D5E30
		[DataMember]
		internal string ReferenceId
		{
			get
			{
				return this.referenceId;
			}
			set
			{
				this.referenceId = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReferenceCollection().ReferenceId));
			}
		}

		// Token: 0x17005699 RID: 22169
		// (get) Token: 0x06011B20 RID: 72480 RVA: 0x006D7C8E File Offset: 0x006D5E8E
		// (set) Token: 0x06011B21 RID: 72481 RVA: 0x006D7C98 File Offset: 0x006D5E98
		[DataMember]
		internal string Role
		{
			get
			{
				return this.role;
			}
			set
			{
				this.role = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReferenceCollection().Role));
			}
		}

		// Token: 0x1700569A RID: 22170
		// (get) Token: 0x06011B22 RID: 72482 RVA: 0x006D7CF6 File Offset: 0x006D5EF6
		// (set) Token: 0x06011B23 RID: 72483 RVA: 0x006D7D00 File Offset: 0x006D5F00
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
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<DateTime>(() => new IRReferenceCollection().LastModifiedDateTime));
			}
		}

		// Token: 0x1700569B RID: 22171
		// (get) Token: 0x06011B24 RID: 72484 RVA: 0x006D7D5E File Offset: 0x006D5F5E
		// (set) Token: 0x06011B25 RID: 72485 RVA: 0x006D7D68 File Offset: 0x006D5F68
		[DataMember]
		internal string CreatedByID
		{
			get
			{
				return this.createdByID;
			}
			set
			{
				this.createdByID = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReferenceCollection().CreatedByID));
			}
		}

		// Token: 0x1700569C RID: 22172
		// (get) Token: 0x06011B26 RID: 72486 RVA: 0x006D7DC6 File Offset: 0x006D5FC6
		// (set) Token: 0x06011B27 RID: 72487 RVA: 0x006D7DD0 File Offset: 0x006D5FD0
		[DataMember]
		internal string CreatedByDisplayName
		{
			get
			{
				return this.createdByDisplayName;
			}
			set
			{
				this.createdByDisplayName = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReferenceCollection().CreatedByDisplayName));
			}
		}

		// Token: 0x1700569D RID: 22173
		// (get) Token: 0x06011B28 RID: 72488 RVA: 0x006D7E2E File Offset: 0x006D602E
		// (set) Token: 0x06011B29 RID: 72489 RVA: 0x006D7E38 File Offset: 0x006D6038
		[DataMember]
		internal string CreatedBySipAddress
		{
			get
			{
				return this.createdBySipAddress;
			}
			set
			{
				this.createdBySipAddress = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReferenceCollection().CreatedBySipAddress));
			}
		}

		// Token: 0x1700569E RID: 22174
		// (get) Token: 0x06011B2A RID: 72490 RVA: 0x006D7E96 File Offset: 0x006D6096
		// (set) Token: 0x06011B2B RID: 72491 RVA: 0x006D7EA0 File Offset: 0x006D60A0
		[DataMember]
		internal Guid CreatedByTenantId
		{
			get
			{
				return this.createdByTenantId;
			}
			set
			{
				this.createdByTenantId = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<Guid>(() => new IRReferenceCollection().CreatedByTenantId));
			}
		}

		// Token: 0x1700569F RID: 22175
		// (get) Token: 0x06011B2C RID: 72492 RVA: 0x006D7EFE File Offset: 0x006D60FE
		// (set) Token: 0x06011B2D RID: 72493 RVA: 0x006D7F08 File Offset: 0x006D6108
		[DataMember]
		internal string CreatedByTenantName
		{
			get
			{
				return this.createdByTenantName;
			}
			set
			{
				this.createdByTenantName = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<string>(() => new IRReferenceCollection().CreatedByTenantName));
			}
		}

		// Token: 0x170056A0 RID: 22176
		// (get) Token: 0x06011B2E RID: 72494 RVA: 0x006D7F66 File Offset: 0x006D6166
		// (set) Token: 0x06011B2F RID: 72495 RVA: 0x006D7F70 File Offset: 0x006D6170
		[DataMember]
		internal DateTime CreatedByDateTime
		{
			get
			{
				return this.createdByDateTime;
			}
			set
			{
				this.createdByDateTime = value;
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName<DateTime>(() => new IRReferenceCollection().CreatedByDateTime));
			}
		}

		// Token: 0x06011B30 RID: 72496 RVA: 0x006D7FCE File Offset: 0x006D61CE
		public override Guid GetUinqueId()
		{
			return this.ReferenceCollectionId;
		}

		// Token: 0x0400B9D1 RID: 47569
		private Guid referenceCollectionId;

		// Token: 0x0400B9D2 RID: 47570
		private string collectionId;

		// Token: 0x0400B9D3 RID: 47571
		private string referenceId;

		// Token: 0x0400B9D4 RID: 47572
		private string role;

		// Token: 0x0400B9D5 RID: 47573
		private DateTime lastModifiedDateTime;

		// Token: 0x0400B9D6 RID: 47574
		private string createdByID;

		// Token: 0x0400B9D7 RID: 47575
		private string createdByDisplayName;

		// Token: 0x0400B9D8 RID: 47576
		private string createdBySipAddress;

		// Token: 0x0400B9D9 RID: 47577
		private Guid createdByTenantId;

		// Token: 0x0400B9DA RID: 47578
		private string createdByTenantName;

		// Token: 0x0400B9DB RID: 47579
		private DateTime createdByDateTime;
	}
}
