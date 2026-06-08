using System;

namespace Microsoft.SharePoint.Administration;

public sealed class SPWebQuery
{
	public Guid SiteIdStart { get; set; }

	public Guid WebIdStart { get; set; }

	internal SPContentDatabase ContentDatabase { get; set; }

	public SPWebQuery(SPContentDatabase db)
	{
		if (db == null)
		{
			throw new ArgumentNullException("db");
		}
		ContentDatabase = db;
	}

	public SPWebInfoCollection Execute()
	{
		return new SPWebInfoCollection(this);
	}
}
