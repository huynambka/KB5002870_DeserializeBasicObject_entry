using System;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql;

internal class StoredProcedureParameterInfo
{
	private string m_name;

	private SqlDbType m_dbType;

	private int m_size;

	private bool m_output;

	private string m_typeName;

	private bool m_hasDefault;

	public string Name => m_name;

	public SqlDbType DbType => m_dbType;

	public int Size => m_size;

	public bool Output => m_output;

	public bool HasDefault => m_hasDefault;

	public string TypeName => m_typeName;

	public StoredProcedureParameterInfo(string name, CustomType custType, bool output, bool hasDefault)
		: this(name, custType.Type, custType.Size, output, hasDefault)
	{
		m_typeName = custType.Name;
	}

	public StoredProcedureParameterInfo(string name, TableValuedParameter tvpType)
		: this(name, SqlDbType.Structured, 0, output: false, hasDefault: false)
	{
		m_typeName = tvpType.Name;
	}

	public StoredProcedureParameterInfo(string name, SqlDbType dbType, int size, bool output, bool hasDefault)
	{
		m_name = name;
		m_dbType = dbType;
		m_size = size;
		m_output = output;
		m_typeName = Enum.GetName(typeof(SqlDbType), dbType);
		m_hasDefault = hasDefault;
	}
}
