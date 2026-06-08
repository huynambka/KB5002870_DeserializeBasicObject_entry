using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020012C2 RID: 4802
	[ClientCallableType(ServerTypeId = "{01D693D9-72C2-4531-9FB9-105C88B6706B}", ValueObject = true)]
	internal sealed class SharedWithUser
	{
		// Token: 0x170038AE RID: 14510
		// (get) Token: 0x0600BDE7 RID: 48615 RVA: 0x004CF73D File Offset: 0x004CD93D
		// (set) Token: 0x0600BDE8 RID: 48616 RVA: 0x004CF745 File Offset: 0x004CD945
		[ClientCallableProperty(SetProperty = false)]
		public string Email { get; set; }

		// Token: 0x170038AF RID: 14511
		// (get) Token: 0x0600BDE9 RID: 48617 RVA: 0x004CF74E File Offset: 0x004CD94E
		// (set) Token: 0x0600BDEA RID: 48618 RVA: 0x004CF756 File Offset: 0x004CD956
		[ClientCallableProperty(SetProperty = false)]
		public string Name { get; set; }
	}
}
