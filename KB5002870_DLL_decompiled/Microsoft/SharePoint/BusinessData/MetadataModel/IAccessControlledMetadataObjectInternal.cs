using Microsoft.BusinessData.Infrastructure;

namespace Microsoft.SharePoint.BusinessData.MetadataModel;

internal interface IAccessControlledMetadataObjectInternal
{
	IAccessControlList GetAccessControlListInternal();
}
