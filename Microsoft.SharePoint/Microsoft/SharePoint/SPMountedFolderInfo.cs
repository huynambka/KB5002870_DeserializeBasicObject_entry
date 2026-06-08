using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001D20 RID: 7456
	[ClientCallableType(Name = "MountedFolderInfo", ServerTypeId = "{5F2BBB09-0544-46D4-B398-33BD3962D5BF}")]
	internal sealed class SPMountedFolderInfo
	{
		// Token: 0x060126F8 RID: 75512 RVA: 0x0071421C File Offset: 0x0071241C
		internal SPMountedFolderInfo(Uri webUrl, Uri folderUrl, Uri listViewUrl, int itemId, SPListTemplateType listTemplateType, bool hasEditPermission)
		{
			if (null == webUrl)
			{
				throw new ArgumentNullException("webUrl");
			}
			if (null == folderUrl)
			{
				throw new ArgumentNullException("folderUrl");
			}
			if (null == listViewUrl)
			{
				throw new ArgumentNullException("listViewUrl");
			}
			this.WebUrl = webUrl;
			this.FolderUrl = folderUrl;
			this.ListViewUrl = listViewUrl;
			this.ItemId = itemId;
			this.ListTemplateType = listTemplateType;
			this.HasEditPermission = hasEditPermission;
		}

		// Token: 0x1700597E RID: 22910
		// (get) Token: 0x060126F9 RID: 75513 RVA: 0x00714298 File Offset: 0x00712498
		// (set) Token: 0x060126FA RID: 75514 RVA: 0x007142A0 File Offset: 0x007124A0
		[ClientCallableProperty(SetProperty = false)]
		internal Uri WebUrl { get; private set; }

		// Token: 0x1700597F RID: 22911
		// (get) Token: 0x060126FB RID: 75515 RVA: 0x007142A9 File Offset: 0x007124A9
		// (set) Token: 0x060126FC RID: 75516 RVA: 0x007142B1 File Offset: 0x007124B1
		[ClientCallableProperty(SetProperty = false)]
		internal Uri FolderUrl { get; private set; }

		// Token: 0x17005980 RID: 22912
		// (get) Token: 0x060126FD RID: 75517 RVA: 0x007142BA File Offset: 0x007124BA
		// (set) Token: 0x060126FE RID: 75518 RVA: 0x007142C2 File Offset: 0x007124C2
		[ClientCallableProperty(SetProperty = false)]
		internal Uri ListViewUrl { get; private set; }

		// Token: 0x17005981 RID: 22913
		// (get) Token: 0x060126FF RID: 75519 RVA: 0x007142CB File Offset: 0x007124CB
		// (set) Token: 0x06012700 RID: 75520 RVA: 0x007142D3 File Offset: 0x007124D3
		[ClientCallableProperty(SetProperty = false)]
		internal int ItemId { get; private set; }

		// Token: 0x17005982 RID: 22914
		// (get) Token: 0x06012701 RID: 75521 RVA: 0x007142DC File Offset: 0x007124DC
		// (set) Token: 0x06012702 RID: 75522 RVA: 0x007142E4 File Offset: 0x007124E4
		[ClientCallableProperty(SetProperty = false)]
		internal SPListTemplateType ListTemplateType { get; private set; }

		// Token: 0x17005983 RID: 22915
		// (get) Token: 0x06012703 RID: 75523 RVA: 0x007142ED File Offset: 0x007124ED
		// (set) Token: 0x06012704 RID: 75524 RVA: 0x007142F5 File Offset: 0x007124F5
		[ClientCallableProperty(SetProperty = false)]
		internal bool HasEditPermission { get; private set; }
	}
}
