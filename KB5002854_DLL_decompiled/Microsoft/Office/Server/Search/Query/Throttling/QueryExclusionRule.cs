namespace Microsoft.Office.Server.Search.Query.Throttling;

public class QueryExclusionRule
{
	public string Property { get; private set; }

	public string Operator { get; private set; }

	public string Value { get; private set; }

	internal QueryExclusionRule(string exclusionProperty, string exclusionOperator, string exclusionValue)
	{
		Property = exclusionProperty;
		Operator = exclusionOperator;
		Value = exclusionValue;
	}

	public override string ToString()
	{
		return $"{Property}{Operator}{Value}";
	}
}
