using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D78 RID: 7544
	internal interface ISearchConfigDeployment
	{
		// Token: 0x06012A51 RID: 76369
		void ImportSearchConfiguration(Stream searchSettingsStream, SPWeb web, SPAppPrincipal appPrincipal, Dictionary<string, string> tokens);

		// Token: 0x06012A52 RID: 76370
		bool RevertSearchConfiguration(Stream searchSettingsStream, SPWeb web);
	}
}
