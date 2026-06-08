using System;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200108E RID: 4238
	internal interface IFeatureMetadataBuilder
	{
		// Token: 0x0600AB41 RID: 43841
		SPFeatureMetadata BuildFromAppPart(SPAppPart feature);
	}
}
