using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MappingInfo : BaseInfo, IEquatable<MappingInfo>
{
	public override string Name
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}:{1}->{2}", new object[3] { CrawledPropset, CrawledPropertyName, ManagedPid });
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
		}
	}

	[DataMember]
	public int ManagedPid { get; set; }

	[DataMember]
	public string CrawledPropertyName { get; set; }

	[DataMember]
	public Guid CrawledPropset { get; set; }

	[DataMember]
	public int SchemaId { get; set; }

	[DataMember]
	public int MappingOrder { get; set; }

	public MappingInfo()
	{
	}

	internal MappingInfo(Mapping mapping)
	{
		if (mapping == null)
		{
			throw new ArgumentNullException("mapping");
		}
		CrawledPropset = mapping.CrawledPropset;
		CrawledPropertyName = mapping.CrawledPropertyName;
		ManagedPid = mapping.ManagedPid;
		SchemaId = mapping.SchemaId;
		MappingOrder = mapping.MappingOrder;
	}

	internal MappingInfo(Guid crawledPropset, string crawledPropertyName, int managedPid)
	{
		CrawledPropset = crawledPropset;
		CrawledPropertyName = crawledPropertyName;
		ManagedPid = managedPid;
	}

	internal Mapping GetBackendMapping()
	{
		Mapping mapping = new Mapping();
		mapping.CrawledPropset = CrawledPropset;
		mapping.CrawledPropertyName = CrawledPropertyName;
		mapping.ManagedPid = ManagedPid;
		mapping.MappingOrder = MappingOrder;
		mapping.SchemaId = SchemaId;
		return mapping;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Equals(MappingInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (ManagedPid.Equals(other.ManagedPid) && CrawledPropset.Equals(other.CrawledPropset) && CrawledPropertyName.Equals(other.CrawledPropertyName, StringComparison.CurrentCulture))
		{
			return SchemaId.Equals(other.SchemaId);
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object obj)
	{
		MappingInfo other = obj as MappingInfo;
		return Equals(other);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		int num = 0;
		num ^= CrawledPropset.GetHashCode();
		num ^= ManagedPid.GetHashCode();
		if (CrawledPropertyName != null)
		{
			num ^= CrawledPropertyName.GetHashCode();
		}
		num ^= SchemaId.GetHashCode();
		return num ^ MappingOrder.GetHashCode();
	}
}
