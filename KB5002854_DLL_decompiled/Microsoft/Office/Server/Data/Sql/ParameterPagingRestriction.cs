using System;

namespace Microsoft.Office.Server.Data.Sql;

[Serializable]
internal class ParameterPagingRestriction : ParameterRestriction
{
	public ParameterPagingRestriction(string column)
		: base(column)
	{
	}
}
