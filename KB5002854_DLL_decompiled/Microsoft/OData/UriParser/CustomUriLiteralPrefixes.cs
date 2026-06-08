using System;
using System.Collections.Generic;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public static class CustomUriLiteralPrefixes
{
	private static readonly object Locker = new object();

	private static Dictionary<string, IEdmTypeReference> CustomLiteralPrefixesOfEdmTypes = new Dictionary<string, IEdmTypeReference>(StringComparer.Ordinal);

	public static void AddCustomLiteralPrefix(string literalPrefix, IEdmTypeReference literalEdmTypeReference)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(literalEdmTypeReference, "literalEdmTypeReference");
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(literalPrefix, "literalPrefix");
		UriParserHelper.ValidatePrefixLiteral(literalPrefix);
		lock (Locker)
		{
			if (CustomLiteralPrefixesOfEdmTypes.ContainsKey(literalPrefix))
			{
				throw new ODataException(Strings.CustomUriTypePrefixLiterals_AddCustomUriTypePrefixLiteralAlreadyExists(literalPrefix));
			}
			CustomLiteralPrefixesOfEdmTypes.Add(literalPrefix, literalEdmTypeReference);
		}
	}

	public static bool RemoveCustomLiteralPrefix(string literalPrefix)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(literalPrefix, "literalPrefix");
		UriParserHelper.ValidatePrefixLiteral(literalPrefix);
		lock (Locker)
		{
			return CustomLiteralPrefixesOfEdmTypes.Remove(literalPrefix);
		}
	}

	internal static IEdmTypeReference GetEdmTypeByCustomLiteralPrefix(string literalPrefix)
	{
		lock (Locker)
		{
			if (CustomLiteralPrefixesOfEdmTypes.TryGetValue(literalPrefix, out var value))
			{
				return value;
			}
		}
		return null;
	}
}
