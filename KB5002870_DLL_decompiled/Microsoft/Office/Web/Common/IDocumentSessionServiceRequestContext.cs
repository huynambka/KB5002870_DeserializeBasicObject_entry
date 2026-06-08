using System;
using System.IO;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public interface IDocumentSessionServiceRequestContext : IDisposable
{
	string ClusterId { get; }

	bool DocumentSessionEnabled { get; }

	string DocumentSessionServiceMachineId { get; }

	string DocumentSessionId { get; }

	string ServiceUri { get; }

	bool CanUseDocumentSessionForPartition(Guid partition);

	Stream ExecuteRequest(BaseDocument baseDoc, Stream requestStream);
}
