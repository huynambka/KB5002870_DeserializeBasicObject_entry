using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class Mapping : IComparable<Mapping>, IEquatable<Mapping>
{
	internal MappingCollection parent;

	public Guid CrawledPropset { get; set; }

	public string CrawledPropertyName { get; set; }

	[Obsolete("VariantType is no longer supported.")]
	public int CrawledPropertyVariantType
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int ManagedPid { get; set; }

	public int SchemaId { get; set; }

	public int MappingOrder { get; set; }

	public Mapping()
	{
	}

	[Obsolete("VariantType is no longer supported. Use property setters instead.")]
	public Mapping(Guid crawledPropset, string crawledPropertyName, int crawledPropertyVariantType, int managedPid)
	{
		CrawledPropset = crawledPropset;
		CrawledPropertyName = crawledPropertyName;
		ManagedPid = managedPid;
	}

	public int CompareTo(Mapping other)
	{
		if (other != null)
		{
			int num = ManagedPid.CompareTo(other.ManagedPid);
			if (num != 0)
			{
				return num;
			}
			num = CrawledPropset.CompareTo(other.CrawledPropset);
			if (num != 0)
			{
				return num;
			}
			num = string.Compare(CrawledPropertyName, other.CrawledPropertyName);
			if (num != 0)
			{
				return num;
			}
			return SchemaId.CompareTo(other.SchemaId);
		}
		return -1;
	}

	public bool Equals(Mapping other)
	{
		return CompareTo(other) == 0;
	}
}
