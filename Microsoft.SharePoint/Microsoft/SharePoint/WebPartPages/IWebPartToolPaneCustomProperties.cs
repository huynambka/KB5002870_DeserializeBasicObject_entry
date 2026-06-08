using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D7E RID: 11646
	internal interface IWebPartToolPaneCustomProperties
	{
		// Token: 0x0601C3A4 RID: 115620
		List<SPEditorPartProperty> GetToolPaneCustomProperties(bool excludeSharedProperties);
	}
}
