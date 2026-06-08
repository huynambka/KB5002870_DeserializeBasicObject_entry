using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.ClientSideComponent;

internal interface IClientSidePageContextGenerator
{
	string GeneratePageContextJson(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, bool noRedirectionFlag = false, CultureInfo culture = null, string listItemSerializationOption = null, bool useDebugScript = false, SPClientSideComponentQueryResultCollection additionalManifests = null);

	void Initialize(SPList list, SPListItem listItem);

	void Initialize(SPList list, SPListItem listItem, IDictionary<string, SPClientSideComponentManifest> webPartsManifests);
}
