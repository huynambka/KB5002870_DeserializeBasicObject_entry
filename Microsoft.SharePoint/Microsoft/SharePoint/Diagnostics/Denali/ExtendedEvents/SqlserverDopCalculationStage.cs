using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002769 RID: 10089
	internal enum SqlserverDopCalculationStage
	{
		// Token: 0x0400F869 RID: 63593
		SetMaxDOP,
		// Token: 0x0400F86A RID: 63594
		SetTraceflag,
		// Token: 0x0400F86B RID: 63595
		CalculateBasedOnAvailableThreads,
		// Token: 0x0400F86C RID: 63596
		PostCalculate
	}
}
