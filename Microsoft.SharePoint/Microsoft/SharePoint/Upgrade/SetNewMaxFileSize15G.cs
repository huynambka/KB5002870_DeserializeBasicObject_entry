using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032AA RID: 12970
	[TargetSchemaVersion("16.0.29.0")]
	internal class SetNewMaxFileSize15G : SPWebApplicationAction
	{
		// Token: 0x17009E3B RID: 40507
		// (get) Token: 0x0601EA2A RID: 125482 RVA: 0x00A890A0 File Offset: 0x00A872A0
		public override string Description
		{
			get
			{
				return "Set the new (15GB) maximum file size value.";
			}
		}

		// Token: 0x0601EA2B RID: 125483 RVA: 0x00A890A7 File Offset: 0x00A872A7
		public override void Upgrade()
		{
		}
	}
}
