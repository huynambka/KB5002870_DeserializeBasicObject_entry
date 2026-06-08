using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;

public interface IFileSyncResponse
{
	FileSyncResponseType ResponseType { get; }

	TimeSpan Latency { get; }

	Uri NewSyncSvcUrl { get; }

	string Content { get; }

	ISyncFileEnvelope Envelope { get; }

	IEnumerable<IHttpResponseData> IndividualHttpResponses { get; }

	Exception FileParseException { get; }
}
