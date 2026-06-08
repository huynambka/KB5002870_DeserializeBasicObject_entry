using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003747 RID: 14151
	[DataContract(Name = "IdentifierStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class IdentifierStruct : MetadataObjectStruct
	{
		// Token: 0x06020BD5 RID: 134101 RVA: 0x00B5AFC6 File Offset: 0x00B591C6
		internal IdentifierStruct()
		{
		}

		// Token: 0x06020BD6 RID: 134102 RVA: 0x00B5AFD0 File Offset: 0x00B591D0
		public IdentifierStruct(Identifier identifier)
			: base(identifier)
		{
			if (identifier == null)
			{
				throw new ArgumentNullException("identifier");
			}
			this.TypeName = identifier.Type.FullName;
			this.OrdinalNumber = identifier.OrdinalNumber;
			this.EntityId = identifier.Entity.Id;
		}

		// Token: 0x06020BD7 RID: 134103 RVA: 0x00B5B020 File Offset: 0x00B59220
		public IdentifierStruct(uint id, string name, bool isCached, int version, string typeName, byte ordinalNumber, uint entityId, Guid partitionId)
			: base(id, name, isCached, version, partitionId)
		{
			this.TypeName = typeName;
			this.OrdinalNumber = ordinalNumber;
			this.EntityId = entityId;
		}

		// Token: 0x1700A6D7 RID: 42711
		// (get) Token: 0x06020BD8 RID: 134104 RVA: 0x00B5B047 File Offset: 0x00B59247
		// (set) Token: 0x06020BD9 RID: 134105 RVA: 0x00B5B04F File Offset: 0x00B5924F
		public string TypeName
		{
			get
			{
				return this.typeName;
			}
			set
			{
				this.typeName = value;
			}
		}

		// Token: 0x1700A6D8 RID: 42712
		// (get) Token: 0x06020BDA RID: 134106 RVA: 0x00B5B058 File Offset: 0x00B59258
		// (set) Token: 0x06020BDB RID: 134107 RVA: 0x00B5B060 File Offset: 0x00B59260
		public byte OrdinalNumber
		{
			get
			{
				return this.ordinalNumber;
			}
			set
			{
				this.ordinalNumber = value;
			}
		}

		// Token: 0x1700A6D9 RID: 42713
		// (get) Token: 0x06020BDC RID: 134108 RVA: 0x00B5B069 File Offset: 0x00B59269
		// (set) Token: 0x06020BDD RID: 134109 RVA: 0x00B5B071 File Offset: 0x00B59271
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

		// Token: 0x1700A6DA RID: 42714
		// (get) Token: 0x06020BDE RID: 134110 RVA: 0x00B5B07A File Offset: 0x00B5927A
		internal override MetadataObjectAccessor Accessor
		{
			get
			{
				return IdentifierAccessor.Value;
			}
		}

		// Token: 0x06020BDF RID: 134111 RVA: 0x00B5B081 File Offset: 0x00B59281
		internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
		{
			return type == MetadataObjectConstants.MetadataObjectType.Identifier;
		}

		// Token: 0x06020BE0 RID: 134112 RVA: 0x00B5B088 File Offset: 0x00B59288
		internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
		{
			IdentifierStruct identifierStruct = (IdentifierStruct)IdentifierAccessor.Value.GetMetadataObjectById(base.Id, base.PartitionId, dbSessionWrapper);
			this.entityId = identifierStruct.entityId;
		}

		// Token: 0x0401AA90 RID: 109200
		[DataMember]
		private string typeName;

		// Token: 0x0401AA91 RID: 109201
		[DataMember]
		private byte ordinalNumber;

		// Token: 0x0401AA92 RID: 109202
		[DataMember]
		private uint entityId;
	}
}
