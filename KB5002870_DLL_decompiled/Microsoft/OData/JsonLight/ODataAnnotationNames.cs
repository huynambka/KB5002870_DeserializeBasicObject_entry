using System;
using System.Collections.Generic;

namespace Microsoft.OData.JsonLight;

internal static class ODataAnnotationNames
{
	internal const string ODataContext = "odata.context";

	internal const string ODataType = "odata.type";

	internal const string ODataId = "odata.id";

	internal const string ODataETag = "odata.etag";

	internal const string ODataEditLink = "odata.editLink";

	internal const string ODataReadLink = "odata.readLink";

	internal const string ODataMediaEditLink = "odata.mediaEditLink";

	internal const string ODataMediaReadLink = "odata.mediaReadLink";

	internal const string ODataMediaContentType = "odata.mediaContentType";

	internal const string ODataMediaETag = "odata.mediaEtag";

	internal const string ODataCount = "odata.count";

	internal const string ODataNextLink = "odata.nextLink";

	internal const string ODataNavigationLinkUrl = "odata.navigationLink";

	internal const string ODataBind = "odata.bind";

	internal const string ODataAssociationLinkUrl = "odata.associationLink";

	internal const string ODataDeltaLink = "odata.deltaLink";

	internal static readonly HashSet<string> KnownODataAnnotationNames = new HashSet<string>(new string[16]
	{
		"odata.context", "odata.type", "odata.id", "odata.etag", "odata.editLink", "odata.readLink", "odata.mediaEditLink", "odata.mediaReadLink", "odata.mediaContentType", "odata.mediaEtag",
		"odata.count", "odata.nextLink", "odata.bind", "odata.associationLink", "odata.navigationLink", "odata.deltaLink"
	}, StringComparer.Ordinal);

	internal static bool IsODataAnnotationName(string annotationName)
	{
		if (annotationName.StartsWith("odata.", StringComparison.Ordinal))
		{
			return true;
		}
		return false;
	}

	internal static bool IsUnknownODataAnnotationName(string annotationName)
	{
		if (IsODataAnnotationName(annotationName) && !KnownODataAnnotationNames.Contains(annotationName))
		{
			return true;
		}
		return false;
	}

	internal static void ValidateIsCustomAnnotationName(string annotationName)
	{
		if (KnownODataAnnotationNames.Contains(annotationName))
		{
			throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedAnnotationProperties(annotationName));
		}
	}

	internal static string RemoveAnnotationPrefix(string annotationName)
	{
		if (!string.IsNullOrEmpty(annotationName) && annotationName[0] == '@')
		{
			return annotationName.Substring(1);
		}
		return annotationName;
	}
}
