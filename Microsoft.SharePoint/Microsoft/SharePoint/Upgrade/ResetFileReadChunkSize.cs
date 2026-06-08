using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200325F RID: 12895
	[TargetSchemaVersion("15.0.1.0")]
	internal class ResetFileReadChunkSize : SPWebServiceAction
	{
		// Token: 0x17009DF5 RID: 40437
		// (get) Token: 0x0601E94C RID: 125260 RVA: 0x00A87613 File Offset: 0x00A85813
		public override string Description
		{
			get
			{
				return "Reset chunk sizes values to new default.";
			}
		}

		// Token: 0x0601E94D RID: 125261 RVA: 0x00A8761C File Offset: 0x00A8581C
		public override void Upgrade()
		{
			SPWebService webService = base.WebService;
			webService.FileReadChunkSize = 64320;
			webService.FileWriteChunkSize = 64320;
			webService.LargeFileChunkSize = 5209920;
			webService.Update();
		}
	}
}
