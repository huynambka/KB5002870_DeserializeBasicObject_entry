using System;
using System.Data.SqlClient;

namespace Microsoft.SharePoint.Administration;

internal class SPPreviewSiteRequest
{
	private enum Fields
	{
		SiteId,
		RequestDate,
		LastProcessDate,
		Status,
		RetryCount,
		RequestUpgrade,
		SiteSubscriptionId,
		EvalSiteId,
		DestinationDbId,
		SendEmail
	}

	public Guid SiteId { get; set; }

	public DateTime RequestDate { get; set; }

	public DateTime LastProcessDate { get; set; }

	public PreviewSiteRequestStatus Status { get; set; }

	public int RetryCount { get; set; }

	public bool RequestUpgrade { get; set; }

	public Guid SiteSubscriptionId { get; set; }

	public Guid EvalSiteId { get; set; }

	public Guid DestinationDatabaseId { get; set; }

	public bool SendEmail { get; set; }

	public SPPreviewSiteRequest()
	{
	}

	public SPPreviewSiteRequest(SqlDataReader rdr)
	{
		SiteId = rdr.GetGuid(0);
		RequestDate = rdr.GetDateTime(1);
		LastProcessDate = rdr.GetDateTime(2);
		Status = (PreviewSiteRequestStatus)rdr.GetByte(3);
		RetryCount = rdr.GetInt32(4);
		RequestUpgrade = rdr.GetBoolean(5);
		SiteSubscriptionId = (rdr.IsDBNull(6) ? Guid.Empty : rdr.GetGuid(6));
		EvalSiteId = (rdr.IsDBNull(7) ? Guid.Empty : rdr.GetGuid(7));
		DestinationDatabaseId = (rdr.IsDBNull(8) ? Guid.Empty : rdr.GetGuid(8));
		SendEmail = rdr.GetBoolean(9);
	}
}
