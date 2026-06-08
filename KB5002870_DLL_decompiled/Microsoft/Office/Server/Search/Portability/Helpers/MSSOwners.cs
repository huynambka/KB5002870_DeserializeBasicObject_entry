using System;
using System.Data.Linq;
using System.Data.Linq.Mapping;
using System.Linq;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Portability.Helpers;

[Table]
internal sealed class MSSOwners
{
	[Column(IsPrimaryKey = true, CanBeNull = false)]
	internal Guid Id { get; set; }

	[Column(CanBeNull = true)]
	internal Guid? FarmId { get; set; }

	[Column(CanBeNull = true)]
	internal Guid? TenantId { get; set; }

	[Column(CanBeNull = true)]
	internal Guid? SiteCollectionId { get; set; }

	[Column(CanBeNull = true)]
	internal Guid? SiteId { get; set; }

	[Column]
	internal bool DisableInheritance { get; set; }

	[Column]
	internal DateTime LastModified { get; set; }

	internal SearchObjectOwner CreateSearchObjectOwner()
	{
		return new SearchObjectOwner(SiteId.GetValueOrDefault(), SiteCollectionId.GetValueOrDefault(), TenantId.GetValueOrDefault(), FarmId.GetValueOrDefault());
	}

	internal static void RemoveTenant(string settingsDbConnectionString, Guid siteCollectionId)
	{
		using DataContext dataContext = new DataContext(settingsDbConnectionString);
		Table<MSSOwners> table = dataContext.GetTable<MSSOwners>();
		IQueryable<MSSOwners> entities = table.Where((MSSOwners owner) => owner.SiteCollectionId.GetValueOrDefault() == siteCollectionId);
		table.DeleteAllOnSubmit(entities);
	}
}
