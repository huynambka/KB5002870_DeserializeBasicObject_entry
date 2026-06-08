using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal static class ExceptionUtil
{
	internal static ODataException CreateResourceNotFoundError(string identifier)
	{
		return ResourceNotFoundError(Strings.RequestUriProcessor_ResourceNotFound(identifier));
	}

	internal static ODataException ResourceNotFoundError(string errorMessage)
	{
		return new ODataUnrecognizedPathException(errorMessage);
	}

	internal static ODataException CreateSyntaxError()
	{
		return CreateBadRequestError(Strings.RequestUriProcessor_SyntaxError);
	}

	internal static ODataException CreateBadRequestError(string message)
	{
		return new ODataException(message);
	}

	internal static void ThrowIfTypesUnrelated(IEdmType type, IEdmType secondType, string segmentName)
	{
		if (!UriEdmHelpers.IsRelatedTo(ExtensionMethods.AsElementType(type), ExtensionMethods.AsElementType(secondType)))
		{
			throw new ODataException(Strings.PathParser_TypeMustBeRelatedToSet(type, secondType, segmentName));
		}
	}
}
