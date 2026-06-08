using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;
using Microsoft.OData.UriParser;

namespace Microsoft.OData;

public static class ODataUriUtils
{
	public static object ConvertFromUriLiteral(string value, ODataVersion version)
	{
		return ConvertFromUriLiteral(value, version, null, null);
	}

	public static object ConvertFromUriLiteral(string value, ODataVersion version, IEdmModel model, IEdmTypeReference typeReference)
	{
		ExceptionUtils.CheckArgumentNotNull(value, "value");
		if (typeReference != null && model == null)
		{
			throw new ODataException(Strings.ODataUriUtils_ConvertFromUriLiteralTypeRefWithoutModel);
		}
		if (model == null)
		{
			model = (IEdmModel)(object)EdmCoreModel.Instance;
		}
		ExpressionLexer expressionLexer = new ExpressionLexer(value, moveToFirstToken: false, useSemicolonDelimeter: false);
		expressionLexer.TryPeekNextToken(out var resultToken, out var _);
		if (resultToken.Kind == ExpressionTokenKind.BracketedExpression)
		{
			return ODataUriConversionUtils.ConvertFromCollectionValue(value, model, typeReference);
		}
		if (resultToken.Kind == ExpressionTokenKind.Identifier && EnumBinder.TryBindIdentifier(expressionLexer.ExpressionText, null, model, out var boundEnum))
		{
			return ((ConstantNode)boundEnum).Value;
		}
		object obj = expressionLexer.ReadLiteralToken();
		if (typeReference != null)
		{
			obj = ODataUriConversionUtils.VerifyAndCoerceUriPrimitiveLiteral(obj, value, model, typeReference);
		}
		return obj;
	}

	[SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings", Justification = "designed to aid the creation on a URI, not create a full one")]
	public static string ConvertToUriLiteral(object value, ODataVersion version)
	{
		return ConvertToUriLiteral(value, version, null);
	}

	[SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings", Justification = "designed to aid the creation on a URI, not create a full one")]
	public static string ConvertToUriLiteral(object value, ODataVersion version, IEdmModel model)
	{
		if (value == null)
		{
			value = new ODataNullValue();
		}
		if (model == null)
		{
			model = (IEdmModel)(object)EdmCoreModel.Instance;
		}
		if (value is ODataNullValue)
		{
			return "null";
		}
		if (value is ODataCollectionValue collectionValue)
		{
			return ODataUriConversionUtils.ConvertToUriCollectionLiteral(collectionValue, model, version);
		}
		if (value is ODataEnumValue value2)
		{
			return ODataUriConversionUtils.ConvertToUriEnumLiteral(value2, version);
		}
		if (value is ODataResource resource)
		{
			return ODataUriConversionUtils.ConvertToUriEntityLiteral(resource, model);
		}
		if (value is ODataEntityReferenceLink link)
		{
			return ODataUriConversionUtils.ConvertToUriEntityReferenceLiteral(link, model);
		}
		if (value is ODataEntityReferenceLinks links)
		{
			return ODataUriConversionUtils.ConvertToUriEntityReferencesLiteral(links, model);
		}
		if (value is IEnumerable<ODataResource> entries)
		{
			return ODataUriConversionUtils.ConvertToUriEntitiesLiteral(entries, model);
		}
		value = model.ConvertToUnderlyingTypeIfUIntValue(value);
		return ODataUriConversionUtils.ConvertToUriPrimitiveLiteral(value, version);
	}
}
