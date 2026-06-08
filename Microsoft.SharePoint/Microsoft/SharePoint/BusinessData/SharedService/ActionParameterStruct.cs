using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003738 RID: 14136
	[DataContract(Name = "ActionParameterStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ActionParameterStruct : MetadataObjectStruct
	{
		// Token: 0x06020B02 RID: 133890 RVA: 0x00B596E2 File Offset: 0x00B578E2
		internal ActionParameterStruct()
		{
		}

		// Token: 0x06020B03 RID: 133891 RVA: 0x00B596EA File Offset: 0x00B578EA
		public ActionParameterStruct(ActionParameter actionParameter)
			: base(actionParameter)
		{
			if (actionParameter == null)
			{
				throw new ArgumentNullException("actionParameter");
			}
			this.Index = actionParameter.Index;
			this.ActionId = actionParameter.Action.Id;
		}

		// Token: 0x06020B04 RID: 133892 RVA: 0x00B5971E File Offset: 0x00B5791E
		public ActionParameterStruct(uint id, string name, bool isCached, int version, Guid partitionId, byte index, uint actionId)
			: base(id, name, isCached, version, partitionId)
		{
			this.Index = index;
			this.ActionId = actionId;
		}

		// Token: 0x1700A67F RID: 42623
		// (get) Token: 0x06020B05 RID: 133893 RVA: 0x00B5973D File Offset: 0x00B5793D
		// (set) Token: 0x06020B06 RID: 133894 RVA: 0x00B59745 File Offset: 0x00B57945
		public byte Index
		{
			get
			{
				return this.index;
			}
			set
			{
				this.index = value;
			}
		}

		// Token: 0x1700A680 RID: 42624
		// (get) Token: 0x06020B07 RID: 133895 RVA: 0x00B5974E File Offset: 0x00B5794E
		// (set) Token: 0x06020B08 RID: 133896 RVA: 0x00B59756 File Offset: 0x00B57956
		public uint ActionId
		{
			get
			{
				return this.actionId;
			}
			set
			{
				this.actionId = value;
			}
		}

		// Token: 0x1700A681 RID: 42625
		// (get) Token: 0x06020B09 RID: 133897 RVA: 0x00B5975F File Offset: 0x00B5795F
		internal override MetadataObjectAccessor Accessor
		{
			get
			{
				return ActionParameterAccessor.Value;
			}
		}

		// Token: 0x06020B0A RID: 133898 RVA: 0x00B59766 File Offset: 0x00B57966
		internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
		{
			return type == MetadataObjectConstants.MetadataObjectType.ActionParameter;
		}

		// Token: 0x06020B0B RID: 133899 RVA: 0x00B5976C File Offset: 0x00B5796C
		internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
		{
			ActionParameterStruct actionParameterStruct = (ActionParameterStruct)ActionParameterAccessor.Value.GetMetadataObjectById(base.Id, base.PartitionId, dbSessionWrapper);
			this.actionId = actionParameterStruct.actionId;
		}

		// Token: 0x0401AA3D RID: 109117
		[DataMember]
		private byte index;

		// Token: 0x0401AA3E RID: 109118
		[DataMember]
		private uint actionId;
	}
}
