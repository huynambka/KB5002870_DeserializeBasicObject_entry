using System.Globalization;
using System.Text;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal abstract class CommonTableExpressionTextBuilder : SelectTextBuilder
{
	protected readonly string CteName = "OdataSelect";

	private readonly StringBuilder selectedColumnNamesBuilder = new StringBuilder();

	protected abstract string SelectFromCteStatement { get; }

	protected string SelectedColumnNamesString => selectedColumnNamesBuilder.ToString();

	public override string Build()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "WITH {0} AS", new object[1] { CteName });
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("(");
		stringBuilder.AppendLine("SELECT");
		stringBuilder.AppendLine(BuildListOfSelectedColumns() + ",");
		string text = (commandData.HasMultiValueProperty ? "DENSE_RANK" : "ROW_NUMBER");
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "   {0}() OVER (ORDER BY {1}) as RowNumber", new object[2]
		{
			text,
			BuildOrderByListOfColumns()
		});
		stringBuilder.AppendLine();
		stringBuilder.AppendLine(base.FromExpression);
		AppendJoinExpressionToCommand(stringBuilder);
		AppendSearchConditionToCommand(stringBuilder);
		stringBuilder.AppendLine(")");
		stringBuilder.AppendLine(SelectFromCteStatement);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("ORDER BY RowNumber ASC");
		return stringBuilder.ToString();
	}

	protected override void AppendSelectedProperty(string propName, SqlColumnReferenceBase colRef, StringBuilder listofColumnsBuilder)
	{
		base.AppendSelectedProperty(propName, colRef, listofColumnsBuilder);
		if (selectedColumnNamesBuilder.Length != 0)
		{
			selectedColumnNamesBuilder.AppendLine(", ");
		}
		selectedColumnNamesBuilder.AppendFormat("   [{0}]", propName);
	}

	protected override void AppendSortProperty(bool useAlias, string propName, SqlColumnReferenceBase columnRef, StringBuilder listOfColumnsBuilder)
	{
		base.AppendSortProperty(useAlias: false, propName, columnRef, listOfColumnsBuilder);
	}
}
