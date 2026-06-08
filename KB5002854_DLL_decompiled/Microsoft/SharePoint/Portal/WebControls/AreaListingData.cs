using System;
using Microsoft.SharePoint.Portal.SiteData;

namespace Microsoft.SharePoint.Portal.WebControls;

public struct AreaListingData
{
	public Guid ListingID;

	public Guid AreaID;

	public string Title;

	public string SmallIconUrl;

	public string url;

	public ListingStatus Status;

	public string Description;

	public ListingType Type;

	public byte[] PersonSID;

	public Guid PersonGuid;

	public string PersonEmail;

	public string PersonPreferredName;

	public DateTime AppearanceDate;

	public DateTime ExpirationDate;

	public DateTime CreationDate;

	public DateTime LastModified;

	public string LargeIconUrl;

	public int Order;

	public int GroupID;

	public string GroupName;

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

	public bool BestBet;

	public string LastModifiedBy;

	public static bool operator !=(AreaListingData p1, AreaListingData p2)
	{
		return !(p1 == p2);
	}

	public static bool operator ==(AreaListingData p1, AreaListingData p2)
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
		return this == (AreaListingData)obj;
	}
}
