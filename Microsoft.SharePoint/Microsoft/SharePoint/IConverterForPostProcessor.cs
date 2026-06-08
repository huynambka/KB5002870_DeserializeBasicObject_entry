using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint
{
	// Token: 0x0200119A RID: 4506
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("BDEADF3B-C265-11d0-BCED-00A0C90AB50F")]
	public interface IConverterForPostProcessor
	{
		// Token: 0x0600B547 RID: 46407
		void ConvertAndProcess(IFileDialogPostProcessor2 postProcessor, Guid siteId, Guid webId, Guid listId, byte[] userToken, WffRequestType type, string location, string url, bool largeListThrottled, int lcid, string userAgent, object webPropertyArray, string defaultPresentation, ref string alternatePresentation);
	}
}
