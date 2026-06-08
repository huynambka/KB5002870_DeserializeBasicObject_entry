using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032D6 RID: 13014
	internal abstract class SPServerAction : SPAction
	{
		// Token: 0x0601EAAA RID: 125610 RVA: 0x00A89C1F File Offset: 0x00A87E1F
		public override void Commit()
		{
		}

		// Token: 0x0601EAAB RID: 125611 RVA: 0x00A89C21 File Offset: 0x00A87E21
		public override void Rollback()
		{
		}
	}
}
