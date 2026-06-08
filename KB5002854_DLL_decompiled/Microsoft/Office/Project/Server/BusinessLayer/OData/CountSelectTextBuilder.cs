using System.Globalization;
using System.Text;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class CountSelectTextBuilder : SelectTextBuilder
{
	public override string Build()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("SELECT COUNT(*) FROM");
		stringBuilder.AppendLine("(");
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "SELECT DISTINCT {0}", new object[1] { BuildOrderByListOfColumns() });
		stringBuilder.AppendLine();
		stringBuilder.AppendLine(base.FromExpression);
		AppendJoinExpressionToCommand(stringBuilder);
		AppendSearchConditionToCommand(stringBuilder);
		stringBuilder.AppendLine(") as CountSelect");
		return stringBuilder.ToString();
	}

	protected override void AppendSortProperty(bool useAlias, string propName, SqlColumnReferenceBase columnRef, StringBuilder listOfColumnsBuilder)
	{
		listOfColumnsBuilder.Append(columnRef.GetSqlString());
	}
}
