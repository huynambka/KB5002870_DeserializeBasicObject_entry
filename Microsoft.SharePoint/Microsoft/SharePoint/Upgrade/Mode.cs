using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003065 RID: 12389
	public enum Mode
	{
		// Token: 0x040190A9 RID: 102569
		InPlace,
		// Token: 0x040190AA RID: 102570
		[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
		SideBySide,
		// Token: 0x040190AB RID: 102571
		None = 2147483647
	}
}
