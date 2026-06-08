namespace Cobalt;

public class StreamStorageConfig
{
	public static readonly StreamStorageConfig Default = new StreamStorageConfig();

	public ulong ReadPrefetchGranularityInBytes { get; private set; }

	public StreamStorageConfig(ulong? readPrefetchGranularity = null)
	{
		ReadPrefetchGranularityInBytes = readPrefetchGranularity ?? 1048576;
	}
}
