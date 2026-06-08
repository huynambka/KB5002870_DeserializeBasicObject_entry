using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Offlining;

internal interface IOfflineEntityInstanceEnumeratorInternal
{
	ISharedEntityState SharedEntityState { set; }
}
