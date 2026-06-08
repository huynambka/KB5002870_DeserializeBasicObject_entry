using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003754 RID: 14164
	[DataContract(Name = "TypeDescriptorStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class TypeDescriptorStruct : MetadataObjectStruct, IParseContextTypeDescriptor, IParseContextMetadataObject
	{
		// Token: 0x06020C43 RID: 134211 RVA: 0x00B5BCDC File Offset: 0x00B59EDC
		internal TypeDescriptorStruct()
		{
			this.Flags = TypeDescriptorFlags.None;
		}

		// Token: 0x06020C44 RID: 134212 RVA: 0x00B5BCEC File Offset: 0x00B59EEC
		public TypeDescriptorStruct(Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor typeDescriptor)
			: base(typeDescriptor)
		{
			if (typeDescriptor == null)
			{
				throw new ArgumentNullException("typeDescriptor");
			}
			this.TypeName = typeDescriptor.TypeName;
			this.LobName = typeDescriptor.LobName;
			this.Flags = typeDescriptor.Flags;
			this.ContainsIdentifier = typeDescriptor.ContainsIdentifier;
			this.ContainsFilterDescriptor = typeDescriptor.ContainsFilterDescriptor;
			this.ContainsReadOnly = typeDescriptor.ContainsReadOnly;
			this.ParameterId = typeDescriptor.Parameter.Id;
			Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor parentTypeDescriptor = typeDescriptor.ParentTypeDescriptor;
			if (parentTypeDescriptor != null)
			{
				this.ParentTypeDescriptorId = parentTypeDescriptor.Id;
			}
			else
			{
				this.ParentTypeDescriptorId = 0U;
			}
			FilterDescriptor filterDescriptor = typeDescriptor.FilterDescriptor;
			if (filterDescriptor != null)
			{
				this.FilterDescriptorId = filterDescriptor.Id;
			}
			if (typeDescriptor.IsAssociationSet)
			{
				AssociationReference associationReference = typeDescriptor.AssociationReference;
				uint num = 0U;
				string text = null;
				string text2 = null;
				string text3 = null;
				if (associationReference != null)
				{
					if (associationReference.IsResolved())
					{
						num = associationReference.GetAssociation().Id;
					}
					else
					{
						text = associationReference.Name;
						EntityReference entityReference = associationReference.EntityReference;
						text2 = entityReference.Name;
						text3 = entityReference.Namespace;
					}
				}
				this.AssociationId = num;
				this.AssociationReferenceName = text;
				this.AssociationReferenceEntityName = text2;
				this.AssociationReferenceEntityNamespace = text3;
			}
			if (typeDescriptor.IsIdentifierSet)
			{
				IdentifierReference identifierReference = typeDescriptor.IdentifierReference;
				uint num2 = 0U;
				string text4 = null;
				string text5 = null;
				string text6 = null;
				if (identifierReference != null)
				{
					if (identifierReference.IsResolved())
					{
						num2 = identifierReference.GetIdentifier().Id;
					}
					else
					{
						text4 = identifierReference.Name;
						EntityReference entityReference2 = identifierReference.EntityReference;
						text5 = entityReference2.Name;
						text6 = entityReference2.Namespace;
					}
				}
				this.IdentifierId = num2;
				this.IdentifierReferenceName = text4;
				this.IdentifierReferenceEntityName = text5;
				this.IdentifierReferenceEntityNamespace = text6;
			}
			this.serializedRules = typeDescriptor.SerializedInterpretation;
		}

		// Token: 0x06020C45 RID: 134213 RVA: 0x00B5BE9C File Offset: 0x00B5A09C
		public TypeDescriptorStruct(uint id, string name, bool isCached, int version, string typeName, string lobName, TypeDescriptorFlags flags, bool containsIdentifier, bool containsFilterDescriptor, bool containsReadOnly, uint parameterId, uint parentTypeDescriptorId, uint filterDescriptorId, uint identifierId, uint associationId, string associationReferenceName, string associationReferenceEntityName, string associationReferenceEntityNamespace, string identifierReferenceName, string identifierReferenceEntityName, string identifierReferenceEntityNamespace, Guid partitionId)
			: base(id, name, isCached, version, partitionId)
		{
			this.TypeName = typeName;
			this.LobName = lobName;
			this.Flags = flags;
			this.ContainsIdentifier = containsIdentifier;
			this.ContainsFilterDescriptor = containsFilterDescriptor;
			this.ContainsReadOnly = containsReadOnly;
			this.ParameterId = parameterId;
			this.ParentTypeDescriptorId = parentTypeDescriptorId;
			this.FilterDescriptorId = filterDescriptorId;
			this.AssociationId = associationId;
			this.IdentifierId = identifierId;
			this.AssociationReferenceName = associationReferenceName;
			this.AssociationReferenceEntityName = associationReferenceEntityName;
			this.AssociationReferenceEntityNamespace = associationReferenceEntityNamespace;
			this.IdentifierReferenceName = identifierReferenceName;
			this.IdentifierReferenceEntityName = identifierReferenceEntityName;
			this.IdentifierReferenceEntityNamespace = identifierReferenceEntityNamespace;
		}

		// Token: 0x1700A6F9 RID: 42745
		// (get) Token: 0x06020C46 RID: 134214 RVA: 0x00B5BF3E File Offset: 0x00B5A13E
		// (set) Token: 0x06020C47 RID: 134215 RVA: 0x00B5BF46 File Offset: 0x00B5A146
		public bool ContainsIdentifier
		{
			get
			{
				return this.containsIdentifier;
			}
			set
			{
				this.containsIdentifier = value;
			}
		}

		// Token: 0x1700A6FA RID: 42746
		// (get) Token: 0x06020C48 RID: 134216 RVA: 0x00B5BF4F File Offset: 0x00B5A14F
		// (set) Token: 0x06020C49 RID: 134217 RVA: 0x00B5BF57 File Offset: 0x00B5A157
		public bool ContainsFilterDescriptor
		{
			get
			{
				return this.containsFilterDescriptor;
			}
			set
			{
				this.containsFilterDescriptor = value;
			}
		}

		// Token: 0x1700A6FB RID: 42747
		// (get) Token: 0x06020C4A RID: 134218 RVA: 0x00B5BF60 File Offset: 0x00B5A160
		// (set) Token: 0x06020C4B RID: 134219 RVA: 0x00B5BF68 File Offset: 0x00B5A168
		public bool ContainsReadOnly
		{
			get
			{
				return this.containsReadOnly;
			}
			set
			{
				this.containsReadOnly = value;
			}
		}

		// Token: 0x1700A6FC RID: 42748
		// (get) Token: 0x06020C4C RID: 134220 RVA: 0x00B5BF71 File Offset: 0x00B5A171
		// (set) Token: 0x06020C4D RID: 134221 RVA: 0x00B5BF79 File Offset: 0x00B5A179
		public string LobName
		{
			get
			{
				return this.lobName;
			}
			set
			{
				this.lobName = value;
			}
		}

		// Token: 0x1700A6FD RID: 42749
		// (get) Token: 0x06020C4E RID: 134222 RVA: 0x00B5BF82 File Offset: 0x00B5A182
		// (set) Token: 0x06020C4F RID: 134223 RVA: 0x00B5BF8A File Offset: 0x00B5A18A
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

		// Token: 0x1700A6FE RID: 42750
		// (get) Token: 0x06020C50 RID: 134224 RVA: 0x00B5BF93 File Offset: 0x00B5A193
		// (set) Token: 0x06020C51 RID: 134225 RVA: 0x00B5BF9B File Offset: 0x00B5A19B
		public TypeDescriptorFlags Flags
		{
			get
			{
				return this.flags;
			}
			set
			{
				this.flags = value;
			}
		}

		// Token: 0x1700A6FF RID: 42751
		// (get) Token: 0x06020C52 RID: 134226 RVA: 0x00B5BFA4 File Offset: 0x00B5A1A4
		// (set) Token: 0x06020C53 RID: 134227 RVA: 0x00B5BFAC File Offset: 0x00B5A1AC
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

		// Token: 0x1700A700 RID: 42752
		// (get) Token: 0x06020C54 RID: 134228 RVA: 0x00B5BFB5 File Offset: 0x00B5A1B5
		// (set) Token: 0x06020C55 RID: 134229 RVA: 0x00B5BFBD File Offset: 0x00B5A1BD
		public uint FilterDescriptorId
		{
			get
			{
				return this.filterDescriptorId;
			}
			set
			{
				this.filterDescriptorId = value;
			}
		}

		// Token: 0x1700A701 RID: 42753
		// (get) Token: 0x06020C56 RID: 134230 RVA: 0x00B5BFC6 File Offset: 0x00B5A1C6
		// (set) Token: 0x06020C57 RID: 134231 RVA: 0x00B5BFCE File Offset: 0x00B5A1CE
		public uint ParameterId
		{
			get
			{
				return this.parameterId;
			}
			set
			{
				this.parameterId = value;
			}
		}

		// Token: 0x1700A702 RID: 42754
		// (get) Token: 0x06020C58 RID: 134232 RVA: 0x00B5BFD7 File Offset: 0x00B5A1D7
		// (set) Token: 0x06020C59 RID: 134233 RVA: 0x00B5BFDF File Offset: 0x00B5A1DF
		public uint ParentTypeDescriptorId
		{
			get
			{
				return this.parentTypeDescriptorId;
			}
			set
			{
				this.parentTypeDescriptorId = value;
			}
		}

		// Token: 0x1700A703 RID: 42755
		// (get) Token: 0x06020C5A RID: 134234 RVA: 0x00B5BFE8 File Offset: 0x00B5A1E8
		// (set) Token: 0x06020C5B RID: 134235 RVA: 0x00B5BFF0 File Offset: 0x00B5A1F0
		public uint IdentifierId
		{
			get
			{
				return this.identifierId;
			}
			set
			{
				this.identifierId = value;
			}
		}

		// Token: 0x1700A704 RID: 42756
		// (get) Token: 0x06020C5C RID: 134236 RVA: 0x00B5BFF9 File Offset: 0x00B5A1F9
		// (set) Token: 0x06020C5D RID: 134237 RVA: 0x00B5C001 File Offset: 0x00B5A201
		public string AssociationReferenceName
		{
			get
			{
				return this.associationReferenceName;
			}
			set
			{
				this.associationReferenceName = value;
			}
		}

		// Token: 0x1700A705 RID: 42757
		// (get) Token: 0x06020C5E RID: 134238 RVA: 0x00B5C00A File Offset: 0x00B5A20A
		// (set) Token: 0x06020C5F RID: 134239 RVA: 0x00B5C012 File Offset: 0x00B5A212
		public string AssociationReferenceEntityName
		{
			get
			{
				return this.associationReferenceEntityName;
			}
			set
			{
				this.associationReferenceEntityName = value;
			}
		}

		// Token: 0x1700A706 RID: 42758
		// (get) Token: 0x06020C60 RID: 134240 RVA: 0x00B5C01B File Offset: 0x00B5A21B
		// (set) Token: 0x06020C61 RID: 134241 RVA: 0x00B5C023 File Offset: 0x00B5A223
		public string AssociationReferenceEntityNamespace
		{
			get
			{
				return this.associationReferenceEntityNamespace;
			}
			set
			{
				this.associationReferenceEntityNamespace = value;
			}
		}

		// Token: 0x1700A707 RID: 42759
		// (get) Token: 0x06020C62 RID: 134242 RVA: 0x00B5C02C File Offset: 0x00B5A22C
		// (set) Token: 0x06020C63 RID: 134243 RVA: 0x00B5C034 File Offset: 0x00B5A234
		public string IdentifierReferenceName
		{
			get
			{
				return this.identifierReferenceName;
			}
			set
			{
				this.identifierReferenceName = value;
			}
		}

		// Token: 0x1700A708 RID: 42760
		// (get) Token: 0x06020C64 RID: 134244 RVA: 0x00B5C03D File Offset: 0x00B5A23D
		// (set) Token: 0x06020C65 RID: 134245 RVA: 0x00B5C045 File Offset: 0x00B5A245
		public string IdentifierReferenceEntityName
		{
			get
			{
				return this.identifierReferenceEntityName;
			}
			set
			{
				this.identifierReferenceEntityName = value;
			}
		}

		// Token: 0x1700A709 RID: 42761
		// (get) Token: 0x06020C66 RID: 134246 RVA: 0x00B5C04E File Offset: 0x00B5A24E
		// (set) Token: 0x06020C67 RID: 134247 RVA: 0x00B5C056 File Offset: 0x00B5A256
		public string IdentifierReferenceEntityNamespace
		{
			get
			{
				return this.identifierReferenceEntityNamespace;
			}
			set
			{
				this.identifierReferenceEntityNamespace = value;
			}
		}

		// Token: 0x1700A70A RID: 42762
		// (get) Token: 0x06020C68 RID: 134248 RVA: 0x00B5C05F File Offset: 0x00B5A25F
		// (set) Token: 0x06020C69 RID: 134249 RVA: 0x00B5C067 File Offset: 0x00B5A267
		public string SerializedRules
		{
			get
			{
				return this.serializedRules;
			}
			set
			{
				this.serializedRules = value;
			}
		}

		// Token: 0x1700A70B RID: 42763
		// (get) Token: 0x06020C6A RID: 134250 RVA: 0x00B5C070 File Offset: 0x00B5A270
		// (set) Token: 0x06020C6B RID: 134251 RVA: 0x00B5C078 File Offset: 0x00B5A278
		public bool ChildrenContainRules
		{
			get
			{
				return this.childrenContainRules;
			}
			set
			{
				this.childrenContainRules = value;
			}
		}

		// Token: 0x1700A70C RID: 42764
		// (get) Token: 0x06020C6C RID: 134252 RVA: 0x00B5C081 File Offset: 0x00B5A281
		internal override MetadataObjectAccessor Accessor
		{
			get
			{
				return TypeDescriptorAccessor.Value;
			}
		}

		// Token: 0x06020C6D RID: 134253 RVA: 0x00B5C088 File Offset: 0x00B5A288
		internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
		{
			return type == MetadataObjectConstants.MetadataObjectType.TypeDescriptor;
		}

		// Token: 0x06020C6E RID: 134254 RVA: 0x00B5C090 File Offset: 0x00B5A290
		internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
		{
			TypeDescriptorStruct typeDescriptorStruct = (TypeDescriptorStruct)TypeDescriptorAccessor.Value.GetMetadataObjectById(base.Id, base.PartitionId, dbSessionWrapper);
			this.parameterId = typeDescriptorStruct.parameterId;
		}

		// Token: 0x0401AAB3 RID: 109235
		[DataMember]
		private bool containsIdentifier;

		// Token: 0x0401AAB4 RID: 109236
		[DataMember]
		private bool containsFilterDescriptor;

		// Token: 0x0401AAB5 RID: 109237
		[DataMember]
		private bool containsReadOnly;

		// Token: 0x0401AAB6 RID: 109238
		[DataMember]
		private bool childrenContainRules;

		// Token: 0x0401AAB7 RID: 109239
		[DataMember]
		private string lobName;

		// Token: 0x0401AAB8 RID: 109240
		[DataMember]
		private string typeName;

		// Token: 0x0401AAB9 RID: 109241
		[DataMember]
		private TypeDescriptorFlags flags;

		// Token: 0x0401AABA RID: 109242
		[DataMember]
		private string serializedRules;

		// Token: 0x0401AABB RID: 109243
		[DataMember]
		private uint associationId;

		// Token: 0x0401AABC RID: 109244
		[DataMember]
		private uint filterDescriptorId;

		// Token: 0x0401AABD RID: 109245
		[DataMember]
		private uint parameterId;

		// Token: 0x0401AABE RID: 109246
		[DataMember]
		private uint parentTypeDescriptorId;

		// Token: 0x0401AABF RID: 109247
		[DataMember]
		private uint identifierId;

		// Token: 0x0401AAC0 RID: 109248
		[DataMember]
		private string associationReferenceName;

		// Token: 0x0401AAC1 RID: 109249
		[DataMember]
		private string associationReferenceEntityName;

		// Token: 0x0401AAC2 RID: 109250
		[DataMember]
		private string associationReferenceEntityNamespace;

		// Token: 0x0401AAC3 RID: 109251
		[DataMember]
		private string identifierReferenceName;

		// Token: 0x0401AAC4 RID: 109252
		[DataMember]
		private string identifierReferenceEntityName;

		// Token: 0x0401AAC5 RID: 109253
		[DataMember]
		private string identifierReferenceEntityNamespace;
	}
}
