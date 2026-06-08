using System.Collections.Generic;

namespace Microsoft.SharePoint.WebPartPages;

internal interface IWebPartToolPaneCustomProperties
{
	List<SPEditorPartProperty> GetToolPaneCustomProperties(bool excludeSharedProperties);
}
