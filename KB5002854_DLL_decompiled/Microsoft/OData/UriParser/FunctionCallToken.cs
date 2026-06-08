using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData.UriParser;

internal sealed class FunctionCallToken : QueryToken
{
	private readonly string name;

	private readonly IEnumerable<FunctionParameterToken> arguments;

	private readonly QueryToken source;

	public override QueryTokenKind Kind => QueryTokenKind.FunctionCall;

	public string Name => name;

	public IEnumerable<FunctionParameterToken> Arguments => arguments;

	public QueryToken Source => source;

	public FunctionCallToken(string name, IEnumerable<QueryToken> argumentValues)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(name, "name");
		this.name = name;
		arguments = ((argumentValues == null) ? new ReadOnlyEnumerableForUriParser<FunctionParameterToken>(FunctionParameterToken.EmptyParameterList) : new ReadOnlyEnumerableForUriParser<FunctionParameterToken>(argumentValues.Select((QueryToken v) => new FunctionParameterToken(null, v))));
		source = null;
	}

	public FunctionCallToken(string name, IEnumerable<FunctionParameterToken> arguments, QueryToken source)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(name, "name");
		this.name = name;
		this.arguments = new ReadOnlyEnumerableForUriParser<FunctionParameterToken>(arguments ?? ((IEnumerable<FunctionParameterToken>)FunctionParameterToken.EmptyParameterList));
		this.source = source;
	}

	public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
	{
		return visitor.Visit(this);
	}
}
