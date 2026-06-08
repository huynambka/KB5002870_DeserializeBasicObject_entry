using System;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal sealed class FunctionParameterAliasToken : QueryToken
{
	public string Alias { get; private set; }

	public override QueryTokenKind Kind => QueryTokenKind.FunctionParameterAlias;

	internal IEdmTypeReference ExpectedParameterType { get; set; }

	public FunctionParameterAliasToken(string alias)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(alias, "alias");
		Alias = alias;
	}

	public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
	{
		throw new NotImplementedException();
	}
}
