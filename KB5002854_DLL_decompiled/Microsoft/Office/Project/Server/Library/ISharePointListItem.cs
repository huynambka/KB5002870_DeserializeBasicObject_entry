using System.Collections.Generic;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.Office.Project.Server.Library;

internal interface ISharePointListItem
{
	IEnumerable<WebPart> WebPartList();

	void DeleteWebPart(WebPart webPart);

	void DeleteWebParts(params WebPart[] webPartsToRemove);
}
