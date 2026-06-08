using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003749 RID: 14153
	[DataContract(Name = "LobSystemInstanceStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class LobSystemInstanceStruct : MetadataObjectStruct
	{
		// Token: 0x06020BE9 RID: 134121 RVA: 0x00B5B128 File Offset: 0x00B59328
		internal LobSystemInstanceStruct()
		{
		}

		// Token: 0x06020BEA RID: 134122 RVA: 0x00B5B130 File Offset: 0x00B59330
		public LobSystemInstanceStruct(LobSystemInstance lsi)
			: base(lsi)
		{
			if (lsi == null)
			{
				throw new ArgumentNullException("lsi");
			}
			this.LobSystemId = lsi.LobSystemId;
		}

		// Token: 0x06020BEB RID: 134123 RVA: 0x00B5B153 File Offset: 0x00B59353
		public LobSystemInstanceStruct(uint id, string name, bool isCached, int version, uint lobSystemId, Guid partitionId)
			: base(id, name, isCached, version, partitionId)
		{
			this.LobSystemId = lobSystemId;
		}

		// Token: 0x1700A6DD RID: 42717
		// (get) Token: 0x06020BEC RID: 134124 RVA: 0x00B5B16A File Offset: 0x00B5936A
		// (set) Token: 0x06020BED RID: 134125 RVA: 0x00B5B172 File Offset: 0x00B59372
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

		// Token: 0x1700A6DE RID: 42718
		// (get) Token: 0x06020BEE RID: 134126 RVA: 0x00B5B17B File Offset: 0x00B5937B
		internal override MetadataObjectAccessor Accessor
		{
			get
			{
				return LobSystemInstanceAccessor.Value;
			}
		}

		// Token: 0x06020BEF RID: 134127 RVA: 0x00B5B182 File Offset: 0x00B59382
		internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
		{
			return type == MetadataObjectConstants.MetadataObjectType.LobSystemInstance;
		}

		// Token: 0x06020BF0 RID: 134128 RVA: 0x00B5B18C File Offset: 0x00B5938C
		internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
		{
			LobSystemInstanceStruct lobSystemInstanceStruct = (LobSystemInstanceStruct)LobSystemInstanceAccessor.Value.GetMetadataObjectById(base.Id, base.PartitionId, dbSessionWrapper);
			this.lobSystemId = lobSystemInstanceStruct.lobSystemId;
		}

		// Token: 0x0401AA94 RID: 109204
		[DataMember]
		private uint lobSystemId;
	}
}
