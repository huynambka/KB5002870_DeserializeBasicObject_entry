using System;
using System.Collections.Generic;
using System.IO.Packaging;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200104E RID: 4174
	public interface IClientSideComponentMetadataExtractor
	{
		// Token: 0x0600A94A RID: 43338
		List<IClientSideComponentMetadata> ExtractComponents(IList<PackagePart> ElementManifests);
	}
}
