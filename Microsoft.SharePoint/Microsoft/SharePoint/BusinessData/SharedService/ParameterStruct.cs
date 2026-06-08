using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003751 RID: 14161
	[DataContract(Name = "ParameterStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ParameterStruct : MetadataObjectStruct
	{
		// Token: 0x06020C1D RID: 134173 RVA: 0x00B5B9B2 File Offset: 0x00B59BB2
		internal ParameterStruct()
		{
			this.Direction = DirectionType.In;
		}

		// Token: 0x06020C1E RID: 134174 RVA: 0x00B5B9C4 File Offset: 0x00B59BC4
		public ParameterStruct(Parameter parameter)
			: base(parameter)
		{
			if (parameter == null)
			{
				throw new ArgumentNullException("parameter");
			}
			this.OrdinalNumber = parameter.OrdinalNumber;
			this.Direction = parameter.Direction;
			this.MethodId = parameter.Method.Id;
			Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor rootTypeDescriptor = parameter.RootTypeDescriptor;
			if (rootTypeDescriptor != null)
			{
				this.RootTypeDescriptorId = rootTypeDescriptor.Id;
				return;
			}
			this.RootTypeDescriptorId = 0U;
		}

		// Token: 0x06020C1F RID: 134175 RVA: 0x00B5BA2D File Offset: 0x00B59C2D
		public ParameterStruct(uint id, string name, bool isCached, int version, byte ordinalNumber, DirectionType direction, uint methodId, uint rootTypeDescriptorId, Guid partitionId)
			: base(id, name, isCached, version, partitionId)
		{
			this.OrdinalNumber = ordinalNumber;
			this.Direction = direction;
			this.MethodId = methodId;
			this.RootTypeDescriptorId = rootTypeDescriptorId;
		}

		// Token: 0x1700A6EA RID: 42730
		// (get) Token: 0x06020C20 RID: 134176 RVA: 0x00B5BA5C File Offset: 0x00B59C5C
		// (set) Token: 0x06020C21 RID: 134177 RVA: 0x00B5BA64 File Offset: 0x00B59C64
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

		// Token: 0x1700A6EB RID: 42731
		// (get) Token: 0x06020C22 RID: 134178 RVA: 0x00B5BA6D File Offset: 0x00B59C6D
		// (set) Token: 0x06020C23 RID: 134179 RVA: 0x00B5BA75 File Offset: 0x00B59C75
		public DirectionType Direction
		{
			get
			{
				return this.direction;
			}
			set
			{
				this.direction = value;
			}
		}

		// Token: 0x1700A6EC RID: 42732
		// (get) Token: 0x06020C24 RID: 134180 RVA: 0x00B5BA7E File Offset: 0x00B59C7E
		// (set) Token: 0x06020C25 RID: 134181 RVA: 0x00B5BA86 File Offset: 0x00B59C86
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

		// Token: 0x1700A6ED RID: 42733
		// (get) Token: 0x06020C26 RID: 134182 RVA: 0x00B5BA8F File Offset: 0x00B59C8F
		// (set) Token: 0x06020C27 RID: 134183 RVA: 0x00B5BA97 File Offset: 0x00B59C97
		public uint RootTypeDescriptorId
		{
			get
			{
				return this.rootTypeDescriptorId;
			}
			set
			{
				this.rootTypeDescriptorId = value;
			}
		}

		// Token: 0x1700A6EE RID: 42734
		// (get) Token: 0x06020C28 RID: 134184 RVA: 0x00B5BAA0 File Offset: 0x00B59CA0
		internal override MetadataObjectAccessor Accessor
		{
			get
			{
				return ParameterAccessor.Value;
			}
		}

		// Token: 0x06020C29 RID: 134185 RVA: 0x00B5BAA7 File Offset: 0x00B59CA7
		internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
		{
			return type == MetadataObjectConstants.MetadataObjectType.Parameter;
		}

		// Token: 0x06020C2A RID: 134186 RVA: 0x00B5BAB0 File Offset: 0x00B59CB0
		internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
		{
			ParameterStruct parameterStruct = (ParameterStruct)ParameterAccessor.Value.GetMetadataObjectById(base.Id, base.PartitionId, dbSessionWrapper);
			this.methodId = parameterStruct.methodId;
		}

		// Token: 0x0401AAA5 RID: 109221
		[DataMember]
		private byte ordinalNumber;

		// Token: 0x0401AAA6 RID: 109222
		[DataMember]
		private DirectionType direction;

		// Token: 0x0401AAA7 RID: 109223
		[DataMember]
		private uint methodId;

		// Token: 0x0401AAA8 RID: 109224
		[DataMember]
		private uint rootTypeDescriptorId;
	}
}
