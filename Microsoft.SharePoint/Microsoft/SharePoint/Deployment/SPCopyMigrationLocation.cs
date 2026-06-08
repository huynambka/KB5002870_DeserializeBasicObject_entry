using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017FD RID: 6141
	[Serializable]
	public class SPCopyMigrationLocation
	{
		// Token: 0x17004DB6 RID: 19894
		// (get) Token: 0x0600FDAF RID: 64943 RVA: 0x0063F914 File Offset: 0x0063DB14
		// (set) Token: 0x0600FDB0 RID: 64944 RVA: 0x0063F91C File Offset: 0x0063DB1C
		internal Guid WebID { get; set; }

		// Token: 0x17004DB7 RID: 19895
		// (get) Token: 0x0600FDB1 RID: 64945 RVA: 0x0063F925 File Offset: 0x0063DB25
		// (set) Token: 0x0600FDB2 RID: 64946 RVA: 0x0063F92D File Offset: 0x0063DB2D
		internal Guid SiteID { get; set; }

		// Token: 0x17004DB8 RID: 19896
		// (get) Token: 0x0600FDB3 RID: 64947 RVA: 0x0063F936 File Offset: 0x0063DB36
		// (set) Token: 0x0600FDB4 RID: 64948 RVA: 0x0063F93E File Offset: 0x0063DB3E
		internal Guid ContentDatabaseID { get; set; }

		// Token: 0x17004DB9 RID: 19897
		// (get) Token: 0x0600FDB5 RID: 64949 RVA: 0x0063F947 File Offset: 0x0063DB47
		// (set) Token: 0x0600FDB6 RID: 64950 RVA: 0x0063F94F File Offset: 0x0063DB4F
		internal Guid SubscriptionID { get; set; }

		// Token: 0x17004DBA RID: 19898
		// (get) Token: 0x0600FDB7 RID: 64951 RVA: 0x0063F958 File Offset: 0x0063DB58
		// (set) Token: 0x0600FDB8 RID: 64952 RVA: 0x0063F960 File Offset: 0x0063DB60
		internal Uri SiteUri { get; set; }

		// Token: 0x17004DBB RID: 19899
		// (get) Token: 0x0600FDB9 RID: 64953 RVA: 0x0063F969 File Offset: 0x0063DB69
		// (set) Token: 0x0600FDBA RID: 64954 RVA: 0x0063F971 File Offset: 0x0063DB71
		internal Uri WebUri { get; set; }

		// Token: 0x17004DBC RID: 19900
		// (get) Token: 0x0600FDBB RID: 64955 RVA: 0x0063F97A File Offset: 0x0063DB7A
		// (set) Token: 0x0600FDBC RID: 64956 RVA: 0x0063F982 File Offset: 0x0063DB82
		internal Uri DestinationUri { get; set; }
	}
}
