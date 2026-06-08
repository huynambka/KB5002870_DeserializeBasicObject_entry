using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003740 RID: 14144
	[DataContract(Name = "AssociationReferenceStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class AssociationReferenceStruct
	{
		// Token: 0x06020B7E RID: 134014 RVA: 0x00B5A578 File Offset: 0x00B58778
		public AssociationReferenceStruct(uint id, uint associationGroupId, int associationGroupObjectVersion, uint associationId, string _entityName, string _entityNamespace, string _associationName, bool isReverse, Guid partitionId)
		{
			this.Id = id;
			this.AssociationGroupId = associationGroupId;
			this.AssociationGroupObjectVersion = associationGroupObjectVersion;
			this.isReverse = isReverse;
			this.AssociationId = associationId;
			this._EntityName = _entityName;
			this._EntityNamespace = _entityNamespace;
			this._AssociationName = _associationName;
			this.PartitionId = partitionId;
		}

		// Token: 0x06020B7F RID: 134015 RVA: 0x00B5A5D0 File Offset: 0x00B587D0
		internal AssociationReferenceStruct(AssociationGroupAssociationReference reference)
		{
			this.Id = reference.Id;
			this.AssociationGroupId = reference.AssociationGroupId;
			this.isReverse = reference.IsReverse;
			this.AssociationId = 0U;
			this._EntityName = reference.EntityReference.Name;
			this._EntityNamespace = reference.EntityReference.Namespace;
			this._AssociationName = reference.Name;
			this.PartitionId = reference.Catalog.PartitionId;
			this.AssociationGroupObjectVersion = reference.AssociationGroupObjectVersion;
		}

		// Token: 0x1700A6B6 RID: 42678
		// (get) Token: 0x06020B80 RID: 134016 RVA: 0x00B5A659 File Offset: 0x00B58859
		// (set) Token: 0x06020B81 RID: 134017 RVA: 0x00B5A661 File Offset: 0x00B58861
		public uint Id
		{
			get
			{
				return this.id;
			}
			set
			{
				this.id = value;
			}
		}

		// Token: 0x1700A6B7 RID: 42679
		// (get) Token: 0x06020B82 RID: 134018 RVA: 0x00B5A66A File Offset: 0x00B5886A
		// (set) Token: 0x06020B83 RID: 134019 RVA: 0x00B5A672 File Offset: 0x00B58872
		public uint AssociationGroupId
		{
			get
			{
				return this.associationGroupId;
			}
			set
			{
				this.associationGroupId = value;
			}
		}

		// Token: 0x1700A6B8 RID: 42680
		// (get) Token: 0x06020B84 RID: 134020 RVA: 0x00B5A67B File Offset: 0x00B5887B
		// (set) Token: 0x06020B85 RID: 134021 RVA: 0x00B5A683 File Offset: 0x00B58883
		public int AssociationGroupObjectVersion
		{
			get
			{
				return this.associationGroupObjectVersion;
			}
			set
			{
				this.associationGroupObjectVersion = value;
			}
		}

		// Token: 0x1700A6B9 RID: 42681
		// (get) Token: 0x06020B86 RID: 134022 RVA: 0x00B5A68C File Offset: 0x00B5888C
		// (set) Token: 0x06020B87 RID: 134023 RVA: 0x00B5A694 File Offset: 0x00B58894
		public uint AssociationId
		{
			get
			{
				return this.associationId;
			}
			set
			{
				this.associationId = value;
			}
		}

		// Token: 0x1700A6BA RID: 42682
		// (get) Token: 0x06020B88 RID: 134024 RVA: 0x00B5A69D File Offset: 0x00B5889D
		// (set) Token: 0x06020B89 RID: 134025 RVA: 0x00B5A6A5 File Offset: 0x00B588A5
		public bool IsReverse
		{
			get
			{
				return this.isReverse;
			}
			set
			{
				this.isReverse = value;
			}
		}

		// Token: 0x1700A6BB RID: 42683
		// (get) Token: 0x06020B8A RID: 134026 RVA: 0x00B5A6AE File Offset: 0x00B588AE
		// (set) Token: 0x06020B8B RID: 134027 RVA: 0x00B5A6B6 File Offset: 0x00B588B6
		public string _EntityName
		{
			get
			{
				return this._entityName;
			}
			set
			{
				this._entityName = value;
			}
		}

		// Token: 0x1700A6BC RID: 42684
		// (get) Token: 0x06020B8C RID: 134028 RVA: 0x00B5A6BF File Offset: 0x00B588BF
		// (set) Token: 0x06020B8D RID: 134029 RVA: 0x00B5A6C7 File Offset: 0x00B588C7
		public string _EntityNamespace
		{
			get
			{
				return this._entityNamespace;
			}
			set
			{
				this._entityNamespace = value;
			}
		}

		// Token: 0x1700A6BD RID: 42685
		// (get) Token: 0x06020B8E RID: 134030 RVA: 0x00B5A6D0 File Offset: 0x00B588D0
		// (set) Token: 0x06020B8F RID: 134031 RVA: 0x00B5A6D8 File Offset: 0x00B588D8
		public string _AssociationName
		{
			get
			{
				return this._associationName;
			}
			set
			{
				this._associationName = value;
			}
		}

		// Token: 0x1700A6BE RID: 42686
		// (get) Token: 0x06020B90 RID: 134032 RVA: 0x00B5A6E1 File Offset: 0x00B588E1
		// (set) Token: 0x06020B91 RID: 134033 RVA: 0x00B5A6E9 File Offset: 0x00B588E9
		public Guid PartitionId
		{
			get
			{
				return this.partitionId;
			}
			set
			{
				this.partitionId = value;
			}
		}

		// Token: 0x0401AA6F RID: 109167
		[DataMember]
		private uint id;

		// Token: 0x0401AA70 RID: 109168
		[DataMember]
		private uint associationGroupId;

		// Token: 0x0401AA71 RID: 109169
		[DataMember]
		private int associationGroupObjectVersion;

		// Token: 0x0401AA72 RID: 109170
		[DataMember]
		private bool isReverse;

		// Token: 0x0401AA73 RID: 109171
		[DataMember]
		private uint associationId;

		// Token: 0x0401AA74 RID: 109172
		[DataMember]
		private string _entityName;

		// Token: 0x0401AA75 RID: 109173
		[DataMember]
		private string _entityNamespace;

		// Token: 0x0401AA76 RID: 109174
		[DataMember]
		private string _associationName;

		// Token: 0x0401AA77 RID: 109175
		[DataMember]
		private Guid partitionId;
	}
}
