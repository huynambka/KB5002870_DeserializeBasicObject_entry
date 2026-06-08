using System;
using System.Net;

namespace Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;

public interface IHttpResponseData
{
	string ResponseContent { get; }

	string ReasonPhrase { get; }

	DateTime StartTimeUtc { get; }

	DateTime EndTimeUtc { get; }

	HttpStatusCode Status { get; }

	string ResponseHeaders { get; }

	Exception FileSyncException { get; }

	Uri SyncSvcUrl { get; }
}
