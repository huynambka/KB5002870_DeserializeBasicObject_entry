using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Utilities.WebTemplateExtensions;

namespace Microsoft.SharePoint.WebTemplateExtensions.Model
{
	// Token: 0x02003904 RID: 14596
	internal class SiteDesign
	{
		// Token: 0x06021C5F RID: 138335 RVA: 0x00BC7C90 File Offset: 0x00BC5E90
		internal SiteDesign(IReadOnlyList<SiteScript> recipes, SiteDesignMetadata metadata)
		{
			this.scripts = recipes;
			this.metadata = metadata;
		}

		// Token: 0x0401B27C RID: 111228
		internal IReadOnlyList<SiteScript> scripts;

		// Token: 0x0401B27D RID: 111229
		internal SiteDesignMetadata metadata;
	}
}
