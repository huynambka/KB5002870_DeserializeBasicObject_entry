using System;
using System.Net;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

public sealed class OutOfOfficeStatus : IVersionable<OutOfOfficeStatus>
{
	public OutOfOfficeStateType OutOfOfficeState { get; set; }

	public ExternalAudienceType ExternalAudience { get; set; }

	public DateTimeOffset? DurationStartTimeUtc { get; set; }

	public DateTimeOffset? DurationEndTimeUtc { get; set; }

	public string InternalReplyMessage { get; set; }

	public string ExternalReplyMessage { get; set; }

	public OutOfOfficeStatus ToVersion(int version)
	{
		if (version >= 1 && version <= 1)
		{
			return this;
		}
		throw new MiddleTierException(DelveApiErrorCode.UnsupportedVersionRequested, "Unsupported version requested.", HttpStatusCode.NotAcceptable);
	}
}
