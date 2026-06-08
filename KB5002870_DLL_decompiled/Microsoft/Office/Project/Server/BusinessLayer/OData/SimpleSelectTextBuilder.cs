using System.Text;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class SimpleSelectTextBuilder : SelectTextBuilder
{
	protected virtual string SelectExpression => "SELECT";

	public override string Build()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(SelectExpression);
		stringBuilder.AppendLine(BuildListOfSelectedColumns());
		stringBuilder.AppendLine(base.FromExpression);
		AppendJoinExpressionToCommand(stringBuilder);
		AppendSearchConditionToCommand(stringBuilder);
		stringBuilder.AppendLine("ORDER BY " + BuildOrderByListOfColumns());
		return stringBuilder.ToString();
	}
}
