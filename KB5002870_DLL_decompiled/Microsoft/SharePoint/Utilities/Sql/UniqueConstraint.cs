using System;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class UniqueConstraint : Index
{
	public UniqueConstraint(string uniqcnsName, Table tbl, bool clustered, FillFactor fillfactor, string[] uniqCols)
		: base(uniqcnsName, tbl, clustered ? IndexType.ClusteredUnique : IndexType.NonClusteredUnique, fillfactor, uniqCols, null, null, null)
	{
	}
}
