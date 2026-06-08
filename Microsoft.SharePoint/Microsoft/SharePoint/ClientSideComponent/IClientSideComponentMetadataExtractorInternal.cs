using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001086 RID: 4230
	internal interface IClientSideComponentMetadataExtractorInternal : IClientSideComponentMetadataExtractor
	{
		// Token: 0x0600AB07 RID: 43783
		List<SPClientSideComponentMetadata> ExtractComponents(SPFeatureAppPart feature);
	}
}
