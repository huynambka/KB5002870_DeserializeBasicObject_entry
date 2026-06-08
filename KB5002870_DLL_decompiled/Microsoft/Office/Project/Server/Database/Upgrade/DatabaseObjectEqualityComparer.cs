using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database.Upgrade;

internal class DatabaseObjectEqualityComparer : IEqualityComparer<IDatabaseObject>
{
	private static DatabaseObjectEqualityComparer s_dbObjectEqualityComparer = new DatabaseObjectEqualityComparer();

	public static DatabaseObjectEqualityComparer Instance => s_dbObjectEqualityComparer;

	private DatabaseObjectEqualityComparer()
	{
	}

	public bool Equals(IDatabaseObject x, IDatabaseObject y)
	{
		return x.Equals(y);
	}

	public int GetHashCode(IDatabaseObject obj)
	{
		return obj.GetHashCode();
	}
}
