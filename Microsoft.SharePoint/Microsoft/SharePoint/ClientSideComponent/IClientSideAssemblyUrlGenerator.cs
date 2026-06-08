using System;
using System.Globalization;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001049 RID: 4169
	internal interface IClientSideAssemblyUrlGenerator
	{
		// Token: 0x0600A92C RID: 43308
		string GetAssemblyUrl(SPClientSideApplicationManifest appManifest, CultureInfo culture, bool useDebugScript);
	}
}
