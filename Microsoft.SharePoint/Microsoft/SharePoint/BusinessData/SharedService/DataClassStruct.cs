using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003743 RID: 14147
	[KnownType(typeof(EntityStruct))]
	[DataContract(Name = "DataClassStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class DataClassStruct : MetadataObjectStruct
	{
		// Token: 0x06020BA6 RID: 134054 RVA: 0x00B5AC4A File Offset: 0x00B58E4A
		internal DataClassStruct()
		{
		}

		// Token: 0x06020BA7 RID: 134055 RVA: 0x00B5AC54 File Offset: 0x00B58E54
		public DataClassStruct(Entity dataClass)
			: base(dataClass)
		{
			if (dataClass == null)
			{
				throw new ArgumentNullException("dataClass");
			}
			this.Version = dataClass.Version;
			this.Namespace = dataClass.Namespace;
			this.LobSystemId = dataClass.LobSystemId;
			this.Active = dataClass.Active;
		}

		// Token: 0x06020BA8 RID: 134056 RVA: 0x00B5ACA6 File Offset: 0x00B58EA6
		public DataClassStruct(uint id, string name, bool isCached, int objectVersion, Guid partitionId, string nameSpace, Version version, bool active, uint lobSystemId, uint modelId)
			: base(id, name, isCached, objectVersion, partitionId)
		{
			this.Namespace = nameSpace;
			this.Version = version;
			this.LobSystemId = lobSystemId;
			this.ModelId = modelId;
			this.Active = active;
		}

		// Token: 0x1700A6C5 RID: 42693
		// (get) Token: 0x06020BA9 RID: 134057 RVA: 0x00B5ACDD File Offset: 0x00B58EDD
		// (set) Token: 0x06020BAA RID: 134058 RVA: 0x00B5ACE5 File Offset: 0x00B58EE5
		public string Namespace
		{
			get
			{
				return this.@namespace;
			}
			set
			{
				this.@namespace = value;
			}
		}

		// Token: 0x1700A6C6 RID: 42694
		// (get) Token: 0x06020BAB RID: 134059 RVA: 0x00B5ACEE File Offset: 0x00B58EEE
		// (set) Token: 0x06020BAC RID: 134060 RVA: 0x00B5ACF6 File Offset: 0x00B58EF6
		public Version Version
		{
			get
			{
				return this.version;
			}
			set
			{
				this.version = value;
			}
		}

		// Token: 0x1700A6C7 RID: 42695
		// (get) Token: 0x06020BAD RID: 134061 RVA: 0x00B5ACFF File Offset: 0x00B58EFF
		// (set) Token: 0x06020BAE RID: 134062 RVA: 0x00B5AD07 File Offset: 0x00B58F07
		public uint LobSystemId
		{
			get
			{
				return this.lobSystemId;
			}
			set
			{
				this.lobSystemId = value;
			}
		}

		// Token: 0x1700A6C8 RID: 42696
		// (get) Token: 0x06020BAF RID: 134063 RVA: 0x00B5AD10 File Offset: 0x00B58F10
		// (set) Token: 0x06020BB0 RID: 134064 RVA: 0x00B5AD18 File Offset: 0x00B58F18
		public uint ModelId
		{
			get
			{
				return this.modelId;
			}
			set
			{
				this.modelId = value;
			}
		}

		// Token: 0x1700A6C9 RID: 42697
		// (get) Token: 0x06020BB1 RID: 134065 RVA: 0x00B5AD21 File Offset: 0x00B58F21
		// (set) Token: 0x06020BB2 RID: 134066 RVA: 0x00B5AD29 File Offset: 0x00B58F29
		public bool Active
		{
			get
			{
				return this.active;
			}
			set
			{
				this.active = value;
			}
		}

		// Token: 0x1700A6CA RID: 42698
		// (get) Token: 0x06020BB3 RID: 134067 RVA: 0x00B5AD34 File Offset: 0x00B58F34
		internal override string DefaultDisplayName
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[] { this.Namespace, base.Name });
			}
		}

		// Token: 0x1700A6CB RID: 42699
		// (get) Token: 0x06020BB4 RID: 134068 RVA: 0x00B5AD6A File Offset: 0x00B58F6A
		internal override MetadataObjectAccessor Accessor
		{
			get
			{
				return DataClassAccessor.Value;
			}
		}

		// Token: 0x06020BB5 RID: 134069 RVA: 0x00B5AD71 File Offset: 0x00B58F71
		internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
		{
			return type == MetadataObjectConstants.MetadataObjectType.DataClass;
		}

		// Token: 0x06020BB6 RID: 134070 RVA: 0x00B5AD78 File Offset: 0x00B58F78
		internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
		{
			DataClassStruct dataClassStruct = (DataClassStruct)DataClassAccessor.Value.GetMetadataObjectById(base.Id, base.PartitionId, dbSessionWrapper);
			this.lobSystemId = dataClassStruct.lobSystemId;
			this.modelId = dataClassStruct.modelId;
		}

		// Token: 0x0401AA82 RID: 109186
		[DataMember]
		private string @namespace;

		// Token: 0x0401AA83 RID: 109187
		[DataMember]
		private Version version;

		// Token: 0x0401AA84 RID: 109188
		[DataMember]
		private bool active;

		// Token: 0x0401AA85 RID: 109189
		[DataMember]
		private uint lobSystemId;

		// Token: 0x0401AA86 RID: 109190
		[DataMember]
		private uint modelId;
	}
}
