using System;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class ParameterPagingRestriction : ParameterRestriction
{
	public ParameterPagingRestriction(string column)
		: base(column)
	{
	}
}
