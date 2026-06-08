using System;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal sealed class UriTemplateParser
{
	internal static bool IsValidTemplateLiteral(string literalText)
	{
		if (!string.IsNullOrEmpty(literalText) && literalText.StartsWith("{", StringComparison.Ordinal))
		{
			return literalText.EndsWith("}", StringComparison.Ordinal);
		}
		return false;
	}

	internal static bool TryParseLiteral(string literalText, IEdmTypeReference expectedType, out UriTemplateExpression expression)
	{
		if (IsValidTemplateLiteral(literalText))
		{
			expression = new UriTemplateExpression
			{
				LiteralText = literalText,
				ExpectedType = expectedType
			};
			return true;
		}
		expression = null;
		return false;
	}
}
