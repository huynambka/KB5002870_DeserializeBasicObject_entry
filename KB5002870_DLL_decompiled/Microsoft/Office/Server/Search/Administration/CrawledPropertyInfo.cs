using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CrawledPropertyInfo : BaseInfo, IEquatable<CrawledPropertyInfo>
{
	[DataMember]
	public List<string> Samples { get; set; }

	[DataMember]
	public bool IsMappedToContents { get; set; }

	[DataMember]
	public Guid Propset { get; set; }

	[DataMember]
	public int SchemaId { get; set; }

	[DataMember]
	public string CategoryName { get; set; }

	[DataMember]
	public bool IsNameEnum { get; set; }

	[DataMember]
	public bool IsImplicit { get; set; }

	[DataMember]
	public List<ManagedPropertyInfo> MappedManagedProperties { get; set; }

	public CrawledPropertyInfo()
	{
		MappedManagedProperties = new List<ManagedPropertyInfo>();
	}

	internal CrawledPropertyInfo(CrawledProperty cProp, IEnumerable samples = null, IEnumerable mappedManagedProperties = null)
	{
		if (cProp == null)
		{
			throw new ArgumentNullException("cProp");
		}
		CategoryName = cProp.CategoryName;
		Name = cProp.Name;
		Propset = cProp.Propset;
		SchemaId = cProp.SchemaId;
		IsMappedToContents = cProp.IsMappedToContents;
		IsNameEnum = cProp.IsNameEnum;
		MappedManagedProperties = new List<ManagedPropertyInfo>();
		Samples = new List<string>();
		if (samples != null)
		{
			foreach (object sample in samples)
			{
				if (sample is string item)
				{
					Samples.Add(item);
				}
			}
		}
		if (mappedManagedProperties == null)
		{
			return;
		}
		foreach (object mappedManagedProperty in mappedManagedProperties)
		{
			if (mappedManagedProperty is ManagedProperty managedProperty)
			{
				MappedManagedProperties.Add(new ManagedPropertyInfo(managedProperty));
			}
		}
	}

	internal void FillBackendCrawledProperty(ref CrawledProperty cProp)
	{
		cProp.IsMappedToContents = IsMappedToContents;
	}

	public bool HasChanged(CrawledProperty cProp)
	{
		if (cProp == null)
		{
			throw new ArgumentNullException("cProp");
		}
		return cProp.IsMappedToContents != IsMappedToContents;
	}

	public bool Equals(CrawledPropertyInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (string.Equals(Name, other.Name, StringComparison.CurrentCulture) && Propset.Equals(other.Propset) && SchemaId.Equals(other.SchemaId) && string.Equals(CategoryName, other.CategoryName, StringComparison.CurrentCulture))
		{
			return IsNameEnum.Equals(other.IsNameEnum);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as ManagedPropertyInfo);
	}

	public override int GetHashCode()
	{
		int num = 0;
		num ^= ((Name != null) ? Name.GetHashCode() : 0);
		num ^= IsMappedToContents.GetHashCode();
		num ^= Propset.GetHashCode();
		num ^= SchemaId.GetHashCode();
		num ^= ((CategoryName != null) ? CategoryName.GetHashCode() : 0);
		return num ^ IsNameEnum.GetHashCode();
	}
}
