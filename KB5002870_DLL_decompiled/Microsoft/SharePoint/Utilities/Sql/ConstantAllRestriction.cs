using System;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class ConstantAllRestriction : Restriction
{
	public ConstantAllRestriction()
		: base(string.Empty)
	{
	}

	public override string GetParameter(Table table)
	{
		return null;
	}

	public override string GetWhere(Table table)
	{
		return "1 = 1";
	}
}
