using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint
{
	// Token: 0x02001198 RID: 4504
	[Guid("BDEADF14-C265-11d0-BCED-00A0C90AB50F")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	public interface IFileDialogPostProcessor
	{
		// Token: 0x0600B545 RID: 46405
		void Process(Guid siteId, Guid webId, Guid listId, WffRequestType type, string location, string defaultPresentation, ref string alternatePresentation);
	}
}
