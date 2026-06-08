using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x0200373F RID: 14143
	[DataContract(Name = "AssociationMemberStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class AssociationMemberStruct
	{
		// Token: 0x06020B71 RID: 134001 RVA: 0x00B5A4DA File Offset: 0x00B586DA
		public AssociationMemberStruct(uint associationId, uint entityId, byte role, string _entityName, string _entityNamespace, Guid partitionId)
		{
			this.AssociationId = associationId;
			this.EntityId = entityId;
			this.Role = role;
			this._EntityName = _entityName;
			this._EntityNamespace = _entityNamespace;
			this.PartitionId = partitionId;
		}

		// Token: 0x1700A6B0 RID: 42672
		// (get) Token: 0x06020B72 RID: 134002 RVA: 0x00B5A50F File Offset: 0x00B5870F
		// (set) Token: 0x06020B73 RID: 134003 RVA: 0x00B5A517 File Offset: 0x00B58717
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

		// Token: 0x1700A6B1 RID: 42673
		// (get) Token: 0x06020B74 RID: 134004 RVA: 0x00B5A520 File Offset: 0x00B58720
		// (set) Token: 0x06020B75 RID: 134005 RVA: 0x00B5A528 File Offset: 0x00B58728
		public uint EntityId
		{
			get
			{
				return this.entityId;
			}
			set
			{
				this.entityId = value;
			}
		}

		// Token: 0x1700A6B2 RID: 42674
		// (get) Token: 0x06020B76 RID: 134006 RVA: 0x00B5A531 File Offset: 0x00B58731
		// (set) Token: 0x06020B77 RID: 134007 RVA: 0x00B5A539 File Offset: 0x00B58739
		public byte Role
		{
			get
			{
				return this.role;
			}
			set
			{
				this.role = value;
			}
		}

		// Token: 0x1700A6B3 RID: 42675
		// (get) Token: 0x06020B78 RID: 134008 RVA: 0x00B5A542 File Offset: 0x00B58742
		// (set) Token: 0x06020B79 RID: 134009 RVA: 0x00B5A54A File Offset: 0x00B5874A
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

		// Token: 0x1700A6B4 RID: 42676
		// (get) Token: 0x06020B7A RID: 134010 RVA: 0x00B5A553 File Offset: 0x00B58753
		// (set) Token: 0x06020B7B RID: 134011 RVA: 0x00B5A55B File Offset: 0x00B5875B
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

		// Token: 0x1700A6B5 RID: 42677
		// (get) Token: 0x06020B7C RID: 134012 RVA: 0x00B5A564 File Offset: 0x00B58764
		// (set) Token: 0x06020B7D RID: 134013 RVA: 0x00B5A56C File Offset: 0x00B5876C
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

		// Token: 0x0401AA69 RID: 109161
		[DataMember]
		private uint associationId;

		// Token: 0x0401AA6A RID: 109162
		[DataMember]
		private uint entityId;

		// Token: 0x0401AA6B RID: 109163
		[DataMember]
		private byte role;

		// Token: 0x0401AA6C RID: 109164
		[DataMember]
		private string _entityName;

		// Token: 0x0401AA6D RID: 109165
		[DataMember]
		private string _entityNamespace;

		// Token: 0x0401AA6E RID: 109166
		[DataMember]
		private Guid partitionId;
	}
}
