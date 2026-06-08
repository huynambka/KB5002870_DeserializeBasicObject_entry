namespace Microsoft.SharePoint.Diagnostics;

internal class SqlObjectInfo
{
	private int databaseID;

	private int objectID;

	private int indexID;

	internal int DatabaseID => databaseID;

	internal int ObjectID => objectID;

	internal int IndexID => indexID;

	internal SqlObjectInfo(int databaseID, int objectID, int indexID)
	{
		this.databaseID = databaseID;
		this.objectID = objectID;
		this.indexID = indexID;
	}

	internal bool Equals(SqlObjectInfo other)
	{
		if (other != null && databaseID == other.databaseID && objectID == other.objectID && indexID == other.indexID)
		{
			return GetType() == other.GetType();
		}
		return false;
	}

	public override bool Equals(object o)
	{
		return Equals(o as SqlObjectInfo);
	}

	public override int GetHashCode()
	{
		return databaseID ^ objectID ^ indexID;
	}

	public static bool operator ==(SqlObjectInfo a, SqlObjectInfo b)
	{
		if (!object.ReferenceEquals(a, b))
		{
			return a.Equals(b);
		}
		return true;
	}

	public static bool operator !=(SqlObjectInfo a, SqlObjectInfo b)
	{
		return !(a == b);
	}

	public override string ToString()
	{
		return $"[{databaseID}:{objectID}:{indexID}]";
	}
}
