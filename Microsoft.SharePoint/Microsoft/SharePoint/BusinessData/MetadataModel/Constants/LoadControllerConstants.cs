using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants
{
	// Token: 0x02003675 RID: 13941
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class LoadControllerConstants
	{
		// Token: 0x0401A7E3 RID: 108515
		internal const string SpGetSafetyNetConfigs = "proc_ar_GetSafetyNetConfigs";

		// Token: 0x0401A7E4 RID: 108516
		internal const string SpSetSafetyNetConfig = "proc_ar_SetSafetyNetConfig";

		// Token: 0x0401A7E5 RID: 108517
		internal const string SpRemoveSafetyNetConfig = "proc_ar_RemoveSafetyNetConfig";

		// Token: 0x0401A7E6 RID: 108518
		internal const string ParamNameThrottleScope = "ThrottleScope";

		// Token: 0x0401A7E7 RID: 108519
		internal const string ParamNameThrottleType = "ThrottleType";

		// Token: 0x0401A7E8 RID: 108520
		internal const string ParamNameMaxValue = "MaxValue";

		// Token: 0x0401A7E9 RID: 108521
		internal const string ParamNameDefaultValue = "DefaultValue";

		// Token: 0x0401A7EA RID: 108522
		internal const string ParamNameEnabled = "Enabled";

		// Token: 0x0401A7EB RID: 108523
		internal const string ParamNameProxyId = "ProxyId";

		// Token: 0x0401A7EC RID: 108524
		internal const string ColThrottleScope = "ThrottleScope";

		// Token: 0x0401A7ED RID: 108525
		internal const string ColThrottleType = "ThrottleType";

		// Token: 0x0401A7EE RID: 108526
		internal const string ColMax = "Max";

		// Token: 0x0401A7EF RID: 108527
		internal const string ColDefault = "Default";

		// Token: 0x0401A7F0 RID: 108528
		internal const string ColEnabled = "Enabled";

		// Token: 0x0401A7F1 RID: 108529
		internal const string ColProxyId = "ProxyId";

		// Token: 0x0401A7F2 RID: 108530
		internal const string RegistryKeyMax = "Max";

		// Token: 0x0401A7F3 RID: 108531
		internal const string RegistryKeyDefault = "Default";

		// Token: 0x0401A7F4 RID: 108532
		internal const string RegistryKeyEnabled = "Enabled";
	}
}
