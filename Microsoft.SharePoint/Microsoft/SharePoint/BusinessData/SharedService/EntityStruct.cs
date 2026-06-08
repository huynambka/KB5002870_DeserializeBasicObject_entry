using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003745 RID: 14149
	[DataContract(Name = "EntityStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class EntityStruct : DataClassStruct
	{
		// Token: 0x06020BBF RID: 134079 RVA: 0x00B5AE25 File Offset: 0x00B59025
		internal EntityStruct()
		{
		}

		// Token: 0x06020BC0 RID: 134080 RVA: 0x00B5AE2D File Offset: 0x00B5902D
		public EntityStruct(Entity entity)
			: base(entity)
		{
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			this.EstimatedInstanceCount = entity.EstimatedInstanceCount;
			this.CacheUsage = entity.CacheUsage;
			this.Description = entity.Description;
		}

		// Token: 0x06020BC1 RID: 134081 RVA: 0x00B5AE68 File Offset: 0x00B59068
		public EntityStruct(uint id, string name, bool isCached, int objectVersion, Guid partitionId, string nameSpace, uint estimatedInstanceCount, CacheUsage cacheUsage, string description, Version version, bool active, uint lobSystemId, uint modelId)
			: base(id, name, isCached, objectVersion, partitionId, nameSpace, version, active, lobSystemId, modelId)
		{
			this.EstimatedInstanceCount = estimatedInstanceCount;
			this.CacheUsage = cacheUsage;
			this.Description = description;
		}

		// Token: 0x1700A6CF RID: 42703
		// (get) Token: 0x06020BC2 RID: 134082 RVA: 0x00B5AEA4 File Offset: 0x00B590A4
		// (set) Token: 0x06020BC3 RID: 134083 RVA: 0x00B5AEAC File Offset: 0x00B590AC
		public uint EstimatedInstanceCount
		{
			get
			{
				return this.estimatedInstanceCount;
			}
			set
			{
				this.estimatedInstanceCount = value;
			}
		}

		// Token: 0x1700A6D0 RID: 42704
		// (get) Token: 0x06020BC4 RID: 134084 RVA: 0x00B5AEB5 File Offset: 0x00B590B5
		// (set) Token: 0x06020BC5 RID: 134085 RVA: 0x00B5AEBD File Offset: 0x00B590BD
		public CacheUsage CacheUsage
		{
			get
			{
				return this.cacheUsage;
			}
			set
			{
				this.cacheUsage = value;
			}
		}

		// Token: 0x1700A6D1 RID: 42705
		// (get) Token: 0x06020BC6 RID: 134086 RVA: 0x00B5AEC6 File Offset: 0x00B590C6
		// (set) Token: 0x06020BC7 RID: 134087 RVA: 0x00B5AECE File Offset: 0x00B590CE
		public string Description
		{
			get
			{
				return this.description;
			}
			set
			{
				this.description = value;
			}
		}

		// Token: 0x1700A6D2 RID: 42706
		// (get) Token: 0x06020BC8 RID: 134088 RVA: 0x00B5AED7 File Offset: 0x00B590D7
		internal override MetadataObjectAccessor Accessor
		{
			get
			{
				return EntityAccessor.Value;
			}
		}

		// Token: 0x0401AA8A RID: 109194
		[DataMember]
		private uint estimatedInstanceCount;

		// Token: 0x0401AA8B RID: 109195
		[DataMember]
		private CacheUsage cacheUsage;

		// Token: 0x0401AA8C RID: 109196
		[DataMember]
		private string description;
	}
}
