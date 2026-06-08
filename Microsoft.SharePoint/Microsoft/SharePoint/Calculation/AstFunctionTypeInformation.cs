using System;

namespace Microsoft.SharePoint.Calculation
{
	// Token: 0x020026E7 RID: 9959
	internal enum AstFunctionTypeInformation
	{
		// Token: 0x0400F421 RID: 62497
		Undefined,
		// Token: 0x0400F422 RID: 62498
		StaticFunction = 256,
		// Token: 0x0400F423 RID: 62499
		DynamicFunction = 512,
		// Token: 0x0400F424 RID: 62500
		UserFunction = 1024,
		// Token: 0x0400F425 RID: 62501
		FunctionMask = 1792
	}
}
