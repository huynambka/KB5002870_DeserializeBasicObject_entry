using System;
using System.Collections.Generic;

namespace AbsBlobStore;

public class ProbeResult
{
	public Guid RequestId { get; private set; }

	public IList<ContainerLatencyResult> ContainerLatencies { get; private set; }

	public object RuntimeConfig { get; private set; }

	public ProbeResult(Guid requestId, IList<ContainerLatencyResult> containerLatencies, AbsHostRuntimeReadOnlyConfig runtimeConfig)
	{
		RequestId = requestId;
		ContainerLatencies = containerLatencies;
		RuntimeConfig = runtimeConfig?.LogObject;
	}
}
