using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020015CC RID: 5580
	[ClientCallableType(IsBeta = true, ServerTypeId = "{5D93B2FA-ED48-47EB-84CE-4B6C2E10F38C}", ValueObject = true)]
	public class ScriptSafeDomainEntityData
	{
		// Token: 0x1700458E RID: 17806
		// (get) Token: 0x0600E3CE RID: 58318 RVA: 0x00598B11 File Offset: 0x00596D11
		// (set) Token: 0x0600E3CF RID: 58319 RVA: 0x00598B19 File Offset: 0x00596D19
		[ClientCallable]
		public string DomainName { get; set; }
	}
}
