using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "SortDirection")]
public enum SortDirection
{
	Ascending,
	Descending,
	FQLFormula
}
