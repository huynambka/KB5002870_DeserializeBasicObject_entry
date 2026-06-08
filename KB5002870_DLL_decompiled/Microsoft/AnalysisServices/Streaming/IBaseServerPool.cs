using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Streaming;

internal interface IBaseServerPool : IDisposable
{
	IDatabaseFactory DatabaseFactory { get; }

	ICollection<string> Servers { get; set; }

	string ClientCertificateThumbprint { get; set; }

	void Initialize(Guid serviceId);
}
