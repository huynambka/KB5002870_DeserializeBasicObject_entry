namespace Microsoft.OData.UriParser;

internal sealed class LiteralBinder
{
	internal static ConstantNode BindLiteral(LiteralToken literalToken)
	{
		ExceptionUtils.CheckArgumentNotNull(literalToken, "literalToken");
		if (!string.IsNullOrEmpty(literalToken.OriginalText))
		{
			if (literalToken.ExpectedEdmTypeReference != null)
			{
				return new ConstantNode(literalToken.Value, literalToken.OriginalText, literalToken.ExpectedEdmTypeReference);
			}
			return new ConstantNode(literalToken.Value, literalToken.OriginalText);
		}
		return new ConstantNode(literalToken.Value);
	}
}
