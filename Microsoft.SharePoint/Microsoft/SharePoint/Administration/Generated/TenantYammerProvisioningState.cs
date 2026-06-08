using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000BC RID: 188
	internal class TenantYammerProvisioningState : BaseSlapiEvent
	{
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x00085078 File Offset: 0x00083278
		// (set) Token: 0x060005EC RID: 1516 RVA: 0x00085080 File Offset: 0x00083280
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid TenantSiteSubscriptionID { get; private set; }

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x00085089 File Offset: 0x00083289
		// (set) Token: 0x060005EE RID: 1518 RVA: 0x00085091 File Offset: 0x00083291
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool IsYammerDefaultEligibleOnNewTenant { get; private set; }

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x0008509A File Offset: 0x0008329A
		// (set) Token: 0x060005F0 RID: 1520 RVA: 0x000850A2 File Offset: 0x000832A2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool IsYammerDomainActivated { get; private set; }

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x000850AB File Offset: 0x000832AB
		// (set) Token: 0x060005F2 RID: 1522 RVA: 0x000850B3 File Offset: 0x000832B3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool LogEligibilityOnly { get; private set; }

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x000850BC File Offset: 0x000832BC
		// (set) Token: 0x060005F4 RID: 1524 RVA: 0x000850C4 File Offset: 0x000832C4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool IsSiteSubscriptionYammerEnabled { get; private set; }

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x000850CD File Offset: 0x000832CD
		// (set) Token: 0x060005F6 RID: 1526 RVA: 0x000850D5 File Offset: 0x000832D5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool IsCNHosted { get; private set; }

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x000850DE File Offset: 0x000832DE
		// (set) Token: 0x060005F8 RID: 1528 RVA: 0x000850E6 File Offset: 0x000832E6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string LicenseType { get; private set; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x000850EF File Offset: 0x000832EF
		// (set) Token: 0x060005FA RID: 1530 RVA: 0x000850F7 File Offset: 0x000832F7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ZoneType { get; private set; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x00085100 File Offset: 0x00083300
		// (set) Token: 0x060005FC RID: 1532 RVA: 0x00085108 File Offset: 0x00083308
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime CreatedTime { get; private set; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x00085111 File Offset: 0x00083311
		// (set) Token: 0x060005FE RID: 1534 RVA: 0x00085119 File Offset: 0x00083319
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime CreatedTimeThresholdDate { get; private set; }

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x00085122 File Offset: 0x00083322
		// (set) Token: 0x06000600 RID: 1536 RVA: 0x0008512A File Offset: 0x0008332A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime YammerDomainActivatedEffective { get; private set; }

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x00085133 File Offset: 0x00083333
		// (set) Token: 0x06000602 RID: 1538 RVA: 0x0008513B File Offset: 0x0008333B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime NewTenantEligibilityEvaluated { get; private set; }

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x00085144 File Offset: 0x00083344
		// (set) Token: 0x06000604 RID: 1540 RVA: 0x0008514C File Offset: 0x0008334C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime YammerSwitchLastChangeEffective { get; private set; }

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x00085155 File Offset: 0x00083355
		// (set) Token: 0x06000606 RID: 1542 RVA: 0x0008515D File Offset: 0x0008335D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string TenantVersion { get; private set; }

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x00085166 File Offset: 0x00083366
		// (set) Token: 0x06000608 RID: 1544 RVA: 0x0008516E File Offset: 0x0008336E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PreferredLanguage { get; private set; }

		// Token: 0x06000609 RID: 1545 RVA: 0x00085178 File Offset: 0x00083378
		public TenantYammerProvisioningState(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("TenantSiteSubscriptionID", out obj) && obj is Guid)
			{
				this.TenantSiteSubscriptionID = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("IsYammerDefaultEligibleOnNewTenant", out obj) && obj is bool)
			{
				this.IsYammerDefaultEligibleOnNewTenant = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("IsYammerDomainActivated", out obj) && obj is bool)
			{
				this.IsYammerDomainActivated = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("LogEligibilityOnly", out obj) && obj is bool)
			{
				this.LogEligibilityOnly = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("IsSiteSubscriptionYammerEnabled", out obj) && obj is bool)
			{
				this.IsSiteSubscriptionYammerEnabled = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("IsCNHosted", out obj) && obj is bool)
			{
				this.IsCNHosted = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("LicenseType", out obj))
			{
				this.LicenseType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ZoneType", out obj))
			{
				this.ZoneType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("CreatedTime", out obj) && obj is DateTime)
			{
				this.CreatedTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("CreatedTimeThresholdDate", out obj) && obj is DateTime)
			{
				this.CreatedTimeThresholdDate = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("YammerDomainActivatedEffective", out obj) && obj is DateTime)
			{
				this.YammerDomainActivatedEffective = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("NewTenantEligibilityEvaluated", out obj) && obj is DateTime)
			{
				this.NewTenantEligibilityEvaluated = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("YammerSwitchLastChangeEffective", out obj) && obj is DateTime)
			{
				this.YammerSwitchLastChangeEffective = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("TenantVersion", out obj))
			{
				this.TenantVersion = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("PreferredLanguage", out obj))
			{
				this.PreferredLanguage = obj as string;
			}
		}
	}
}
