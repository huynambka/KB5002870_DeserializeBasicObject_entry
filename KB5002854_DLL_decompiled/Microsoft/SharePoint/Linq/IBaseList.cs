using Microsoft.SharePoint.Linq.Provider;

namespace Microsoft.SharePoint.Linq;

internal interface IBaseList
{
	SPItemMappingInfo ItemMappingInfo { get; }

	SPDataList DataList { get; }
}
