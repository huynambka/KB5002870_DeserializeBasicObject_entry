using System;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class ParameterRestriction : AliasedParameterRestriction
{
	public ParameterRestriction(string column)
		: base(column, column)
	{
	}
}
