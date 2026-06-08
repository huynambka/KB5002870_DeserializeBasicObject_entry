using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.ClientSideComponent;

internal interface IClientSideJavaScriptGenerator
{
	IDictionary<string, SPClientSideComponentManifest> WebPartsManifests { get; set; }

	string GenerateInlineScriptContent(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, bool noRedirectionFlag, CultureInfo culture, string listItemSerializationOption, bool useDebugScript, SPClientSideComponentQueryResultCollection additionalManifests = null);
}
