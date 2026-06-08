using System;

namespace Microsoft.Office.Server.PeopleSearch;

public struct CPortalItem
{
	public string ID;

	public DateTime LastModified;

	public static bool operator !=(CPortalItem p1, CPortalItem p2)
	{
		return !(p1 == p2);
	}

	public static bool operator ==(CPortalItem p1, CPortalItem p2)
	{
		if (p1.ID != p2.ID || p1.LastModified != p2.LastModified)
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		return this == (CPortalItem)obj;
	}
}
