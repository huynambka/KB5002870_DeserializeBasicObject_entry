using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x0200374F RID: 14159
	[DataContract(Name = "MethodStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class MethodStruct : MetadataObjectStruct
	{
		// Token: 0x06020C0B RID: 134155 RVA: 0x00B5B89B File Offset: 0x00B59A9B
		internal MethodStruct()
		{
		}

		// Token: 0x06020C0C RID: 134156 RVA: 0x00B5B8A3 File Offset: 0x00B59AA3
		public MethodStruct(Method method)
			: base(method)
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			this.IsStatic = method.IsStatic;
			this.LobName = method.LobName;
			this.EntityId = method.Entity.Id;
		}

		// Token: 0x06020C0D RID: 134157 RVA: 0x00B5B8E3 File Offset: 0x00B59AE3
		public MethodStruct(uint id, string name, bool isCached, int version, bool isStatic, string lobName, uint entityId, Guid partitionId)
			: base(id, name, isCached, version, partitionId)
		{
			this.IsStatic = isStatic;
			this.LobName = lobName;
			this.EntityId = entityId;
		}

		// Token: 0x1700A6E5 RID: 42725
		// (get) Token: 0x06020C0E RID: 134158 RVA: 0x00B5B90A File Offset: 0x00B59B0A
		// (set) Token: 0x06020C0F RID: 134159 RVA: 0x00B5B912 File Offset: 0x00B59B12
		public bool IsStatic
		{
			get
			{
				return this.isStatic;
			}
			set
			{
				this.isStatic = value;
			}
		}

		// Token: 0x1700A6E6 RID: 42726
		// (get) Token: 0x06020C10 RID: 134160 RVA: 0x00B5B91B File Offset: 0x00B59B1B
		// (set) Token: 0x06020C11 RID: 134161 RVA: 0x00B5B923 File Offset: 0x00B59B23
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

		// Token: 0x1700A6E7 RID: 42727
		// (get) Token: 0x06020C12 RID: 134162 RVA: 0x00B5B92C File Offset: 0x00B59B2C
		// (set) Token: 0x06020C13 RID: 134163 RVA: 0x00B5B934 File Offset: 0x00B59B34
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

		// Token: 0x1700A6E8 RID: 42728
		// (get) Token: 0x06020C14 RID: 134164 RVA: 0x00B5B93D File Offset: 0x00B59B3D
		internal override MetadataObjectAccessor Accessor
		{
			get
			{
				return MethodAccessor.Value;
			}
		}

		// Token: 0x06020C15 RID: 134165 RVA: 0x00B5B944 File Offset: 0x00B59B44
		internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
		{
			return type == MetadataObjectConstants.MetadataObjectType.Method;
		}

		// Token: 0x06020C16 RID: 134166 RVA: 0x00B5B94C File Offset: 0x00B59B4C
		internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
		{
			MethodStruct methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(base.Id, base.PartitionId, dbSessionWrapper);
			this.entityId = methodStruct.entityId;
		}

		// Token: 0x0401AAA2 RID: 109218
		[DataMember]
		private bool isStatic;

		// Token: 0x0401AAA3 RID: 109219
		[DataMember]
		private string lobName;

		// Token: 0x0401AAA4 RID: 109220
		[DataMember]
		private uint entityId;
	}
}
