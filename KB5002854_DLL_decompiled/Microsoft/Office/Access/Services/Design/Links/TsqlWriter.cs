using System.Collections.Generic;
using Microsoft.Office.Access.Services.Design.Schema;

namespace Microsoft.Office.Access.Services.Design.Links;

internal sealed class TsqlWriter
{
	private const int EstimateTsqlSize = 4096;

	private SqlStringBuilder m_sb;

	internal TsqlWriter()
		: this(4096)
	{
	}

	internal TsqlWriter(int startingSize)
	{
		m_sb = new SqlStringBuilder(startingSize);
	}

	internal SqlString ToSqlString()
	{
		return m_sb.ToString();
	}

	internal void WriteCreateOrUpdateLinkedTable(LinkedTable linkedtable, bool fUpdate)
	{
		m_sb.AppendFormat("{0} VIEW {1} AS SELECT {2} WHERE 1<>1", SqlString.Constant(fUpdate ? "ALTER" : "CREATE"), SqlString.QualifiedIdentifier("Access", linkedtable.Name), GetColumnDescriptions(linkedtable).SeparateBy(", "));
	}

	private static IEnumerable<SqlString> GetColumnDescriptions(LinkedTable linkedtable)
	{
		foreach (Column column in linkedtable.Columns.Values)
		{
			yield return GetColumnDescription(column);
		}
	}

	private static SqlString GetColumnDescription(Column column)
	{
		return SqlString.Format("CAST(NULL AS {0}{1}) AS {2}", SqlString.ValueAsConstant(column.SqlType), SqlString.SafeWidthStringAsConstant(column.ColumnWidthString), SqlString.Identifier(column.Name));
	}
}
