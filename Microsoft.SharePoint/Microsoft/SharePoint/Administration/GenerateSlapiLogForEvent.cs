using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200002B RID: 43
	internal class GenerateSlapiLogForEvent
	{
		// Token: 0x06000291 RID: 657 RVA: 0x000733F6 File Offset: 0x000715F6
		public void WriteLog(SPSimpleUsageEvent slapiEvent)
		{
			slapiEvent.WriteLog();
		}

		// Token: 0x04000068 RID: 104
		public string Name;
	}
}
