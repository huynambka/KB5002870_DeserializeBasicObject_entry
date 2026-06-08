using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

internal sealed class ParameterAliasBinder
{
	private readonly MetadataBinder.QueryTokenVisitor bindMethod;

	internal ParameterAliasBinder(MetadataBinder.QueryTokenVisitor bindMethod)
	{
		ExceptionUtils.CheckArgumentNotNull(bindMethod, "bindMethod");
		this.bindMethod = bindMethod;
	}

	internal ParameterAliasNode BindParameterAlias(BindingState bindingState, FunctionParameterAliasToken aliasToken)
	{
		ExceptionUtils.CheckArgumentNotNull(bindingState, "bindingState");
		ExceptionUtils.CheckArgumentNotNull(aliasToken, "aliasToken");
		string alias = aliasToken.Alias;
		ParameterAliasValueAccessor parameterAliasValueAccessor = bindingState.Configuration.ParameterAliasValueAccessor;
		if (parameterAliasValueAccessor == null)
		{
			return new ParameterAliasNode(alias, null);
		}
		SingleValueNode value = null;
		if (!parameterAliasValueAccessor.ParameterAliasValueNodesCached.TryGetValue(alias, out value))
		{
			string aliasValueExpression = parameterAliasValueAccessor.GetAliasValueExpression(alias);
			if (aliasValueExpression == null)
			{
				parameterAliasValueAccessor.ParameterAliasValueNodesCached[alias] = null;
			}
			else
			{
				value = ParseAndBindParameterAliasValueExpression(bindingState, aliasValueExpression, aliasToken.ExpectedParameterType);
				parameterAliasValueAccessor.ParameterAliasValueNodesCached[alias] = value;
			}
		}
		return new ParameterAliasNode(alias, value.GetEdmTypeReference());
	}

	private SingleValueNode ParseAndBindParameterAliasValueExpression(BindingState bindingState, string aliasValueExpression, IEdmTypeReference parameterType)
	{
		UriQueryExpressionParser uriQueryExpressionParser = new UriQueryExpressionParser(bindingState.Configuration.Settings.FilterLimit);
		QueryToken queryToken = uriQueryExpressionParser.ParseExpressionText(aliasValueExpression);
		queryToken = ParseComplexOrCollectionAlias(queryToken, parameterType, bindingState.Model);
		QueryNode queryNode = bindMethod(queryToken);
		if (!(queryNode is SingleValueNode result))
		{
			throw new ODataException("ODataErrorStrings.MetadataBinder_ParameterAliasValueExpressionNotSingleValue");
		}
		return result;
	}

	private static QueryToken ParseComplexOrCollectionAlias(QueryToken queryToken, IEdmTypeReference parameterType, IEdmModel model)
	{
		if (queryToken is LiteralToken { Value: string value } literalToken && !string.IsNullOrEmpty(literalToken.OriginalText))
		{
			ExpressionLexer expressionLexer = new ExpressionLexer(literalToken.OriginalText, moveToFirstToken: true, useSemicolonDelimeter: false, parsingFunctionParameters: true);
			if (expressionLexer.CurrentToken.Kind == ExpressionTokenKind.BracketedExpression || expressionLexer.CurrentToken.Kind == ExpressionTokenKind.BracedExpression)
			{
				object value2 = value;
				if (!EdmTypeSemantics.IsStructured(parameterType) && !parameterType.IsStructuredCollectionType())
				{
					value2 = ODataUriUtils.ConvertFromUriLiteral(value, ODataVersion.V4, model, parameterType);
				}
				return new LiteralToken(value2, literalToken.OriginalText, parameterType);
			}
		}
		return queryToken;
	}
}
