using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Tables;

internal class Key : AccessConstraint
{
	private Dictionary<string, string> m_keyColumns;

	internal string CsdlName { get; set; }

	internal IDictionary<string, string> KeyColumns
	{
		get
		{
			if (m_keyColumns == null)
			{
				m_keyColumns = new Dictionary<string, string>();
			}
			return m_keyColumns;
		}
	}

	internal Key(string Name = null)
		: base(Name)
	{
	}

	internal override bool EqualsDefinition(AccessConstraint constraint)
	{
		Key key = constraint as Key;
		if (key != null && KeyColumns.Count == key.KeyColumns.Count)
		{
			return KeyColumns.Values.All((string columnId) => key.KeyColumns.Values.Contains(columnId));
		}
		return false;
	}

	internal void UpdateKeyColumnsWithColumnIds(Table table)
	{
		foreach (string item in table.Columns.Keys.Where((string column) => KeyColumns.Keys.Contains(column)))
		{
			KeyColumns[item] = table.Columns[item].ID ?? item;
		}
	}

	internal bool EqualsNameID(AccessConstraint constraint)
	{
		if (constraint is Key key && string.Equals(base.Name, key.Name, StringComparison.Ordinal))
		{
			return string.Equals(base.ID, key.ID, StringComparison.Ordinal);
		}
		return false;
	}

	internal override bool IsDependent(string name)
	{
		return KeyColumns.Keys.Contains(name);
	}

	internal override bool ValidateConstraint(Table table, IValidateCsdl validator)
	{
		if (IsValidAxlName() && IsKeyColumnsValid(table))
		{
			return validator.IsValidKey(table, this);
		}
		return false;
	}

	internal bool IsKeyColumnsValid(Table table)
	{
		foreach (string key in KeyColumns.Keys)
		{
			if (!table.Columns.ContainsKey(key))
			{
				ULS.SendTraceTag(796357u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Key.IsKeyColumnsValid: Key column '{0}' is undefined.", key);
				return false;
			}
		}
		UpdateKeyColumnsWithColumnIds(table);
		return true;
	}

	internal bool IsValidAccessKey(Table table)
	{
		if (KeyColumns.Count != 1)
		{
			ULS.SendTraceTag(796358u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Key.IsValidAccessKey: Key column missing or multiple columns found.");
			return false;
		}
		Column column = table.Columns[KeyColumns.First().Key];
		if (column.SqlType != SqlDbType.Int || !column.IsIdentity)
		{
			ULS.SendTraceTag(796359u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Key.IsValidAccessKey: Key column '{0}' must be of type autonumber.", column.Name);
			return false;
		}
		return true;
	}
}
