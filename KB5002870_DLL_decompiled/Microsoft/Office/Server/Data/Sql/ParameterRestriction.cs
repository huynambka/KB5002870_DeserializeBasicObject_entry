using System;

namespace Microsoft.Office.Server.Data.Sql;

[Serializable]
internal class ParameterRestriction : AliasedParameterRestriction
{
	public ParameterRestriction(string column)
		: base(column, column)
	{
	}
}
