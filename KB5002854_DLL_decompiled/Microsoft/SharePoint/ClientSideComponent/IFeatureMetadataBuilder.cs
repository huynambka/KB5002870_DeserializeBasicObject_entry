using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.ClientSideComponent;

internal interface IFeatureMetadataBuilder
{
	SPFeatureMetadata BuildFromAppPart(SPAppPart feature);
}
