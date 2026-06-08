using System;
using System.Globalization;

namespace Microsoft.SharePoint.Administration;

internal struct SPSiteMigrationFailureEntry
{
	public string MigrationException;

	public Guid SiteId;

	public string SiteUrl;

	public DateTime TimeStamp;

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "SPSiteMigrationFailureEntry. Time: '{0}', URL: '{1}', ID: '{2}', Exception: '{3}'.", TimeStamp.ToString(), SiteUrl, SiteId.ToString(), MigrationException);
	}
}
