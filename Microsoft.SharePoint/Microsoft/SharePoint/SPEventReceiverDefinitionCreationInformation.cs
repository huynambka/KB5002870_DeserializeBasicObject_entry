using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001384 RID: 4996
	[ClientCallableType(Name = "EventReceiverDefinitionCreationInformation", ServerTypeId = "{2C15382F-B6E4-41f6-8616-4CBE0080A5DE}", ValueObject = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPEventReceiverDefinitionCreationInformation
	{
		// Token: 0x17003C7F RID: 15487
		// (get) Token: 0x0600C7F5 RID: 51189 RVA: 0x005047AD File Offset: 0x005029AD
		// (set) Token: 0x0600C7F6 RID: 51190 RVA: 0x005047B5 File Offset: 0x005029B5
		[ClientCallable(Name = "ReceiverName")]
		public string Name { get; set; }

		// Token: 0x17003C80 RID: 15488
		// (get) Token: 0x0600C7F7 RID: 51191 RVA: 0x005047BE File Offset: 0x005029BE
		// (set) Token: 0x0600C7F8 RID: 51192 RVA: 0x005047C6 File Offset: 0x005029C6
		[ClientCallable(Name = "EventType")]
		public SPEventReceiverType Type { get; set; }

		// Token: 0x17003C81 RID: 15489
		// (get) Token: 0x0600C7F9 RID: 51193 RVA: 0x005047CF File Offset: 0x005029CF
		// (set) Token: 0x0600C7FA RID: 51194 RVA: 0x005047D7 File Offset: 0x005029D7
		[ClientCallable]
		public int SequenceNumber { get; set; }

		// Token: 0x17003C82 RID: 15490
		// (get) Token: 0x0600C7FB RID: 51195 RVA: 0x005047E0 File Offset: 0x005029E0
		// (set) Token: 0x0600C7FC RID: 51196 RVA: 0x005047E8 File Offset: 0x005029E8
		[ClientCallable]
		public SPEventReceiverSynchronization Synchronization { get; set; }

		// Token: 0x17003C83 RID: 15491
		// (get) Token: 0x0600C7FD RID: 51197 RVA: 0x005047F1 File Offset: 0x005029F1
		// (set) Token: 0x0600C7FE RID: 51198 RVA: 0x005047F9 File Offset: 0x005029F9
		[ClientCallable(Name = "ReceiverUrl")]
		public string Url { get; set; }

		// Token: 0x17003C84 RID: 15492
		// (get) Token: 0x0600C7FF RID: 51199 RVA: 0x00504802 File Offset: 0x00502A02
		// (set) Token: 0x0600C800 RID: 51200 RVA: 0x0050480A File Offset: 0x00502A0A
		[ClientCallable(Name = "ReceiverAssembly")]
		public string Assembly { get; set; }

		// Token: 0x17003C85 RID: 15493
		// (get) Token: 0x0600C801 RID: 51201 RVA: 0x00504813 File Offset: 0x00502A13
		// (set) Token: 0x0600C802 RID: 51202 RVA: 0x0050481B File Offset: 0x00502A1B
		[ClientCallable(Name = "ReceiverClass")]
		public string Class { get; set; }
	}
}
