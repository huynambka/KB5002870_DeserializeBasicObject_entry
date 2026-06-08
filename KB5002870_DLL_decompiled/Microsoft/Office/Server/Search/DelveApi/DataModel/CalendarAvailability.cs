using System;
using System.Net;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public sealed class CalendarAvailability : IVersionable<CalendarAvailability>
{
	[DataMember]
	public DelveLegacyFreeBusyStatus FreeBusyStatus { get; set; }

	[DataMember]
	public DateTimeOffset StartTime { get; set; }

	[DataMember]
	public DateTimeOffset EndTime { get; set; }

	public CalendarAvailability ToVersion(int version)
	{
		if (version == 1)
		{
			return this;
		}
		throw new MiddleTierException(DelveApiErrorCode.UnsupportedVersionRequested, "Unsupported version requested.", HttpStatusCode.NotAcceptable);
	}
}
