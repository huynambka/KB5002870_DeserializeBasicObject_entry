using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public class ODataUnresolvedFunctionParameterAlias
{
	public IEdmTypeReference Type { get; private set; }

	public string Alias { get; private set; }

	public ODataUnresolvedFunctionParameterAlias(string alias, IEdmTypeReference type)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(alias, "alias");
		Alias = alias;
		Type = type;
	}
}
