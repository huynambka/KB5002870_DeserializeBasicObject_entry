using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020016A7 RID: 5799
	[ClientCallableType(Name = "AlertCreationInformation", ServerTypeId = "{f0c12e8e-54f5-4e31-b015-f4f824eea024}", ValueObject = true)]
	internal class SPAlertCreationInformation
	{
		// Token: 0x17004814 RID: 18452
		// (get) Token: 0x0600EBD7 RID: 60375 RVA: 0x005C5A5E File Offset: 0x005C3C5E
		// (set) Token: 0x0600EBD8 RID: 60376 RVA: 0x005C5A66 File Offset: 0x005C3C66
		[ClientCallable]
		public string Title { get; set; }

		// Token: 0x17004815 RID: 18453
		// (get) Token: 0x0600EBD9 RID: 60377 RVA: 0x005C5A6F File Offset: 0x005C3C6F
		// (set) Token: 0x0600EBDA RID: 60378 RVA: 0x005C5A77 File Offset: 0x005C3C77
		[ClientCallable]
		public string AlertTemplateName { get; set; }

		// Token: 0x17004816 RID: 18454
		// (get) Token: 0x0600EBDB RID: 60379 RVA: 0x005C5A80 File Offset: 0x005C3C80
		// (set) Token: 0x0600EBDC RID: 60380 RVA: 0x005C5A88 File Offset: 0x005C3C88
		[ClientCallable]
		public string Filter { get; set; }

		// Token: 0x17004817 RID: 18455
		// (get) Token: 0x0600EBDD RID: 60381 RVA: 0x005C5A91 File Offset: 0x005C3C91
		// (set) Token: 0x0600EBDE RID: 60382 RVA: 0x005C5A99 File Offset: 0x005C3C99
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public SPUser User { get; set; }

		// Token: 0x17004818 RID: 18456
		// (get) Token: 0x0600EBDF RID: 60383 RVA: 0x005C5AA2 File Offset: 0x005C3CA2
		// (set) Token: 0x0600EBE0 RID: 60384 RVA: 0x005C5AAA File Offset: 0x005C3CAA
		[ClientCallable]
		public Dictionary<string, string> Properties { get; set; }

		// Token: 0x17004819 RID: 18457
		// (get) Token: 0x0600EBE1 RID: 60385 RVA: 0x005C5AB3 File Offset: 0x005C3CB3
		// (set) Token: 0x0600EBE2 RID: 60386 RVA: 0x005C5ABB File Offset: 0x005C3CBB
		[ClientCallable]
		public SPList List { get; set; }

		// Token: 0x1700481A RID: 18458
		// (get) Token: 0x0600EBE3 RID: 60387 RVA: 0x005C5AC4 File Offset: 0x005C3CC4
		// (set) Token: 0x0600EBE4 RID: 60388 RVA: 0x005C5ACC File Offset: 0x005C3CCC
		[ClientCallable]
		public SPListItem Item { get; set; }

		// Token: 0x1700481B RID: 18459
		// (get) Token: 0x0600EBE5 RID: 60389 RVA: 0x005C5AD5 File Offset: 0x005C3CD5
		// (set) Token: 0x0600EBE6 RID: 60390 RVA: 0x005C5ADD File Offset: 0x005C3CDD
		[ClientCallable]
		public bool AlwaysNotify { get; set; }

		// Token: 0x1700481C RID: 18460
		// (get) Token: 0x0600EBE7 RID: 60391 RVA: 0x005C5AE6 File Offset: 0x005C3CE6
		// (set) Token: 0x0600EBE8 RID: 60392 RVA: 0x005C5AEE File Offset: 0x005C3CEE
		[ClientCallable]
		public SPAlertDeliveryChannels DeliveryChannels { get; set; }

		// Token: 0x1700481D RID: 18461
		// (get) Token: 0x0600EBE9 RID: 60393 RVA: 0x005C5AF7 File Offset: 0x005C3CF7
		// (set) Token: 0x0600EBEA RID: 60394 RVA: 0x005C5AFF File Offset: 0x005C3CFF
		[ClientCallable]
		public SPAlertType AlertType { get; set; }

		// Token: 0x1700481E RID: 18462
		// (get) Token: 0x0600EBEB RID: 60395 RVA: 0x005C5B08 File Offset: 0x005C3D08
		// (set) Token: 0x0600EBEC RID: 60396 RVA: 0x005C5B10 File Offset: 0x005C3D10
		[ClientCallable]
		public SPEventType EventType { get; set; }

		// Token: 0x1700481F RID: 18463
		// (get) Token: 0x0600EBED RID: 60397 RVA: 0x005C5B19 File Offset: 0x005C3D19
		// (set) Token: 0x0600EBEE RID: 60398 RVA: 0x005C5B21 File Offset: 0x005C3D21
		[ClientCallable]
		public int EventTypeBitmask { get; set; }

		// Token: 0x17004820 RID: 18464
		// (get) Token: 0x0600EBEF RID: 60399 RVA: 0x005C5B2A File Offset: 0x005C3D2A
		// (set) Token: 0x0600EBF0 RID: 60400 RVA: 0x005C5B32 File Offset: 0x005C3D32
		[ClientCallable]
		public SPAlertFrequency AlertFrequency { get; set; }

		// Token: 0x17004821 RID: 18465
		// (get) Token: 0x0600EBF1 RID: 60401 RVA: 0x005C5B3B File Offset: 0x005C3D3B
		// (set) Token: 0x0600EBF2 RID: 60402 RVA: 0x005C5B43 File Offset: 0x005C3D43
		[ClientCallable]
		public DateTime AlertTime { get; set; }

		// Token: 0x17004822 RID: 18466
		// (get) Token: 0x0600EBF3 RID: 60403 RVA: 0x005C5B4C File Offset: 0x005C3D4C
		// (set) Token: 0x0600EBF4 RID: 60404 RVA: 0x005C5B54 File Offset: 0x005C3D54
		[ClientCallable]
		public SPAlertStatus Status { get; set; }
	}
}
