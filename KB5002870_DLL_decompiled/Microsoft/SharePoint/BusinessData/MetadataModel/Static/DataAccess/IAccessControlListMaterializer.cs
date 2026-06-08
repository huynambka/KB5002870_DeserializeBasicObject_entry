using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal interface IAccessControlListMaterializer : ICachedRelationshipMaterializer, ICachedMaterializer
{
	IAccessControlList GetAccessControlListForObject(MetadataObjectStruct mdo);
}
