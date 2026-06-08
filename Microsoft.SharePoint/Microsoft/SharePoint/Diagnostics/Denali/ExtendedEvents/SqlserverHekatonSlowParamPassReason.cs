using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027B3 RID: 10163
	internal enum SqlserverHekatonSlowParamPassReason
	{
		// Token: 0x0400FAB2 RID: 64178
		ReasonNone,
		// Token: 0x0400FAB3 RID: 64179
		ParameterDefaults,
		// Token: 0x0400FAB4 RID: 64180
		NamedParameters,
		// Token: 0x0400FAB5 RID: 64181
		ParameterConversion,
		// Token: 0x0400FAB6 RID: 64182
		ParameterError
	}
}
