using System;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class IdentityColumn : Column
{
	private string m_initVals;

	public IdentityColumn(string name, SqlDbType type)
		: this(name, type, "1,1", nullable: false)
	{
	}

	public IdentityColumn(string name, SqlDbType type, string initVals, bool nullable)
		: base(name, type, 0, nullable, null)
	{
		m_initVals = initVals;
	}

	internal override string ToStringWithNoNullNoDefault()
	{
		return base.ToStringWithNoNullNoDefault() + " IDENTITY(" + m_initVals + ")";
	}
}
