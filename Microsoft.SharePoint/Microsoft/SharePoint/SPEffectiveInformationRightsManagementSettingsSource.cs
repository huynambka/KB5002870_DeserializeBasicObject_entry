using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020014C3 RID: 5315
	[ClientCallableType(Name = "SPEffectiveInformationRightsManagementSettingsSource", ServerTypeId = "DBDB3171-0128-47C0-BA12-F6D7AAC09B9D")]
	public enum SPEffectiveInformationRightsManagementSettingsSource
	{
		// Token: 0x0400881C RID: 34844
		None,
		// Token: 0x0400881D RID: 34845
		File,
		// Token: 0x0400881E RID: 34846
		List,
		// Token: 0x0400881F RID: 34847
		Rule
	}
}
