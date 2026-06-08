using System;

namespace Microsoft.Office.Server.Search.Monitoring;

public sealed class WordBreakerMonitoringDataBuffer : DataBuffer
{
	internal string NodeName;

	internal Guid ServiceId;

	internal string Language;

	internal int InstanceCount;

	internal int FailedInstanceCount;

	internal bool SuccessfullyLoaded;

	internal long PartiallyProcessedTimeOut;

	internal long PartiallyProcessedThreshold;

	internal long DocumentsProcessed;

	internal long TokenizeRuns;

	internal long InputCharacters;

	internal long ProcessedCharacters;

	internal long TokensProduced;

	internal long AltTokensProduced;

	internal long AveDuration;

	public WordBreakerMonitoringDataBuffer()
	{
		NodeName = (Language = string.Empty);
	}
}
