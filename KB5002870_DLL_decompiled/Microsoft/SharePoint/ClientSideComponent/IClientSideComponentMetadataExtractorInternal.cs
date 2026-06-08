using System.Collections.Generic;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.ClientSideComponent;

internal interface IClientSideComponentMetadataExtractorInternal : IClientSideComponentMetadataExtractor
{
	List<SPClientSideComponentMetadata> ExtractComponents(SPFeatureAppPart feature);
}
