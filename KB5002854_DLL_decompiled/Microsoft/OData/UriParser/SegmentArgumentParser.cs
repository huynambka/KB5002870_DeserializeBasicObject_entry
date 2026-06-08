using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

internal sealed class SegmentArgumentParser
{
	private static readonly SegmentArgumentParser Empty = new SegmentArgumentParser();

	private readonly bool keysAsSegment;

	private readonly bool enableUriTemplateParsing;

	private Dictionary<string, string> namedValues;

	private List<string> positionalValues;

	public bool AreValuesNamed => namedValues != null;

	public bool IsEmpty => this == Empty;

	public IDictionary<string, string> NamedValues => namedValues;

	public IList<string> PositionalValues => positionalValues;

	public bool KeyAsSegment => keysAsSegment;

	public int ValueCount
	{
		get
		{
			if (this == Empty)
			{
				return 0;
			}
			if (namedValues != null)
			{
				return namedValues.Count;
			}
			return positionalValues.Count;
		}
	}

	private SegmentArgumentParser()
	{
	}

	private SegmentArgumentParser(Dictionary<string, string> namedValues, List<string> positionalValues, bool keysAsSegment, bool enableUriTemplateParsing)
	{
		this.namedValues = namedValues;
		this.positionalValues = positionalValues;
		this.keysAsSegment = keysAsSegment;
		this.enableUriTemplateParsing = enableUriTemplateParsing;
	}

	public void AddNamedValue(string key, string value)
	{
		CreateIfNull(ref namedValues);
		if (!namedValues.ContainsKey(key))
		{
			namedValues[key] = value;
		}
	}

	public static bool TryParseKeysFromUri(string text, out SegmentArgumentParser instance, bool enableUriTemplateParsing)
	{
		return TryParseFromUri(text, out instance, enableUriTemplateParsing);
	}

	public static SegmentArgumentParser FromSegment(string segmentText, bool enableUriTemplateParsing)
	{
		return new SegmentArgumentParser(null, new List<string> { segmentText }, keysAsSegment: true, enableUriTemplateParsing);
	}

	public static bool TryParseNullableTokens(string text, out SegmentArgumentParser instance)
	{
		return TryParseFromUri(text, out instance, enableUriTemplateParsing: false);
	}

	public bool TryConvertValues(IEdmEntityType targetEntityType, out IEnumerable<KeyValuePair<string, object>> keyPairs, ODataUriResolver resolver)
	{
		ExtensionMethods.Key(targetEntityType).ToList();
		if (NamedValues != null)
		{
			keyPairs = resolver.ResolveKeys(targetEntityType, NamedValues, ConvertValueWrapper);
		}
		else
		{
			keyPairs = resolver.ResolveKeys(targetEntityType, PositionalValues, ConvertValueWrapper);
		}
		return true;
	}

	private object ConvertValueWrapper(IEdmTypeReference typeReference, string valueText)
	{
		if (!TryConvertValue(typeReference, valueText, out var convertedValue))
		{
			return null;
		}
		return convertedValue;
	}

	private bool TryConvertValue(IEdmTypeReference typeReference, string valueText, out object convertedValue)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		if (enableUriTemplateParsing && UriTemplateParser.TryParseLiteral(valueText, typeReference, out var expression))
		{
			convertedValue = expression;
			return true;
		}
		if (EdmTypeSemantics.IsEnum(typeReference))
		{
			QueryNode boundEnum = null;
			if (EnumBinder.TryBindIdentifier(valueText, EdmTypeSemantics.AsEnum(typeReference), null, out boundEnum))
			{
				convertedValue = boundEnum;
				return true;
			}
			convertedValue = null;
			return false;
		}
		IEdmPrimitiveTypeReference val = EdmTypeSemantics.AsPrimitive(typeReference);
		Type primitiveClrType = EdmLibraryExtensions.GetPrimitiveClrType((IEdmPrimitiveType)((IEdmTypeReference)val).Definition, ((IEdmTypeReference)val).IsNullable);
		LiteralParser literalParser = LiteralParser.ForKeys(keysAsSegment);
		return literalParser.TryParseLiteral(primitiveClrType, valueText, out convertedValue);
	}

	private static bool TryParseFromUri(string text, out SegmentArgumentParser instance, bool enableUriTemplateParsing)
	{
		Dictionary<string, string> value = null;
		List<string> value2 = null;
		ExpressionLexer expressionLexer = new ExpressionLexer("(" + text + ")", moveToFirstToken: true, useSemicolonDelimeter: false);
		UriQueryExpressionParser parser = new UriQueryExpressionParser(800, expressionLexer);
		FunctionParameterToken[] array = new FunctionCallParser(expressionLexer, parser).ParseArgumentListOrEntityKeyList();
		if (expressionLexer.CurrentToken.Kind != ExpressionTokenKind.End)
		{
			instance = null;
			return false;
		}
		if (array.Length == 0)
		{
			instance = Empty;
			return true;
		}
		FunctionParameterToken[] array2 = array;
		foreach (FunctionParameterToken functionParameterToken in array2)
		{
			string text2 = null;
			if (functionParameterToken.ValueToken is LiteralToken literalToken)
			{
				text2 = literalToken.OriginalText;
				if (!enableUriTemplateParsing && UriTemplateParser.IsValidTemplateLiteral(text2))
				{
					instance = null;
					return false;
				}
			}
			else if (functionParameterToken.ValueToken is DottedIdentifierToken dottedIdentifierToken)
			{
				text2 = dottedIdentifierToken.Identifier;
			}
			if (text2 != null)
			{
				if (functionParameterToken.ParameterName == null)
				{
					if (value != null)
					{
						instance = null;
						return false;
					}
					CreateIfNull(ref value2);
					value2.Add(text2);
				}
				else
				{
					if (value2 != null)
					{
						instance = null;
						return false;
					}
					CreateIfNull(ref value);
					value.Add(functionParameterToken.ParameterName, text2);
				}
				continue;
			}
			instance = null;
			return false;
		}
		instance = new SegmentArgumentParser(value, value2, keysAsSegment: false, enableUriTemplateParsing);
		return true;
	}

	private static void CreateIfNull<T>(ref T value) where T : new()
	{
		if (value == null)
		{
			value = new T();
		}
	}
}
