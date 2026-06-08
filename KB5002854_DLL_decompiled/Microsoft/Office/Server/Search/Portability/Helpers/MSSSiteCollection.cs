using System;
using System.Data.Linq.Mapping;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Portability.Helpers;

[Table]
public class MSSSiteCollection
{
	[Column(DbType = "UniqueIdentifier NOT NULL", IsPrimaryKey = true)]
	public Guid SiteCollectionId { get; set; }

	[Column(DbType = "Int NOT NULL")]
	public int SchemaId { get; set; }

	[Column(DbType = "UniqueIdentifier NOT NULL")]
	public Guid TenantId { get; set; }

	internal SearchObjectOwner CreateSearchObjectOwner()
	{
		return new SearchObjectOwner(Guid.Empty, SiteCollectionId, TenantId, SearchObjectOwner.LocalSPFarmId);
	}
}
