using System;

namespace Microsoft.SharePoint.Interfaces
{
	// Token: 0x02001BC9 RID: 7113
	internal class SharePointMonitorFactory : ISharePointMonitorFactory
	{
		// Token: 0x06011A1F RID: 72223 RVA: 0x006D5038 File Offset: 0x006D3238
		public ISharePointMonitor CreateMonitor(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag)
		{
			return new SharePointMonitorAdapter(scenarioName, startTag, successTag, unexpectedFailureTag);
		}
	}
}
