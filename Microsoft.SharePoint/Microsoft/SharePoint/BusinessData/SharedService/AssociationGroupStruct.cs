using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x0200373E RID: 14142
	[DataContract(Name = "AssociationGroupStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class AssociationGroupStruct : MetadataObjectStruct
	{
		// Token: 0x06020B61 RID: 133985 RVA: 0x00B5A27A File Offset: 0x00B5847A
		internal AssociationGroupStruct()
		{
		}

		// Token: 0x06020B62 RID: 133986 RVA: 0x00B5A284 File Offset: 0x00B58484
		public AssociationGroupStruct(AssociationGroup associationGroup)
			: base(associationGroup)
		{
			if (associationGroup == null)
			{
				throw new ArgumentNullException("associationGroup");
			}
			this.EntityId = associationGroup.Entity.Id;
			AssociationReferenceCollection associationReferences = associationGroup.AssociationReferences;
			IList<uint> list = new List<uint>(5);
			IList<string> list2 = new List<string>(5);
			IList<string> list3 = new List<string>(5);
			IList<string> list4 = new List<string>(5);
			foreach (AssociationReference associationReference in associationReferences)
			{
				list2.Add(associationReference.Name);
				EntityReference entityReference = associationReference.EntityReference;
				list3.Add(entityReference.Name);
				list4.Add(entityReference.Namespace);
				if (string.IsNullOrEmpty(associationReference.Name) && string.IsNullOrEmpty(entityReference.Name) && string.IsNullOrEmpty(entityReference.Namespace))
				{
					list.Add(associationReference.GetAssociation().Id);
				}
				else
				{
					list.Add(0U);
				}
			}
			this.AssociationIds = new uint[list.Count];
			this.AssociationNames = new string[list2.Count];
			this.AssociationEntityNames = new string[list3.Count];
			this.AssociationEntityNamespaces = new string[list4.Count];
			list.CopyTo(this.AssociationIds, 0);
			list2.CopyTo(this.AssociationNames, 0);
			list3.CopyTo(this.AssociationEntityNames, 0);
			list4.CopyTo(this.AssociationEntityNamespaces, 0);
		}

		// Token: 0x06020B63 RID: 133987 RVA: 0x00B5A408 File Offset: 0x00B58608
		public AssociationGroupStruct(uint id, string name, bool isCached, int version, uint entityId, uint[] associationIds, string[] associationNames, string[] associationEntityNames, string[] associationEntityNamespaces, Guid partitionId)
			: base(id, name, isCached, version, partitionId)
		{
			this.EntityId = entityId;
			this.AssociationIds = associationIds;
			this.AssociationNames = associationNames;
			this.AssociationEntityNames = associationEntityNames;
			this.AssociationEntityNamespaces = associationEntityNamespaces;
		}

		// Token: 0x1700A6AA RID: 42666
		// (get) Token: 0x06020B64 RID: 133988 RVA: 0x00B5A43F File Offset: 0x00B5863F
		// (set) Token: 0x06020B65 RID: 133989 RVA: 0x00B5A447 File Offset: 0x00B58647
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

		// Token: 0x1700A6AB RID: 42667
		// (get) Token: 0x06020B66 RID: 133990 RVA: 0x00B5A450 File Offset: 0x00B58650
		// (set) Token: 0x06020B67 RID: 133991 RVA: 0x00B5A458 File Offset: 0x00B58658
		public uint[] AssociationIds
		{
			get
			{
				return this.associationIds;
			}
			set
			{
				this.associationIds = value;
			}
		}

		// Token: 0x1700A6AC RID: 42668
		// (get) Token: 0x06020B68 RID: 133992 RVA: 0x00B5A461 File Offset: 0x00B58661
		// (set) Token: 0x06020B69 RID: 133993 RVA: 0x00B5A469 File Offset: 0x00B58669
		public string[] AssociationNames
		{
			get
			{
				return this.associationNames;
			}
			set
			{
				this.associationNames = value;
			}
		}

		// Token: 0x1700A6AD RID: 42669
		// (get) Token: 0x06020B6A RID: 133994 RVA: 0x00B5A472 File Offset: 0x00B58672
		// (set) Token: 0x06020B6B RID: 133995 RVA: 0x00B5A47A File Offset: 0x00B5867A
		public string[] AssociationEntityNames
		{
			get
			{
				return this.associationEntityNames;
			}
			set
			{
				this.associationEntityNames = value;
			}
		}

		// Token: 0x1700A6AE RID: 42670
		// (get) Token: 0x06020B6C RID: 133996 RVA: 0x00B5A483 File Offset: 0x00B58683
		// (set) Token: 0x06020B6D RID: 133997 RVA: 0x00B5A48B File Offset: 0x00B5868B
		public string[] AssociationEntityNamespaces
		{
			get
			{
				return this.associationEntityNamespaces;
			}
			set
			{
				this.associationEntityNamespaces = value;
			}
		}

		// Token: 0x1700A6AF RID: 42671
		// (get) Token: 0x06020B6E RID: 133998 RVA: 0x00B5A494 File Offset: 0x00B58694
		internal override MetadataObjectAccessor Accessor
		{
			get
			{
				return AssociationGroupAccessor.Value;
			}
		}

		// Token: 0x06020B6F RID: 133999 RVA: 0x00B5A49B File Offset: 0x00B5869B
		internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
		{
			return type == MetadataObjectConstants.MetadataObjectType.AssociationGroup;
		}

		// Token: 0x06020B70 RID: 134000 RVA: 0x00B5A4A4 File Offset: 0x00B586A4
		internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
		{
			AssociationGroupStruct associationGroupStruct = (AssociationGroupStruct)AssociationGroupAccessor.Value.GetMetadataObjectById(base.Id, base.PartitionId, dbSessionWrapper);
			this.entityId = associationGroupStruct.entityId;
		}

		// Token: 0x0401AA64 RID: 109156
		[DataMember]
		private uint[] associationIds;

		// Token: 0x0401AA65 RID: 109157
		[DataMember]
		private string[] associationNames;

		// Token: 0x0401AA66 RID: 109158
		[DataMember]
		private string[] associationEntityNames;

		// Token: 0x0401AA67 RID: 109159
		[DataMember]
		private string[] associationEntityNamespaces;

		// Token: 0x0401AA68 RID: 109160
		[DataMember]
		private uint entityId;
	}
}
