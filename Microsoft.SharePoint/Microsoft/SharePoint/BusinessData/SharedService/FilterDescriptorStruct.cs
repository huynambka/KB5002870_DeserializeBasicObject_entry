using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003746 RID: 14150
	[DataContract(Name = "FilterDescriptorStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class FilterDescriptorStruct : MetadataObjectStruct
	{
		// Token: 0x06020BC9 RID: 134089 RVA: 0x00B5AEDE File Offset: 0x00B590DE
		internal FilterDescriptorStruct()
		{
		}

		// Token: 0x06020BCA RID: 134090 RVA: 0x00B5AEE6 File Offset: 0x00B590E6
		public FilterDescriptorStruct(FilterDescriptor filterDescriptor)
			: base(filterDescriptor)
		{
			if (filterDescriptor == null)
			{
				throw new ArgumentNullException("filterDescriptor");
			}
			this.FilterType = filterDescriptor.Type;
			this.FilterField = filterDescriptor.FilterField;
			this.MethodId = filterDescriptor.Method.Id;
		}

		// Token: 0x06020BCB RID: 134091 RVA: 0x00B5AF26 File Offset: 0x00B59126
		public FilterDescriptorStruct(uint id, string name, bool isCached, int version, string filterField, FilterType filterType, uint methodId, Guid partitionId)
			: base(id, name, isCached, version, partitionId)
		{
			this.FilterType = filterType;
			this.FilterField = filterField;
			this.MethodId = methodId;
		}

		// Token: 0x1700A6D3 RID: 42707
		// (get) Token: 0x06020BCC RID: 134092 RVA: 0x00B5AF4D File Offset: 0x00B5914D
		// (set) Token: 0x06020BCD RID: 134093 RVA: 0x00B5AF55 File Offset: 0x00B59155
		public string FilterField
		{
			get
			{
				return this.filterField;
			}
			set
			{
				this.filterField = value;
			}
		}

		// Token: 0x1700A6D4 RID: 42708
		// (get) Token: 0x06020BCE RID: 134094 RVA: 0x00B5AF5E File Offset: 0x00B5915E
		// (set) Token: 0x06020BCF RID: 134095 RVA: 0x00B5AF66 File Offset: 0x00B59166
		public FilterType FilterType
		{
			get
			{
				return this.filterType;
			}
			set
			{
				this.filterType = value;
			}
		}

		// Token: 0x1700A6D5 RID: 42709
		// (get) Token: 0x06020BD0 RID: 134096 RVA: 0x00B5AF6F File Offset: 0x00B5916F
		// (set) Token: 0x06020BD1 RID: 134097 RVA: 0x00B5AF77 File Offset: 0x00B59177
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

		// Token: 0x1700A6D6 RID: 42710
		// (get) Token: 0x06020BD2 RID: 134098 RVA: 0x00B5AF80 File Offset: 0x00B59180
		internal override MetadataObjectAccessor Accessor
		{
			get
			{
				return FilterDescriptorAccessor.Value;
			}
		}

		// Token: 0x06020BD3 RID: 134099 RVA: 0x00B5AF87 File Offset: 0x00B59187
		internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
		{
			return type == MetadataObjectConstants.MetadataObjectType.FilterDescriptor;
		}

		// Token: 0x06020BD4 RID: 134100 RVA: 0x00B5AF90 File Offset: 0x00B59190
		internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
		{
			FilterDescriptorStruct filterDescriptorStruct = (FilterDescriptorStruct)FilterDescriptorAccessor.Value.GetMetadataObjectById(base.Id, base.PartitionId, dbSessionWrapper);
			this.methodId = filterDescriptorStruct.methodId;
		}

		// Token: 0x0401AA8D RID: 109197
		[DataMember]
		private string filterField;

		// Token: 0x0401AA8E RID: 109198
		[DataMember]
		private FilterType filterType;

		// Token: 0x0401AA8F RID: 109199
		[DataMember]
		private uint methodId;
	}
}
