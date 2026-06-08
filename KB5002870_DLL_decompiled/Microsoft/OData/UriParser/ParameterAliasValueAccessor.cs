using System;
using System.Collections.Generic;

namespace Microsoft.OData.UriParser;

internal sealed class ParameterAliasValueAccessor
{
	public IDictionary<string, SingleValueNode> ParameterAliasValueNodesCached { get; private set; }

	internal IDictionary<string, string> ParameterAliasValueExpressions { get; private set; }

	public ParameterAliasValueAccessor(IDictionary<string, string> parameterAliasValueExpressions)
	{
		ExceptionUtils.CheckArgumentNotNull(parameterAliasValueExpressions, "parameterAliasValueExpressions");
		ParameterAliasValueExpressions = new Dictionary<string, string>(parameterAliasValueExpressions, StringComparer.Ordinal);
		ParameterAliasValueNodesCached = new Dictionary<string, SingleValueNode>(StringComparer.Ordinal);
	}

	public string GetAliasValueExpression(string alias)
	{
		string value = null;
		if (ParameterAliasValueExpressions.TryGetValue(alias, out value))
		{
			return value;
		}
		return null;
	}
}
