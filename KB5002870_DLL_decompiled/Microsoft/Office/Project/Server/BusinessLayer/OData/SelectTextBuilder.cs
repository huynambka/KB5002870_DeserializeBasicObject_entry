using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal abstract class SelectTextBuilder
{
	protected ICommandData commandData;

	protected string FromExpression => "FROM " + commandData.FromTableName;

	public static SelectTextBuilder GetInstance(IODataContext context, bool isCountRequest, int skip, int top, ICommandData commandData)
	{
		SelectTextBuilder selectTextBuilder;
		if (isCountRequest)
		{
			context.Error.SendTraceTag(307788u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Creating the (count) SQL command");
			selectTextBuilder = new CountSelectTextBuilder();
		}
		else if (skip < 0 && top < 0)
		{
			context.Error.SendTraceTag(106785u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Creating the SQL command");
			selectTextBuilder = new SimpleSelectTextBuilder();
		}
		else if (skip >= 0 && top < 0)
		{
			context.Error.SendTraceTag(106786u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Creating the (skip) SQL command");
			selectTextBuilder = new SkipSelectTextBuilder(skip);
		}
		else if (skip < 0 && top >= 0)
		{
			context.Error.SendTraceTag(106787u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Creating the (top) SQL command");
			selectTextBuilder = new TopSelectTextBuilder(top);
		}
		else
		{
			context.Error.SendTraceTag(106816u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Creating the (paged) SQL command");
			selectTextBuilder = new PagedSelectTextBuilder(skip, top);
		}
		selectTextBuilder.commandData = commandData;
		return selectTextBuilder;
	}

	public abstract string Build();

	protected void AppendJoinExpressionToCommand(StringBuilder commandText)
	{
		foreach (SqlJoinReference joinExpression in commandData.JoinExpressions)
		{
			commandText.AppendLine(joinExpression.GetSqlString());
		}
	}

	protected void AppendSearchConditionToCommand(StringBuilder commandText)
	{
		bool flag = true;
		foreach (SqlConditionPart whereCondition in commandData.WhereConditions)
		{
			if (flag)
			{
				commandText.AppendLine("WHERE");
				flag = false;
				commandText.Append(whereCondition.GetSqlString());
			}
			else
			{
				commandText.Append(" AND " + whereCondition.GetSqlString());
			}
		}
		commandText.AppendLine();
	}

	protected string BuildOrderByListOfColumns()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, SqlColumnReferenceBase> orderByColumn in commandData.OrderByColumns)
		{
			if (stringBuilder.Length != 0)
			{
				stringBuilder.Append(", ");
			}
			AppendSortProperty(commandData.IsPropertySelected(orderByColumn.Key), orderByColumn.Key, orderByColumn.Value, stringBuilder);
		}
		return stringBuilder.ToString();
	}

	protected string BuildListOfSelectedColumns()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, SqlColumnReferenceBase> selectedColumn in commandData.SelectedColumns)
		{
			if (stringBuilder.Length != 0)
			{
				stringBuilder.AppendLine(",");
			}
			AppendSelectedProperty(selectedColumn.Key, selectedColumn.Value, stringBuilder);
		}
		return stringBuilder.ToString();
	}

	protected virtual void AppendSelectedProperty(string propName, SqlColumnReferenceBase colRef, StringBuilder listofColumnsBuilder)
	{
		listofColumnsBuilder.AppendFormat(CultureInfo.InvariantCulture, "   {0} AS [{1}]", new object[2]
		{
			colRef.GetSqlString(),
			propName
		});
	}

	protected virtual void AppendSortProperty(bool useAlias, string propName, SqlColumnReferenceBase columnRef, StringBuilder listOfColumnsBuilder)
	{
		listOfColumnsBuilder.Append(useAlias ? propName : columnRef.GetSqlString());
		listOfColumnsBuilder.Append(" ");
		listOfColumnsBuilder.Append(columnRef.SortAscending ? "ASC" : "DESC");
	}
}
