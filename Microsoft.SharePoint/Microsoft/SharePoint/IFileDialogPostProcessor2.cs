using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint
{
	// Token: 0x02001199 RID: 4505
	[Guid("BDEADF2A-C265-11d0-BCED-00A0C90AB50F")]
	public interface IFileDialogPostProcessor2 : IFileDialogPostProcessor
	{
		// Token: 0x0600B546 RID: 46406
		void Process(Guid siteId, Guid webId, Guid listId, WffRequestType type, string location, string url, bool largeListThrottled, int lcid, string userAgent, Hashtable webProperties, string defaultPresentation, ref string alternatePresentation);
	}
}
