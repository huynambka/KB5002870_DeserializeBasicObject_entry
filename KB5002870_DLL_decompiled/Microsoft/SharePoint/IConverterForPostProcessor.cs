using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint;

[Guid("BDEADF3B-C265-11d0-BCED-00A0C90AB50F")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IConverterForPostProcessor
{
	void ConvertAndProcess(IFileDialogPostProcessor2 postProcessor, Guid siteId, Guid webId, Guid listId, byte[] userToken, WffRequestType type, string location, string url, bool largeListThrottled, int lcid, string userAgent, object webPropertyArray, string defaultPresentation, ref string alternatePresentation);
}
