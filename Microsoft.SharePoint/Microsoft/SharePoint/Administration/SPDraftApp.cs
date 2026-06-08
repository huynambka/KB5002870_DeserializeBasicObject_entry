using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000876 RID: 2166
	internal class SPDraftApp
	{
		// Token: 0x170018E0 RID: 6368
		// (get) Token: 0x060058EC RID: 22764 RVA: 0x002AC8F1 File Offset: 0x002AAAF1
		// (set) Token: 0x060058ED RID: 22765 RVA: 0x002AC8F9 File Offset: 0x002AAAF9
		internal Guid ProductId { get; private set; }

		// Token: 0x170018E1 RID: 6369
		// (get) Token: 0x060058EE RID: 22766 RVA: 0x002AC902 File Offset: 0x002AAB02
		// (set) Token: 0x060058EF RID: 22767 RVA: 0x002AC90A File Offset: 0x002AAB0A
		internal Version AppVersion { get; private set; }

		// Token: 0x170018E2 RID: 6370
		// (get) Token: 0x060058F0 RID: 22768 RVA: 0x002AC913 File Offset: 0x002AAB13
		// (set) Token: 0x060058F1 RID: 22769 RVA: 0x002AC91B File Offset: 0x002AAB1B
		internal string Title { get; private set; }

		// Token: 0x170018E3 RID: 6371
		// (get) Token: 0x060058F2 RID: 22770 RVA: 0x002AC924 File Offset: 0x002AAB24
		// (set) Token: 0x060058F3 RID: 22771 RVA: 0x002AC92C File Offset: 0x002AAB2C
		internal Guid AppInstanceId { get; private set; }

		// Token: 0x170018E4 RID: 6372
		// (get) Token: 0x060058F4 RID: 22772 RVA: 0x002AC935 File Offset: 0x002AAB35
		// (set) Token: 0x060058F5 RID: 22773 RVA: 0x002AC93D File Offset: 0x002AAB3D
		internal Guid AppParentWebId { get; private set; }

		// Token: 0x170018E5 RID: 6373
		// (get) Token: 0x060058F6 RID: 22774 RVA: 0x002AC946 File Offset: 0x002AAB46
		// (set) Token: 0x060058F7 RID: 22775 RVA: 0x002AC94E File Offset: 0x002AAB4E
		internal DateTime CreationDate { get; private set; }

		// Token: 0x170018E6 RID: 6374
		// (get) Token: 0x060058F8 RID: 22776 RVA: 0x002AC957 File Offset: 0x002AAB57
		// (set) Token: 0x060058F9 RID: 22777 RVA: 0x002AC95F File Offset: 0x002AAB5F
		internal DateTime ModifiedDate { get; private set; }

		// Token: 0x170018E7 RID: 6375
		// (get) Token: 0x060058FA RID: 22778 RVA: 0x002AC968 File Offset: 0x002AAB68
		// (set) Token: 0x060058FB RID: 22779 RVA: 0x002AC970 File Offset: 0x002AAB70
		internal string ModifiedBy { get; private set; }

		// Token: 0x170018E8 RID: 6376
		// (get) Token: 0x060058FC RID: 22780 RVA: 0x002AC979 File Offset: 0x002AAB79
		// (set) Token: 0x060058FD RID: 22781 RVA: 0x002AC981 File Offset: 0x002AAB81
		internal string LaunchUrl { get; private set; }

		// Token: 0x060058FE RID: 22782 RVA: 0x002AC98C File Offset: 0x002AAB8C
		internal SPDraftApp(Guid productId, string versionStr, string title, Guid appInstanceId, Guid appParentWebId, DateTime creationDate, DateTime modifiedDate, string modifiedBy, string launchUrl)
		{
			this.ProductId = productId;
			this.AppVersion = new Version(versionStr);
			this.Title = title;
			this.AppInstanceId = appInstanceId;
			this.AppParentWebId = appParentWebId;
			this.CreationDate = creationDate;
			this.ModifiedDate = modifiedDate;
			this.ModifiedBy = modifiedBy;
			this.LaunchUrl = launchUrl;
		}
	}
}
