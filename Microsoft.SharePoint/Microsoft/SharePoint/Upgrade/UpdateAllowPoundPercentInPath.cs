using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032B5 RID: 12981
	[TargetSchemaVersion("16.0.40.0")]
	internal class UpdateAllowPoundPercentInPath : SPWebApplicationAction
	{
		// Token: 0x17009E46 RID: 40518
		// (get) Token: 0x0601EA4C RID: 125516 RVA: 0x00A891BC File Offset: 0x00A873BC
		public override string Description
		{
			get
			{
				return "Updates the value to allow # and % characters in file and folder names.";
			}
		}

		// Token: 0x0601EA4D RID: 125517 RVA: 0x00A891C3 File Offset: 0x00A873C3
		public override void Upgrade()
		{
		}
	}
}
