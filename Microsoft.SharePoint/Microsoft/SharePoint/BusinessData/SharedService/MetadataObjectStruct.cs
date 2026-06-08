using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003736 RID: 14134
	[KnownType(typeof(AssociationGroupStruct))]
	[KnownType(typeof(LobSystemStruct))]
	[KnownType(typeof(MethodInstanceStruct))]
	[KnownType(typeof(MethodStruct))]
	[KnownType(typeof(ModelStruct))]
	[KnownType(typeof(ParameterStruct))]
	[KnownType(typeof(TypeDescriptorStruct))]
	[DataContract(Name = "MetadataObjectStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[KnownType(typeof(ActionStruct))]
	[KnownType(typeof(AdministrationMetadataCatalogStruct))]
	[KnownType(typeof(AssociationStruct))]
	[KnownType(typeof(ActionParameterStruct))]
	[KnownType(typeof(DataClassStruct))]
	[KnownType(typeof(FilterDescriptorStruct))]
	[KnownType(typeof(IdentifierStruct))]
	[KnownType(typeof(LobSystemInstanceStruct))]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class MetadataObjectStruct : IParseContextMetadataObject
	{
		// Token: 0x06020ADD RID: 133853 RVA: 0x00B5945E File Offset: 0x00B5765E
		internal MetadataObjectStruct()
		{
		}

		// Token: 0x06020ADE RID: 133854 RVA: 0x00B59468 File Offset: 0x00B57668
		protected MetadataObjectStruct(MetadataObject metadataObject)
		{
			if (metadataObject == null)
			{
				throw new ArgumentNullException("metadataObject");
			}
			this.Id = metadataObject.Id;
			this.Name = metadataObject.Name;
			this.IsCached = metadataObject.IsCached;
			this.ObjectVersion = metadataObject.ObjectVersion;
			this.PartitionId = metadataObject.MetadataCatalog.PartitionId;
		}

		// Token: 0x06020ADF RID: 133855 RVA: 0x00B594CA File Offset: 0x00B576CA
		protected MetadataObjectStruct(uint id, string name, bool isCached, int version, Guid partitionId)
		{
			this.Id = id;
			this.Name = name;
			this.IsCached = isCached;
			this.ObjectVersion = version;
			this.PartitionId = partitionId;
		}

		// Token: 0x1700A670 RID: 42608
		// (get) Token: 0x06020AE0 RID: 133856 RVA: 0x00B594F7 File Offset: 0x00B576F7
		// (set) Token: 0x06020AE1 RID: 133857 RVA: 0x00B594FF File Offset: 0x00B576FF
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

		// Token: 0x1700A671 RID: 42609
		// (get) Token: 0x06020AE2 RID: 133858 RVA: 0x00B59508 File Offset: 0x00B57708
		// (set) Token: 0x06020AE3 RID: 133859 RVA: 0x00B59510 File Offset: 0x00B57710
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x1700A672 RID: 42610
		// (get) Token: 0x06020AE4 RID: 133860 RVA: 0x00B59519 File Offset: 0x00B57719
		// (set) Token: 0x06020AE5 RID: 133861 RVA: 0x00B59521 File Offset: 0x00B57721
		public bool IsCached
		{
			get
			{
				return this.isCached;
			}
			set
			{
				this.isCached = value;
			}
		}

		// Token: 0x1700A673 RID: 42611
		// (get) Token: 0x06020AE6 RID: 133862 RVA: 0x00B5952A File Offset: 0x00B5772A
		// (set) Token: 0x06020AE7 RID: 133863 RVA: 0x00B59532 File Offset: 0x00B57732
		public int ObjectVersion
		{
			get
			{
				return this.objectVersion;
			}
			set
			{
				this.objectVersion = value;
			}
		}

		// Token: 0x1700A674 RID: 42612
		// (get) Token: 0x06020AE8 RID: 133864 RVA: 0x00B5953B File Offset: 0x00B5773B
		// (set) Token: 0x06020AE9 RID: 133865 RVA: 0x00B59543 File Offset: 0x00B57743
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

		// Token: 0x1700A675 RID: 42613
		// (get) Token: 0x06020AEA RID: 133866 RVA: 0x00B5954C File Offset: 0x00B5774C
		internal virtual string DefaultDisplayName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x06020AEB RID: 133867 RVA: 0x00B59554 File Offset: 0x00B57754
		internal void ResolveParent(DbSessionWrapper dbSessionWrapper)
		{
			if (!this.parentResolved)
			{
				MetadataObjectConstants.MetadataObjectType verifiedType = MetadataObjectAccessor.GetVerifiedType(this.id, dbSessionWrapper);
				if (!this.TypeMatches(verifiedType))
				{
					throw new InvalidOperationException();
				}
				this.ResolveParentInternal(dbSessionWrapper);
			}
		}

		// Token: 0x06020AEC RID: 133868
		internal abstract void ResolveParentInternal(DbSessionWrapper dbSessionWrapper);

		// Token: 0x06020AED RID: 133869
		internal abstract bool TypeMatches(MetadataObjectConstants.MetadataObjectType type);

		// Token: 0x06020AEE RID: 133870 RVA: 0x00B5958C File Offset: 0x00B5778C
		internal void AssertParentCorrect()
		{
			this.parentResolved = true;
		}

		// Token: 0x1700A676 RID: 42614
		// (get) Token: 0x06020AEF RID: 133871
		internal abstract MetadataObjectAccessor Accessor { get; }

		// Token: 0x1700A677 RID: 42615
		// (get) Token: 0x06020AF0 RID: 133872 RVA: 0x00B59595 File Offset: 0x00B57795
		uint IParseContextMetadataObject.InternalId
		{
			get
			{
				return this.Id;
			}
		}

		// Token: 0x1700A678 RID: 42616
		// (get) Token: 0x06020AF1 RID: 133873 RVA: 0x00B5959D File Offset: 0x00B5779D
		string IParseContextMetadataObject.Name
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x0401AA32 RID: 109106
		private bool parentResolved;

		// Token: 0x0401AA33 RID: 109107
		[DataMember]
		private uint id;

		// Token: 0x0401AA34 RID: 109108
		[DataMember]
		private string name;

		// Token: 0x0401AA35 RID: 109109
		[DataMember]
		private bool isCached;

		// Token: 0x0401AA36 RID: 109110
		[DataMember]
		private int objectVersion;

		// Token: 0x0401AA37 RID: 109111
		[DataMember]
		private Guid partitionId;
	}
}
