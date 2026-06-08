using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class RuleTag
{
	public int Size { get; protected set; }

	public string Name { get; protected set; }

	public string TagType { get; protected set; }

	public Dictionary<string, string> Data { get; protected set; }

	public RuleTag(string name, string tagType)
	{
		Name = name;
		TagType = tagType;
		Data = new Dictionary<string, string>();
	}
}
