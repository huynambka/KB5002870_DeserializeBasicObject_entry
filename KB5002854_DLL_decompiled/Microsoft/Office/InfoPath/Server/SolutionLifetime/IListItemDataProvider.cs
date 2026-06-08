using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal interface IListItemDataProvider
{
	string GetListItemQueryParameterString(Document document);

	string UrlEncodedListId(Document document);

	SPContext GetCurrentListItemContext(Document document);
}
