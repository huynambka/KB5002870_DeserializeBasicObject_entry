using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

internal static class SegmentKeyHandler
{
	internal static bool TryCreateKeySegmentFromParentheses(ODataPathSegment previous, KeySegment previousKeySegment, string parenthesisExpression, ODataUriResolver resolver, out ODataPathSegment keySegment, bool enableUriTemplateParsing = false)
	{
		if (previous.SingleResult)
		{
			throw ExceptionUtil.CreateSyntaxError();
		}
		if (!SegmentArgumentParser.TryParseKeysFromUri(parenthesisExpression, out var instance, enableUriTemplateParsing))
		{
			throw ExceptionUtil.CreateSyntaxError();
		}
		if (instance.IsEmpty)
		{
			keySegment = null;
			return false;
		}
		keySegment = CreateKeySegment(previous, previousKeySegment, instance, resolver);
		return true;
	}

	internal static bool TryHandleSegmentAsKey(string segmentText, ODataPathSegment previous, KeySegment previousKeySegment, ODataUrlKeyDelimiter odataUrlKeyDelimiter, ODataUriResolver resolver, out KeySegment keySegment, bool enableUriTemplateParsing = false)
	{
		keySegment = null;
		if (!odataUrlKeyDelimiter.EnableKeyAsSegment)
		{
			return false;
		}
		if (previous.SingleResult)
		{
			return false;
		}
		if (IsSystemSegment(segmentText))
		{
			return false;
		}
		if (previous.TargetEdmType == null || !previous.TargetEdmType.IsEntityOrEntityCollectionType(out var _))
		{
			return false;
		}
		keySegment = CreateKeySegment(previous, previousKeySegment, SegmentArgumentParser.FromSegment(segmentText, enableUriTemplateParsing), resolver);
		return true;
	}

	private static bool IsSystemSegment(string segmentText)
	{
		if (segmentText[0] != '$')
		{
			return false;
		}
		if (segmentText.Length >= 2)
		{
			return segmentText[1] != '$';
		}
		return true;
	}

	private static KeySegment CreateKeySegment(ODataPathSegment segment, KeySegment previousKeySegment, SegmentArgumentParser key, ODataUriResolver resolver)
	{
		IEdmEntityType entityType = null;
		if (segment.TargetEdmType == null || !segment.TargetEdmType.IsEntityOrEntityCollectionType(out entityType))
		{
			throw ExceptionUtil.CreateSyntaxError();
		}
		List<IEdmStructuralProperty> list = ExtensionMethods.Key(entityType).ToList();
		if (list.Count != key.ValueCount)
		{
			if (segment is NavigationPropertySegment navigationPropertySegment)
			{
				key = KeyFinder.FindAndUseKeysFromRelatedSegment(key, list, navigationPropertySegment.NavigationProperty, previousKeySegment);
			}
			if (list.Count != key.ValueCount && (object)resolver.GetType() == typeof(ODataUriResolver))
			{
				throw ExceptionUtil.CreateBadRequestError(Strings.BadRequest_KeyCountMismatch(ExtensionMethods.FullName((IEdmSchemaElement)(object)entityType)));
			}
		}
		if (!key.AreValuesNamed && key.ValueCount > 1 && (object)resolver.GetType() == typeof(ODataUriResolver))
		{
			throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_KeysMustBeNamed);
		}
		if (!key.TryConvertValues(entityType, out var keyPairs, resolver))
		{
			throw ExceptionUtil.CreateSyntaxError();
		}
		return new KeySegment(segment, keyPairs, entityType, segment.TargetEdmNavigationSource);
	}
}
