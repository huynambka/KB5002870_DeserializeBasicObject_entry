namespace Microsoft.SharePoint.Portal.WebControls;

public struct CategoryGroup
{
	public string Title;

	public int Order;

	public int CatId;

	public static bool operator !=(CategoryGroup p1, CategoryGroup p2)
	{
		return !(p1 == p2);
	}

	public static bool operator ==(CategoryGroup p1, CategoryGroup p2)
	{
		if (p1.Title != p2.Title || p1.Order != p2.Order || p1.CatId != p2.CatId)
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
		return this == (CategoryGroup)obj;
	}
}
