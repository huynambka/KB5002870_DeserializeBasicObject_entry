using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003737 RID: 14135
	[DataContract(Name = "ActionStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ActionStruct : MetadataObjectStruct
	{
		// Token: 0x06020AF2 RID: 133874 RVA: 0x00B595A5 File Offset: 0x00B577A5
		internal ActionStruct()
		{
		}

		// Token: 0x06020AF3 RID: 133875 RVA: 0x00B595B0 File Offset: 0x00B577B0
		public ActionStruct(Microsoft.SharePoint.BusinessData.Administration.Action action)
			: base(action)
		{
			if (action == null)
			{
				throw new ArgumentNullException("action");
			}
			this.Position = action.Position;
			this.IsOpenedInNewWindow = action.IsOpenedInNewWindow;
			this.ImageUrl = action.ImageUrl;
			this.Url = action.Url;
			this.EntityId = action.Entity.Id;
		}

		// Token: 0x06020AF4 RID: 133876 RVA: 0x00B59613 File Offset: 0x00B57813
		public ActionStruct(uint id, string name, bool isCached, int version, Guid partitionId, byte position, bool isOpenedInNewWindow, string imageUrl, string url, uint entityId)
			: base(id, name, isCached, version, partitionId)
		{
			this.Position = position;
			this.IsOpenedInNewWindow = isOpenedInNewWindow;
			this.ImageUrl = imageUrl;
			this.Url = url;
			this.EntityId = entityId;
		}

		// Token: 0x1700A679 RID: 42617
		// (get) Token: 0x06020AF5 RID: 133877 RVA: 0x00B5964A File Offset: 0x00B5784A
		// (set) Token: 0x06020AF6 RID: 133878 RVA: 0x00B59652 File Offset: 0x00B57852
		public byte Position
		{
			get
			{
				return this.position;
			}
			set
			{
				this.position = value;
			}
		}

		// Token: 0x1700A67A RID: 42618
		// (get) Token: 0x06020AF7 RID: 133879 RVA: 0x00B5965B File Offset: 0x00B5785B
		// (set) Token: 0x06020AF8 RID: 133880 RVA: 0x00B59663 File Offset: 0x00B57863
		public bool IsOpenedInNewWindow
		{
			get
			{
				return this.isOpenedInNewWindow;
			}
			set
			{
				this.isOpenedInNewWindow = value;
			}
		}

		// Token: 0x1700A67B RID: 42619
		// (get) Token: 0x06020AF9 RID: 133881 RVA: 0x00B5966C File Offset: 0x00B5786C
		// (set) Token: 0x06020AFA RID: 133882 RVA: 0x00B59674 File Offset: 0x00B57874
		public string ImageUrl
		{
			get
			{
				return this.imageUrl;
			}
			set
			{
				this.imageUrl = value;
			}
		}

		// Token: 0x1700A67C RID: 42620
		// (get) Token: 0x06020AFB RID: 133883 RVA: 0x00B5967D File Offset: 0x00B5787D
		// (set) Token: 0x06020AFC RID: 133884 RVA: 0x00B59685 File Offset: 0x00B57885
		public string Url
		{
			get
			{
				return this.url;
			}
			set
			{
				this.url = value;
			}
		}

		// Token: 0x1700A67D RID: 42621
		// (get) Token: 0x06020AFD RID: 133885 RVA: 0x00B5968E File Offset: 0x00B5788E
		// (set) Token: 0x06020AFE RID: 133886 RVA: 0x00B59696 File Offset: 0x00B57896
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

		// Token: 0x1700A67E RID: 42622
		// (get) Token: 0x06020AFF RID: 133887 RVA: 0x00B5969F File Offset: 0x00B5789F
		internal override MetadataObjectAccessor Accessor
		{
			get
			{
				return ActionAccessor.Value;
			}
		}

		// Token: 0x06020B00 RID: 133888 RVA: 0x00B596A6 File Offset: 0x00B578A6
		internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
		{
			return type == MetadataObjectConstants.MetadataObjectType.Action;
		}

		// Token: 0x06020B01 RID: 133889 RVA: 0x00B596AC File Offset: 0x00B578AC
		internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
		{
			ActionStruct actionStruct = (ActionStruct)ActionAccessor.Value.GetMetadataObjectById(base.Id, base.PartitionId, dbSessionWrapper);
			this.entityId = actionStruct.entityId;
		}

		// Token: 0x0401AA38 RID: 109112
		[DataMember]
		private byte position;

		// Token: 0x0401AA39 RID: 109113
		[DataMember]
		private bool isOpenedInNewWindow;

		// Token: 0x0401AA3A RID: 109114
		[DataMember]
		private string imageUrl;

		// Token: 0x0401AA3B RID: 109115
		[DataMember]
		private string url;

		// Token: 0x0401AA3C RID: 109116
		[DataMember]
		private uint entityId;
	}
}
