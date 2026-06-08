using System;

namespace Microsoft.Office.Server.Data.Sql;

[Serializable]
internal class ParameterLikeRestriction : AliasedParameterLikeRestriction
{
	public ParameterLikeRestriction(string column)
		: base(column + "Like", column)
	{
	}
}
