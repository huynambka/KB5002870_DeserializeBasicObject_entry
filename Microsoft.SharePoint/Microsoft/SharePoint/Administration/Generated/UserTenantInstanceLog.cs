using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000137 RID: 311
	internal class UserTenantInstanceLog : BaseSlapiEvent
	{
		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06000F78 RID: 3960 RVA: 0x00094F84 File Offset: 0x00093184
		// (set) Token: 0x06000F79 RID: 3961 RVA: 0x00094F8C File Offset: 0x0009318C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid TenantId { get; private set; }

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06000F7A RID: 3962 RVA: 0x00094F95 File Offset: 0x00093195
		// (set) Token: 0x06000F7B RID: 3963 RVA: 0x00094F9D File Offset: 0x0009319D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SubscriptionId { get; private set; }

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06000F7C RID: 3964 RVA: 0x00094FA6 File Offset: 0x000931A6
		// (set) Token: 0x06000F7D RID: 3965 RVA: 0x00094FAE File Offset: 0x000931AE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid TenantInstanceId { get; private set; }

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06000F7E RID: 3966 RVA: 0x00094FB7 File Offset: 0x000931B7
		// (set) Token: 0x06000F7F RID: 3967 RVA: 0x00094FBF File Offset: 0x000931BF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid ProvisionedTenantInstanceId { get; private set; }

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06000F80 RID: 3968 RVA: 0x00094FC8 File Offset: 0x000931C8
		// (set) Token: 0x06000F81 RID: 3969 RVA: 0x00094FD0 File Offset: 0x000931D0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string LiveId { get; private set; }

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06000F82 RID: 3970 RVA: 0x00094FD9 File Offset: 0x000931D9
		// (set) Token: 0x06000F83 RID: 3971 RVA: 0x00094FE1 File Offset: 0x000931E1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PDL { get; private set; }

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06000F84 RID: 3972 RVA: 0x00094FEA File Offset: 0x000931EA
		// (set) Token: 0x06000F85 RID: 3973 RVA: 0x00094FF2 File Offset: 0x000931F2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool HasODB { get; private set; }

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06000F86 RID: 3974 RVA: 0x00094FFB File Offset: 0x000931FB
		// (set) Token: 0x06000F87 RID: 3975 RVA: 0x00095003 File Offset: 0x00093203
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ProvisionedGeoLocation { get; private set; }

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06000F88 RID: 3976 RVA: 0x0009500C File Offset: 0x0009320C
		// (set) Token: 0x06000F89 RID: 3977 RVA: 0x00095014 File Offset: 0x00093214
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid DSGuid { get; private set; }

		// Token: 0x06000F8A RID: 3978 RVA: 0x00095020 File Offset: 0x00093220
		public UserTenantInstanceLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("TenantId", out obj) && obj is Guid)
			{
				this.TenantId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SubscriptionId", out obj) && obj is Guid)
			{
				this.SubscriptionId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("TenantInstanceId", out obj) && obj is Guid)
			{
				this.TenantInstanceId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("ProvisionedTenantInstanceId", out obj) && obj is Guid)
			{
				this.ProvisionedTenantInstanceId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("LiveId", out obj))
			{
				this.LiveId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("PDL", out obj))
			{
				this.PDL = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("HasODB", out obj) && obj is bool)
			{
				this.HasODB = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("ProvisionedGeoLocation", out obj))
			{
				this.ProvisionedGeoLocation = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DSGuid", out obj) && obj is Guid)
			{
				this.DSGuid = (Guid)obj;
			}
		}
	}
}
