using System;
using Microsoft.Office.OpenWebApplication;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002165 RID: 8549
	internal struct ExcludedActionExtOrProgIdPair
	{
		// Token: 0x06014E2C RID: 85548 RVA: 0x0080CB03 File Offset: 0x0080AD03
		public ExcludedActionExtOrProgIdPair(WopiAction action, string extOrProgId)
		{
			this.Action = action;
			this.ExtOrProgId = extOrProgId;
		}

		// Token: 0x0400D9BB RID: 55739
		public readonly WopiAction Action;

		// Token: 0x0400D9BC RID: 55740
		public readonly string ExtOrProgId;
	}
}
