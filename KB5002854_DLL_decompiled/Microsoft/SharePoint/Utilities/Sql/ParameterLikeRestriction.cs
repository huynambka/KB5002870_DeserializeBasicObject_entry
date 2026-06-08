using System;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class ParameterLikeRestriction : AliasedParameterLikeRestriction
{
	public ParameterLikeRestriction(string column)
		: base(column + "Like", column)
	{
	}
}
