using System;

namespace Microsoft.SharePoint.Interfaces
{
	// Token: 0x02001BC7 RID: 7111
	internal interface ISharePointMonitorFactory
	{
		// Token: 0x06011A17 RID: 72215
		ISharePointMonitor CreateMonitor(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag);
	}
}
