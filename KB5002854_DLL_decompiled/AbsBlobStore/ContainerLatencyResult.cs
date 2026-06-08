using System;

namespace AbsBlobStore;

public class ContainerLatencyResult
{
	public string ContainerType { get; set; }

	public string ContainerPath { get; set; }

	public LatencyResult ReadResult { get; set; }

	public LatencyResult WriteResult { get; set; }

	public DateTime SASExpiration { get; set; }

	public string SASServiceVersion { get; set; }
}
