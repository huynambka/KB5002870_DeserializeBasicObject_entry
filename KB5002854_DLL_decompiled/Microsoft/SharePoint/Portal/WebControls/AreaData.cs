using System;
using Microsoft.SharePoint.Portal.SiteData;

namespace Microsoft.SharePoint.Portal.WebControls;

public struct AreaData
{
	public Guid AreaID;

	public Guid ParentID;

	public string AreaName;

	public string SmallIconUrl;

	public int ListingCount;

	public string UrlOverride;

	public string UrlNavigation;

	public string WebUrl;

	public AreaNavigation Navigation;

	public bool System;

	public DateTime AppearanceDate;

	public DateTime ExpirationDate;

	public DateTime CreationDate;

	public DateTime LastModified;

	public string LargeIconUrl;

	public string Description;

	public bool IsPublicNav;

	public bool HonorOrder;

	public int Order;

	public int Depth;

	public byte InheritUrl;

	public Guid OwnerGuid;

	public string Owner;

	public string OwnerEmail;

	public string OwnerPicture;

	public string[] Synonyms;

	public bool Bool1;

	public bool Bool2;

	public bool Bool3;

	public string NVarChar1;

	public string NVarChar2;

	public string NVarChar3;

	public string NVarChar4;

	public int Int1;

	public int Int2;

	public int Int3;

	public DateTime Datetime1;

	public string NText1;

	public static bool operator !=(AreaData p1, AreaData p2)
	{
		return !(p1 == p2);
	}

	public static bool operator ==(AreaData p1, AreaData p2)
	{
		if (p1.AreaID != p2.AreaID)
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
		return this == (AreaData)obj;
	}
}
