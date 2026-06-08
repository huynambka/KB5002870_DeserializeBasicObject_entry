using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint;

[Guid("BDEADF2A-C265-11d0-BCED-00A0C90AB50F")]
public interface IFileDialogPostProcessor2 : IFileDialogPostProcessor
{
	void Process(Guid siteId, Guid webId, Guid listId, WffRequestType type, string location, string url, bool largeListThrottled, int lcid, string userAgent, Hashtable webProperties, string defaultPresentation, ref string alternatePresentation);
}
