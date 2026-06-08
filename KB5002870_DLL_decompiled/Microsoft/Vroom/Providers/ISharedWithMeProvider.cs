using Microsoft.Vroom.Models.Facets;

namespace Microsoft.Vroom.Providers;

internal interface ISharedWithMeProvider
{
	ItemsFacet GetSharedWithMeItems();
}
