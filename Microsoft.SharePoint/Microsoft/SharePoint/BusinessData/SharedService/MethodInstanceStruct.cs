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
	// Token: 0x0200373C RID: 14140
	[KnownType(typeof(AssociationStruct))]
	[DataContract(Name = "MethodInstanceStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class MethodInstanceStruct : MetadataObjectStruct, IParseContextMethodInstance, IParseContextMetadataObject
	{
		// Token: 0x06020B45 RID: 133957 RVA: 0x00B59FBC File Offset: 0x00B581BC
		internal MethodInstanceStruct()
		{
			this.MethodInstanceType = MethodInstanceType.Finder;
		}

		// Token: 0x06020B46 RID: 133958 RVA: 0x00B59FCC File Offset: 0x00B581CC
		public MethodInstanceStruct(MethodInstance mi)
			: base(mi)
		{
			if (mi == null)
			{
				throw new ArgumentNullException("mi");
			}
			this.MethodInstanceType = mi.MethodInstanceType;
			this.IsDefault = mi.IsDefault;
			this.MethodId = mi.MethodId;
			if (mi.HasReturnTypeDescriptor)
			{
				this.ReturnTypeDescriptorId = mi.ReturnTypeDescriptor.Id;
			}
		}

		// Token: 0x06020B47 RID: 133959 RVA: 0x00B5A02B File Offset: 0x00B5822B
		public MethodInstanceStruct(uint id, string name, bool isCached, int version, MethodInstanceType methodInstanceType, bool isDefault, uint methodId, uint returnTypeDescriptorId, Guid partitionId)
			: base(id, name, isCached, version, partitionId)
		{
			this.MethodInstanceType = methodInstanceType;
			this.IsDefault = isDefault;
			this.MethodId = methodId;
			this.ReturnTypeDescriptorId = returnTypeDescriptorId;
		}

		// Token: 0x1700A69F RID: 42655
		// (get) Token: 0x06020B48 RID: 133960 RVA: 0x00B5A05A File Offset: 0x00B5825A
		// (set) Token: 0x06020B49 RID: 133961 RVA: 0x00B5A062 File Offset: 0x00B58262
		public MethodInstanceType MethodInstanceType
		{
			get
			{
				return this.methodInstanceType;
			}
			set
			{
				this.methodInstanceType = value;
			}
		}

		// Token: 0x1700A6A0 RID: 42656
		// (get) Token: 0x06020B4A RID: 133962 RVA: 0x00B5A06B File Offset: 0x00B5826B
		// (set) Token: 0x06020B4B RID: 133963 RVA: 0x00B5A073 File Offset: 0x00B58273
		public bool IsDefault
		{
			get
			{
				return this.isDefault;
			}
			set
			{
				this.isDefault = value;
			}
		}

		// Token: 0x1700A6A1 RID: 42657
		// (get) Token: 0x06020B4C RID: 133964 RVA: 0x00B5A07C File Offset: 0x00B5827C
		// (set) Token: 0x06020B4D RID: 133965 RVA: 0x00B5A084 File Offset: 0x00B58284
		public uint MethodId
		{
			get
			{
				return this.methodId;
			}
			set
			{
				this.methodId = value;
			}
		}

		// Token: 0x1700A6A2 RID: 42658
		// (get) Token: 0x06020B4E RID: 133966 RVA: 0x00B5A08D File Offset: 0x00B5828D
		// (set) Token: 0x06020B4F RID: 133967 RVA: 0x00B5A095 File Offset: 0x00B58295
		public uint ReturnTypeDescriptorId
		{
			get
			{
				return this.returnTypeDescriptorId;
			}
			set
			{
				this.returnTypeDescriptorId = value;
			}
		}

		// Token: 0x1700A6A3 RID: 42659
		// (get) Token: 0x06020B50 RID: 133968 RVA: 0x00B5A09E File Offset: 0x00B5829E
		internal override MetadataObjectAccessor Accessor
		{
			get
			{
				return MethodInstanceAccessor.Value;
			}
		}

		// Token: 0x06020B51 RID: 133969 RVA: 0x00B5A0A5 File Offset: 0x00B582A5
		internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
		{
			return type == MetadataObjectConstants.MetadataObjectType.MethodInstance;
		}

		// Token: 0x06020B52 RID: 133970 RVA: 0x00B5A0AC File Offset: 0x00B582AC
		internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
		{
			MethodInstanceStruct methodInstanceStruct = (MethodInstanceStruct)MethodInstanceAccessor.Value.GetMetadataObjectById(base.Id, base.PartitionId, dbSessionWrapper);
			this.methodId = methodInstanceStruct.methodId;
		}

		// Token: 0x0401AA5B RID: 109147
		[DataMember]
		private MethodInstanceType methodInstanceType;

		// Token: 0x0401AA5C RID: 109148
		[DataMember]
		private bool isDefault;

		// Token: 0x0401AA5D RID: 109149
		[DataMember]
		private uint methodId;

		// Token: 0x0401AA5E RID: 109150
		[DataMember]
		private uint returnTypeDescriptorId;
	}
}
