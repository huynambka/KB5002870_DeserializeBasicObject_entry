using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class AuxCrawlDatabaseInfo
{
	private Guid databaseGuid;

	private int numOfDocs;

	public Guid DatabaseGuid
	{
		get
		{
			return databaseGuid;
		}
		set
		{
			if (value == Guid.Empty)
			{
				ULS.SendTraceTag(1684812917u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "AuxCrawlDatabaseInfo::DatabaseGUID input guid is the null guid");
				throw new ArgumentOutOfRangeException("value", value, string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.InvalidArgumentsgErrorText), new object[1] { "value" }));
			}
			databaseGuid = value;
		}
	}

	public int NumOfDocs
	{
		get
		{
			return numOfDocs;
		}
		set
		{
			if (value < 0)
			{
				ULS.SendTraceTag(1684812918u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "AuxCrawlDatabaseInfo::NumOfDocs numOfDocs<0");
				throw new ArgumentOutOfRangeException("value", value, string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.InvalidArgumentsgErrorText), new object[1] { "value" }));
			}
			numOfDocs = value;
		}
	}
}
