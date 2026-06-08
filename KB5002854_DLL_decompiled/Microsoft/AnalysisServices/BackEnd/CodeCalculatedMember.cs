using System.Text.RegularExpressions;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class CodeCalculatedMember
{
	private const string patterMember = "CREATE MEMBER CURRENTCUBE.Measures.\\[(?<memberName>.*?)\\] AS '(?<memberFormulaExpression>.*?)', ASSOCIATED_MEASURE_GROUP = '(?<associatedMemberGroupName>.*?)'";

	internal const string PATTERN_VARIABLE_MEMBER_NAME = "memberName";

	internal const string PATTERN_VARIABLE_FORMULA_EXPRESSION = "memberFormulaExpression";

	internal const string PATTERN_VARIABLE_ASSOCIATE_MEMBER_GROUP = "associatedMemberGroupName";

	internal string AssociatedMeasureGroup { get; set; }

	internal string Name { get; set; }

	internal string Expression { get; set; }

	internal static CodeCalculatedMember ParseMember(string commandText)
	{
		Regex regex = new Regex("CREATE MEMBER CURRENTCUBE.Measures.\\[(?<memberName>.*?)\\] AS '(?<memberFormulaExpression>.*?)', ASSOCIATED_MEASURE_GROUP = '(?<associatedMemberGroupName>.*?)'");
		Match match = regex.Match(commandText);
		CodeCalculatedMember codeCalculatedMember = new CodeCalculatedMember();
		if (match != null && match.Groups["memberName"] != null && match.Groups["memberName"].Value != null)
		{
			codeCalculatedMember.Name = match.Groups["memberName"].Value.ToString();
		}
		if (match != null && match.Groups["memberFormulaExpression"] != null && match.Groups["memberFormulaExpression"].Value != null)
		{
			codeCalculatedMember.Expression = match.Groups["memberFormulaExpression"].Value.ToString();
		}
		if (match != null && match.Groups["associatedMemberGroupName"] != null && match.Groups["associatedMemberGroupName"].Value != null)
		{
			codeCalculatedMember.AssociatedMeasureGroup = match.Groups["associatedMemberGroupName"].Value.ToString();
		}
		return codeCalculatedMember;
	}
}
