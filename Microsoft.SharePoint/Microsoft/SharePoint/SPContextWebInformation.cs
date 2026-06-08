using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001711 RID: 5905
	[ClientCallableType(ServerTypeId = "df0c42fe-fc26-4d81-a32e-a40090d1acb7", ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "ContextWebInformation", ValueObject = true)]
	internal class SPContextWebInformation
	{
		// Token: 0x17004B3D RID: 19261
		// (get) Token: 0x0600F44D RID: 62541 RVA: 0x005FAB19 File Offset: 0x005F8D19
		// (set) Token: 0x0600F44E RID: 62542 RVA: 0x005FAB21 File Offset: 0x005F8D21
		[ClientCallableProperty(SetProperty = false)]
		public string WebFullUrl { get; internal set; }

		// Token: 0x17004B3E RID: 19262
		// (get) Token: 0x0600F44F RID: 62543 RVA: 0x005FAB2A File Offset: 0x005F8D2A
		// (set) Token: 0x0600F450 RID: 62544 RVA: 0x005FAB32 File Offset: 0x005F8D32
		[ClientCallableProperty(SetProperty = false)]
		public string SiteFullUrl { get; internal set; }

		// Token: 0x17004B3F RID: 19263
		// (get) Token: 0x0600F451 RID: 62545 RVA: 0x005FAB3B File Offset: 0x005F8D3B
		// (set) Token: 0x0600F452 RID: 62546 RVA: 0x005FAB43 File Offset: 0x005F8D43
		[ClientCallableProperty(SetProperty = false)]
		public string FormDigestValue { get; internal set; }

		// Token: 0x17004B40 RID: 19264
		// (get) Token: 0x0600F453 RID: 62547 RVA: 0x005FAB4C File Offset: 0x005F8D4C
		// (set) Token: 0x0600F454 RID: 62548 RVA: 0x005FAB54 File Offset: 0x005F8D54
		[ClientCallableProperty(SetProperty = false)]
		public int FormDigestTimeoutSeconds { get; internal set; }

		// Token: 0x17004B41 RID: 19265
		// (get) Token: 0x0600F455 RID: 62549 RVA: 0x005FAB5D File Offset: 0x005F8D5D
		// (set) Token: 0x0600F456 RID: 62550 RVA: 0x005FAB65 File Offset: 0x005F8D65
		[ClientCallableProperty(SetProperty = false)]
		public string LibraryVersion { get; internal set; }

		// Token: 0x17004B42 RID: 19266
		// (get) Token: 0x0600F457 RID: 62551 RVA: 0x005FAB6E File Offset: 0x005F8D6E
		// (set) Token: 0x0600F458 RID: 62552 RVA: 0x005FAB76 File Offset: 0x005F8D76
		[ClientCallableProperty(SetProperty = false)]
		public string[] SupportedSchemaVersions { get; internal set; }
	}
}
