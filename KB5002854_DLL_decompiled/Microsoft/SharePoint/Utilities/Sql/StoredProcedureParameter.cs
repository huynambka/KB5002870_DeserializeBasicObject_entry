using System;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class StoredProcedureParameter
{
	public string Name { get; private set; }

	public SqlDbType Type { get; private set; }

	public TableValuedParameter TableValuedParameter { get; private set; }

	public int Size { get; private set; }

	public bool IsOut { get; private set; }

	public StoredProcedureParameter(string name, TableValuedParameter tvp)
		: this(name, SqlDbType.Structured)
	{
		TableValuedParameter = tvp;
	}

	public StoredProcedureParameter(string name, SqlDbType type)
		: this(name, type, 0)
	{
	}

	public StoredProcedureParameter(string name, SqlDbType type, int size)
		: this(name, type, size, isOut: false)
	{
	}

	public StoredProcedureParameter(string name, SqlDbType type, bool isOut)
		: this(name, type, 0, isOut)
	{
	}

	public StoredProcedureParameter(string name, SqlDbType type, int size, bool isOut)
	{
		SqlSchema.ValidateSqlDbType(type, size);
		Name = name;
		Type = type;
		Size = size;
		IsOut = isOut;
	}

	public override string ToString()
	{
		return Name + " " + ((TableValuedParameter != null) ? (TableValuedParameter.Name + " READONLY") : (SqlSchema.SqlDbTypeToString(Type, Size) + (IsOut ? " OUTPUT" : string.Empty)));
	}
}
