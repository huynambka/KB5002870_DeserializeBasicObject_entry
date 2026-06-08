using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001048 RID: 4168
	[ClientCallableType(ServerTypeId = "499CB725-3086-42F9-86D1-71594212A6CA", Name = "StorageEntity", ClientLibraryTargets = ClientLibraryTargets.All, IsBeta = true)]
	public class StorageEntity
	{
		// Token: 0x0600A924 RID: 43300 RVA: 0x00446E1C File Offset: 0x0044501C
		public StorageEntity(string value, string description, string comment)
		{
			if (SPKillSwitch.IsActivated(StorageEntity.StoreCommentsAndDescriptionsCorrectly, "10/05/2017", "Description and comments are flipped when creating a new entity"))
			{
				this.Comment = description;
				this.Description = comment;
			}
			else
			{
				this.Comment = comment;
				this.Description = description;
			}
			this.Value = value;
		}

		// Token: 0x1700334B RID: 13131
		// (get) Token: 0x0600A925 RID: 43301 RVA: 0x00446E6A File Offset: 0x0044506A
		// (set) Token: 0x0600A926 RID: 43302 RVA: 0x00446E72 File Offset: 0x00445072
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		public string Value { get; set; }

		// Token: 0x1700334C RID: 13132
		// (get) Token: 0x0600A927 RID: 43303 RVA: 0x00446E7B File Offset: 0x0044507B
		// (set) Token: 0x0600A928 RID: 43304 RVA: 0x00446E83 File Offset: 0x00445083
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		public string Comment { get; set; }

		// Token: 0x1700334D RID: 13133
		// (get) Token: 0x0600A929 RID: 43305 RVA: 0x00446E8C File Offset: 0x0044508C
		// (set) Token: 0x0600A92A RID: 43306 RVA: 0x00446E94 File Offset: 0x00445094
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		public string Description { get; set; }

		// Token: 0x0400611D RID: 24861
		private static readonly Guid StoreCommentsAndDescriptionsCorrectly = new Guid("62E0F472-46CF-47AD-9F3A-CDCB511EE4C3");
	}
}
