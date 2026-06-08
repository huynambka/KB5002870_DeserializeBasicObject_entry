namespace Microsoft.Office.Server.PeopleSearch;

public struct CPortalPropValue
{
	public string URI;

	public string Value;

	public string Type;

	public int Count;

	public bool UseLCID;

	public uint LCID;

	public static bool operator !=(CPortalPropValue p1, CPortalPropValue p2)
	{
		return !(p1 == p2);
	}

	public static bool operator ==(CPortalPropValue p1, CPortalPropValue p2)
	{
		if (p1.URI != p2.URI || p1.Value != p2.Value || p1.Type != p2.Type || p1.Count != p2.Count || p1.LCID != p2.LCID || p1.UseLCID != p2.UseLCID)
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
		return this == (CPortalPropValue)obj;
	}
}
