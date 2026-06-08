using System;

namespace Microsoft.Office.SharePoint.ClientExtensions;

public struct BusinessEntityMetadata : IEquatable<BusinessEntityMetadata>
{
	public bool isMain;

	public string entityName;

	public string listName;

	public string listUrl;

	public string listDisplayName;

	public string xsnLocation;

	public string AssociationMethodName;

	public override bool Equals(object obj)
	{
		bool result = false;
		if (obj != null && obj.GetType() == typeof(BusinessEntityMetadata))
		{
			result = Equals((BusinessEntityMetadata)obj);
		}
		return result;
	}

	public override int GetHashCode()
	{
		int num = (isMain ? 1 : 0);
		if (entityName != null)
		{
			num += entityName.GetHashCode();
		}
		if (listName != null)
		{
			num += listName.GetHashCode();
		}
		if (listUrl != null)
		{
			num += listUrl.GetHashCode();
		}
		if (listDisplayName != null)
		{
			num += listDisplayName.GetHashCode();
		}
		if (xsnLocation != null)
		{
			num += xsnLocation.GetHashCode();
		}
		if (AssociationMethodName != null)
		{
			num += AssociationMethodName.GetHashCode();
		}
		return num;
	}

	public static bool operator ==(BusinessEntityMetadata left, BusinessEntityMetadata right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(BusinessEntityMetadata left, BusinessEntityMetadata right)
	{
		return !left.Equals(right);
	}

	public bool Equals(BusinessEntityMetadata other)
	{
		if (isMain == other.isMain && entityName == other.entityName && listName == other.listName && listUrl == other.listUrl && listDisplayName == other.listDisplayName && xsnLocation == other.xsnLocation)
		{
			return AssociationMethodName == other.AssociationMethodName;
		}
		return false;
	}
}
