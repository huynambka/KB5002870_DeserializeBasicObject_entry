using System;

namespace Microsoft.SharePoint.Utilities.Win32
{
	// Token: 0x020037D8 RID: 14296
	internal enum ServiceStartType
	{
		// Token: 0x0401AD1E RID: 109854
		SERVICE_NO_CHANGE = -1,
		// Token: 0x0401AD1F RID: 109855
		SERVICE_BOOT_START,
		// Token: 0x0401AD20 RID: 109856
		SERVICE_SYSTEM_START,
		// Token: 0x0401AD21 RID: 109857
		SERVICE_AUTO_START,
		// Token: 0x0401AD22 RID: 109858
		SERVICE_DEMAND_START,
		// Token: 0x0401AD23 RID: 109859
		SERVICE_DISABLED
	}
}
