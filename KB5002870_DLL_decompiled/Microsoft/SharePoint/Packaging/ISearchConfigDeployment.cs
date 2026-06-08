using System.Collections.Generic;
using System.IO;

namespace Microsoft.SharePoint.Packaging;

internal interface ISearchConfigDeployment
{
	void ImportSearchConfiguration(Stream searchSettingsStream, SPWeb web, SPAppPrincipal appPrincipal, Dictionary<string, string> tokens);

	bool RevertSearchConfiguration(Stream searchSettingsStream, SPWeb web);
}
