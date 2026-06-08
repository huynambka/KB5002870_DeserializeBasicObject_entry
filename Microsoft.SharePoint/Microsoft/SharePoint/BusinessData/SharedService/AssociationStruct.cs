using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x0200373D RID: 14141
	[KnownType(typeof(MethodInstanceStruct))]
	[DataContract(Name = "AssociationStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class AssociationStruct : MethodInstanceStruct
	{
		// Token: 0x06020B53 RID: 133971 RVA: 0x00B5A0E2 File Offset: 0x00B582E2
		internal AssociationStruct()
		{
		}

		// Token: 0x06020B54 RID: 133972 RVA: 0x00B5A0EC File Offset: 0x00B582EC
		public AssociationStruct(Association association)
			: base(association)
		{
			if (association == null)
			{
				throw new ArgumentNullException("association");
			}
			EntityReferenceCollection sourceEntityReferences = association.SourceEntityReferences;
			IList<string> list = new List<string>(5);
			IList<string> list2 = new List<string>(5);
			foreach (EntityReference entityReference in sourceEntityReferences)
			{
				list.Add(entityReference.Name);
				list2.Add(entityReference.Namespace);
			}
			this.SourceEntityNames = new string[list.Count];
			this.SourceEntityNamespaces = new string[list2.Count];
			list.CopyTo(this.SourceEntityNames, 0);
			list2.CopyTo(this.SourceEntityNamespaces, 0);
			EntityReference destinationEntityReference = association.DestinationEntityReference;
			this.DestinationEntityName = destinationEntityReference.Name;
			this.DestinationEntityNamespace = destinationEntityReference.Namespace;
		}

		// Token: 0x06020B55 RID: 133973 RVA: 0x00B5A1D4 File Offset: 0x00B583D4
		public AssociationStruct(uint id, string name, bool isCached, int version, MethodInstanceType methodInstanceType, bool isDefault, uint methodId, uint returnTypeDescriptorId, string[] sourceEntityNames, string[] sourceEntityNamespaces, string destinationEntityName, string destinationEntityNamespace, uint associationGroupId, Guid partitionId)
			: base(id, name, isCached, version, methodInstanceType, isDefault, methodId, returnTypeDescriptorId, partitionId)
		{
			this.SourceEntityNames = sourceEntityNames;
			this.SourceEntityNamespaces = sourceEntityNamespaces;
			this.DestinationEntityName = destinationEntityName;
			this.DestinationEntityNamespace = destinationEntityNamespace;
			this.AssociationGroupId = associationGroupId;
		}

		// Token: 0x1700A6A4 RID: 42660
		// (get) Token: 0x06020B56 RID: 133974 RVA: 0x00B5A21E File Offset: 0x00B5841E
		// (set) Token: 0x06020B57 RID: 133975 RVA: 0x00B5A226 File Offset: 0x00B58426
		public string[] SourceEntityNames
		{
			get
			{
				return this.sourceEntityNames;
			}
			set
			{
				this.sourceEntityNames = value;
			}
		}

		// Token: 0x1700A6A5 RID: 42661
		// (get) Token: 0x06020B58 RID: 133976 RVA: 0x00B5A22F File Offset: 0x00B5842F
		// (set) Token: 0x06020B59 RID: 133977 RVA: 0x00B5A237 File Offset: 0x00B58437
		public string[] SourceEntityNamespaces
		{
			get
			{
				return this.sourceEntityNamespaces;
			}
			set
			{
				this.sourceEntityNamespaces = value;
			}
		}

		// Token: 0x1700A6A6 RID: 42662
		// (get) Token: 0x06020B5A RID: 133978 RVA: 0x00B5A240 File Offset: 0x00B58440
		// (set) Token: 0x06020B5B RID: 133979 RVA: 0x00B5A248 File Offset: 0x00B58448
		public string DestinationEntityName
		{
			get
			{
				return this.destinationEntityName;
			}
			set
			{
				this.destinationEntityName = value;
			}
		}

		// Token: 0x1700A6A7 RID: 42663
		// (get) Token: 0x06020B5C RID: 133980 RVA: 0x00B5A251 File Offset: 0x00B58451
		// (set) Token: 0x06020B5D RID: 133981 RVA: 0x00B5A259 File Offset: 0x00B58459
		public string DestinationEntityNamespace
		{
			get
			{
				return this.destinationEntityNamespace;
			}
			set
			{
				this.destinationEntityNamespace = value;
			}
		}

		// Token: 0x1700A6A8 RID: 42664
		// (get) Token: 0x06020B5E RID: 133982 RVA: 0x00B5A262 File Offset: 0x00B58462
		// (set) Token: 0x06020B5F RID: 133983 RVA: 0x00B5A26A File Offset: 0x00B5846A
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

		// Token: 0x1700A6A9 RID: 42665
		// (get) Token: 0x06020B60 RID: 133984 RVA: 0x00B5A273 File Offset: 0x00B58473
		internal override MetadataObjectAccessor Accessor
		{
			get
			{
				return AssociationAccessor.Value;
			}
		}

		// Token: 0x0401AA5F RID: 109151
		[DataMember]
		private string[] sourceEntityNames;

		// Token: 0x0401AA60 RID: 109152
		[DataMember]
		private string[] sourceEntityNamespaces;

		// Token: 0x0401AA61 RID: 109153
		[DataMember]
		private string destinationEntityName;

		// Token: 0x0401AA62 RID: 109154
		[DataMember]
		private string destinationEntityNamespace;

		// Token: 0x0401AA63 RID: 109155
		[DataMember]
		private uint associationGroupId;
	}
}
