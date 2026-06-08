using System.Collections.Generic;
using System.IO.Packaging;

namespace Microsoft.SharePoint.ClientSideComponent;

public interface IClientSideComponentMetadataExtractor
{
	List<IClientSideComponentMetadata> ExtractComponents(IList<PackagePart> ElementManifests);
}
