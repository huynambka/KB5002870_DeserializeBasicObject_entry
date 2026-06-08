using System;
using System.Collections.Generic;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightContextUriParseResult
{
	private readonly Uri contextUriFromPayload;

	internal Uri ContextUri => contextUriFromPayload;

	internal Uri MetadataDocumentUri { get; set; }

	internal string Fragment { get; set; }

	internal string SelectQueryOption { get; set; }

	internal IEdmNavigationSource NavigationSource { get; set; }

	internal IEdmType EdmType { get; set; }

	internal IEnumerable<ODataPayloadKind> DetectedPayloadKinds { get; set; }

	internal ODataPath Path { get; set; }

	internal ODataDeltaKind DeltaKind { get; set; }

	internal ODataJsonLightContextUriParseResult(Uri contextUriFromPayload)
	{
		this.contextUriFromPayload = contextUriFromPayload;
	}
}
