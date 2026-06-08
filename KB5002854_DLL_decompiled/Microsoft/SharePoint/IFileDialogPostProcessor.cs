using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint;

[Guid("BDEADF14-C265-11d0-BCED-00A0C90AB50F")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IFileDialogPostProcessor
{
	void Process(Guid siteId, Guid webId, Guid listId, WffRequestType type, string location, string defaultPresentation, ref string alternatePresentation);
}
