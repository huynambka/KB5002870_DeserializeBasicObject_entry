using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.UserActions
{
	// Token: 0x02001F28 RID: 7976
	internal class SPUserActionQueryResult
	{
		// Token: 0x17005F6C RID: 24428
		// (get) Token: 0x06013C3E RID: 80958 RVA: 0x007AA376 File Offset: 0x007A8576
		// (set) Token: 0x06013C3F RID: 80959 RVA: 0x007AA37E File Offset: 0x007A857E
		internal IList<SPUserAction> UserActions { get; set; }

		// Token: 0x17005F6D RID: 24429
		// (get) Token: 0x06013C40 RID: 80960 RVA: 0x007AA387 File Offset: 0x007A8587
		// (set) Token: 0x06013C41 RID: 80961 RVA: 0x007AA38F File Offset: 0x007A858F
		internal string SkipToken { get; set; }
	}
}
