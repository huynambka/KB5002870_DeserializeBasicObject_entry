using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CategoryInfo : BaseInfo
{
	[DataMember]
	public int CrawledPropertyCount { get; set; }

	[DataMember]
	public bool MapToContents { get; set; }

	[DataMember]
	public bool AutoCreateNewManagedProperties { get; set; }

	[DataMember]
	public bool FullTextQueriable { get; set; }

	[DataMember]
	public bool Queryable { get; set; }

	[DataMember]
	public bool Retrievable { get; set; }

	[DataMember]
	public bool MultipleValues { get; set; }

	public CategoryInfo()
	{
	}

	internal CategoryInfo(Category cat)
	{
		if (cat == null)
		{
			throw new ArgumentNullException("cat");
		}
		Name = cat.Name;
		CrawledPropertyCount = cat.CrawledPropertyCount;
		MapToContents = cat.MapToContents;
		AutoCreateNewManagedProperties = cat.AutoCreateNewManagedProperties;
		FullTextQueriable = cat.FullTextQueriable;
		Queryable = cat.Queryable;
		Retrievable = cat.Retrievable;
		MultipleValues = cat.MultipleValues;
	}

	internal void FillBackendCategory(ref Category cat)
	{
		cat.Name = Name;
		cat.MapToContents = MapToContents;
		cat.AutoCreateNewManagedProperties = AutoCreateNewManagedProperties;
		cat.FullTextQueriable = FullTextQueriable;
		cat.Queryable = Queryable;
		cat.Retrievable = Retrievable;
		cat.MapToContents = MapToContents;
		cat.MultipleValues = MultipleValues;
	}
}
