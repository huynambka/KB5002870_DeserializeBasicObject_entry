using System;

namespace Microsoft.OData.JsonLight;

internal static class ODataJsonLightValidationUtils
{
	internal static void ValidateMetadataReferencePropertyName(Uri metadataDocumentUri, string propertyName)
	{
		string uriString = propertyName;
		if (propertyName[0] == '#')
		{
			uriString = UriUtils.UriToString(metadataDocumentUri) + UriUtils.EnsureEscapedFragment(propertyName);
		}
		if (!Uri.IsWellFormedUriString(uriString, UriKind.Absolute) || !ODataJsonLightUtils.IsMetadataReferenceProperty(propertyName) || propertyName[propertyName.Length - 1] == '#')
		{
			throw new ODataException(Strings.ValidationUtils_InvalidMetadataReferenceProperty(propertyName));
		}
		if (IsOpenMetadataReferencePropertyName(metadataDocumentUri, propertyName))
		{
			throw new ODataException(Strings.ODataJsonLightValidationUtils_OpenMetadataReferencePropertyNotSupported(propertyName, UriUtils.UriToString(metadataDocumentUri)));
		}
	}

	internal static void ValidateOperation(Uri metadataDocumentUri, ODataOperation operation)
	{
		ValidationUtils.ValidateOperationMetadataNotNull(operation);
		string propertyName = UriUtils.UriToString(operation.Metadata);
		if (metadataDocumentUri != null)
		{
			ValidateMetadataReferencePropertyName(metadataDocumentUri, propertyName);
		}
	}

	internal static bool IsOpenMetadataReferencePropertyName(Uri metadataDocumentUri, string propertyName)
	{
		if (ODataJsonLightUtils.IsMetadataReferenceProperty(propertyName) && propertyName[0] != '#')
		{
			return !propertyName.StartsWith(UriUtils.UriToString(metadataDocumentUri), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static void ValidateOperationPropertyValueIsNotNull(object propertyValue, string propertyName, string metadata)
	{
		if (propertyValue == null)
		{
			throw new ODataException(Strings.ODataJsonLightValidationUtils_OperationPropertyCannotBeNull(propertyName, metadata));
		}
	}
}
