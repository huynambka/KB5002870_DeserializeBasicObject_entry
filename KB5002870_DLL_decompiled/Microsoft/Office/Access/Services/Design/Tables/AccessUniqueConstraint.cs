using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Tables;

internal class AccessUniqueConstraint : AccessConstraint
{
	private IList<IndexColumn> m_indexColumns;

	internal string Caption { get; set; }

	internal IList<IndexColumn> IndexColumns
	{
		get
		{
			if (m_indexColumns == null)
			{
				m_indexColumns = new List<IndexColumn>();
			}
			return m_indexColumns;
		}
	}

	internal AccessUniqueConstraint(string name, string caption)
		: base(name)
	{
		Caption = caption;
	}

	internal override bool EqualsDefinition(AccessConstraint constraint)
	{
		if (constraint is AccessUniqueConstraint accessUniqueConstraint)
		{
			return IndexColumn.EqualsDefinition(IndexColumns, accessUniqueConstraint.IndexColumns);
		}
		return false;
	}

	internal override bool IsDependent(string name)
	{
		return IndexColumn.IsDependentColumn(IndexColumns, name);
	}

	internal override bool ValidateConstraint(Table table, IValidateCsdl validator = null)
	{
		if (IsValidAxlName())
		{
			return IsKeyColumnsValid(table);
		}
		return false;
	}

	internal bool IsKeyColumnsValid(Table table)
	{
		foreach (string item in IndexColumns.Select((IndexColumn indexColumn) => indexColumn.ColumnName))
		{
			if (!table.Columns.ContainsKey(item))
			{
				ULS.SendTraceTag(1091043u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Index.IsKeyColumnsValid: Index column '{0}' is undefined.", item);
				return false;
			}
		}
		IndexColumn.UpdateIndexColumnsWithColumnIds(IndexColumns, table);
		return true;
	}
}
