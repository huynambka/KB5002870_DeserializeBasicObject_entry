using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000BA RID: 186
	internal class SPAppDeployment : BaseSlapiEvent
	{
		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x00084DB8 File Offset: 0x00082FB8
		// (set) Token: 0x060005D0 RID: 1488 RVA: 0x00084DC0 File Offset: 0x00082FC0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Operation { get; private set; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x00084DC9 File Offset: 0x00082FC9
		// (set) Token: 0x060005D2 RID: 1490 RVA: 0x00084DD1 File Offset: 0x00082FD1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ErrorMessage { get; private set; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x00084DDA File Offset: 0x00082FDA
		// (set) Token: 0x060005D4 RID: 1492 RVA: 0x00084DE2 File Offset: 0x00082FE2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SPAppInstanceAppTitle { get; private set; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x00084DEB File Offset: 0x00082FEB
		// (set) Token: 0x060005D6 RID: 1494 RVA: 0x00084DF3 File Offset: 0x00082FF3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SPAppInstanceInstallationLocaleSettings { get; private set; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x00084DFC File Offset: 0x00082FFC
		// (set) Token: 0x060005D8 RID: 1496 RVA: 0x00084E04 File Offset: 0x00083004
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SPAppInstanceSiteId { get; private set; }

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x00084E0D File Offset: 0x0008300D
		// (set) Token: 0x060005DA RID: 1498 RVA: 0x00084E15 File Offset: 0x00083015
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SPAppInstanceWebId { get; private set; }

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060005DB RID: 1499 RVA: 0x00084E1E File Offset: 0x0008301E
		// (set) Token: 0x060005DC RID: 1500 RVA: 0x00084E26 File Offset: 0x00083026
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SPAppAssetId { get; private set; }

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x00084E2F File Offset: 0x0008302F
		// (set) Token: 0x060005DE RID: 1502 RVA: 0x00084E37 File Offset: 0x00083037
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SPAppProductId { get; private set; }

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x00084E40 File Offset: 0x00083040
		// (set) Token: 0x060005E0 RID: 1504 RVA: 0x00084E48 File Offset: 0x00083048
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SPAppSource { get; private set; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x00084E51 File Offset: 0x00083051
		// (set) Token: 0x060005E2 RID: 1506 RVA: 0x00084E59 File Offset: 0x00083059
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SPAppVersionString { get; private set; }

		// Token: 0x060005E3 RID: 1507 RVA: 0x00084E64 File Offset: 0x00083064
		public SPAppDeployment(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("Operation", out obj))
			{
				this.Operation = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ErrorMessage", out obj))
			{
				this.ErrorMessage = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SPAppInstanceAppTitle", out obj))
			{
				this.SPAppInstanceAppTitle = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SPAppInstanceInstallationLocaleSettings", out obj))
			{
				this.SPAppInstanceInstallationLocaleSettings = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SPAppInstanceSiteId", out obj) && obj is Guid)
			{
				this.SPAppInstanceSiteId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SPAppInstanceWebId", out obj) && obj is Guid)
			{
				this.SPAppInstanceWebId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SPAppAssetId", out obj))
			{
				this.SPAppAssetId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SPAppProductId", out obj) && obj is Guid)
			{
				this.SPAppProductId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SPAppSource", out obj))
			{
				this.SPAppSource = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SPAppVersionString", out obj))
			{
				this.SPAppVersionString = obj as string;
			}
		}
	}
}
