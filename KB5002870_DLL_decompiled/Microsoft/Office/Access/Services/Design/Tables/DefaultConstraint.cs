using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Tables;

internal class DefaultConstraint : AccessConstraint
{
	private ColumnValue m_defaultValue;

	internal KeyValuePair<string, string> DefaultColumn { get; set; }

	internal ColumnValue DefaultValue => m_defaultValue;

	internal DefaultConstraint(Table table)
		: this(table, null)
	{
	}

	internal DefaultConstraint(string name)
		: this(null, name)
	{
	}

	internal DefaultConstraint(Table table, string name)
		: base(name)
	{
		m_defaultValue = new ColumnValue(table);
	}

	internal override bool EqualsDefinition(AccessConstraint constraint)
	{
		if (constraint is DefaultConstraint defaultConstraint && string.Equals(DefaultColumn.Value, defaultConstraint.DefaultColumn.Value, StringComparison.Ordinal))
		{
			return ColumnValue.EqualsDefinition(DefaultValue, defaultConstraint.DefaultValue);
		}
		return false;
	}

	internal void UpdateColumnNameWithId(Table table)
	{
		string iD = table.Columns[DefaultColumn.Key].ID;
		DefaultColumn = new KeyValuePair<string, string>(DefaultColumn.Key, iD ?? DefaultColumn.Key);
	}

	internal override bool IsDependent(string name)
	{
		return string.Equals(name, DefaultColumn.Key, StringComparison.Ordinal);
	}

	internal override bool ValidateConstraint(Table table, IValidateCsdl validator = null)
	{
		if (IsValidAxlName())
		{
			return IsValidDependentObject(table);
		}
		return false;
	}

	internal bool IsValidDependentObject(Table table)
	{
		if (!table.Columns.ContainsKey(DefaultColumn.Key))
		{
			ULS.SendTraceTag(862340u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DefaultConstraint.IsValidDependentObject: Object '{0}' is undefined.", DefaultColumn);
			return false;
		}
		UpdateColumnNameWithId(table);
		return true;
	}
}
