using System;

namespace Microsoft.SharePoint.Calculation
{
	// Token: 0x020026E5 RID: 9957
	[Flags]
	internal enum AstNodeTypeInformation
	{
		// Token: 0x0400F40B RID: 62475
		Undefined = 0,
		// Token: 0x0400F40C RID: 62476
		Number = 1,
		// Token: 0x0400F40D RID: 62477
		String = 2,
		// Token: 0x0400F40E RID: 62478
		Boolean = 4,
		// Token: 0x0400F40F RID: 62479
		Error = 8,
		// Token: 0x0400F410 RID: 62480
		Date = 16,
		// Token: 0x0400F411 RID: 62481
		TypeMask = 31,
		// Token: 0x0400F412 RID: 62482
		StaticFunction = 256,
		// Token: 0x0400F413 RID: 62483
		DynamicFunction = 512,
		// Token: 0x0400F414 RID: 62484
		UserFunction = 1024,
		// Token: 0x0400F415 RID: 62485
		MultipleTypes = 32768
	}
}
