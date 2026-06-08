using System;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

internal sealed class WordBreakerOnDemandPool : ComInstanceOnDemandPool<WordBreaker>
{
	private const int MinTicksBetweenMonitoringEvent = 100;

	private int lastMonitoringEventSent = Environment.TickCount;

	internal WordBreakerInfo Info => (WordBreakerInfo)base.Configuration;

	internal long TotalCountOfTokenizeCalls { get; private set; }

	internal long TotalCountOfTokens { get; private set; }

	internal long TotalCountOfAltTokens { get; private set; }

	internal long GreatestNumberOfTokensPerRun { get; private set; }

	internal long TotalCountOfTextProcessed { get; private set; }

	internal long LargestTextProcessedPerRun { get; private set; }

	internal long TotalCountOfTextInput { get; private set; }

	internal long AccumulativeTime { get; private set; }

	internal long TotalNumberOfProcessedDocuments { get; private set; }

	internal long TotalNumberOfTimeOutDocuments { get; private set; }

	internal long TotalNumberOfTruncatedFields { get; private set; }

	internal long TotalNumberOfInternalErrors { get; private set; }

	internal WordBreakerOnDemandPool(WordBreakerInfo config, string location)
		: base((IComResource<WordBreaker>)config)
	{
		base.Location = location;
	}

	internal new WordBreaker Get()
	{
		WordBreaker wordBreaker = base.Get();
		wordBreaker?.NewLap();
		return wordBreaker;
	}

	protected override void LoadAndInitializeFailed()
	{
		ULSEvent.eventLinguisticsFailedToLoadAWordBreaker.Send(ULS.LogSourceName, Info.Language, Info.DllFileName, Info.ClsId, Info.CustomizationInfo, base.NumberOfExistingInstances, base.TotalFailedInits);
		WordBreakerService.Instance.SendMonitoringEvent(Info.Language);
	}

	protected override void LoadAndInitializeSucceeded(int numberOrFailures)
	{
		ULSEvent.eventLinguisticsSuccessfullyLoadedAWordBreaker.Send(ULS.LogSourceName, Info.Language, Info.CustomizationInfo, base.NumberOfExistingInstances, base.TotalFailedInits);
	}

	internal new void Return(WordBreaker breaker)
	{
		lock (this)
		{
			TotalCountOfTokenizeCalls += breaker.LapCountOfTokenizeCalls;
			TotalCountOfTokens += breaker.LapCountOfTokens;
			GreatestNumberOfTokensPerRun += Math.Max(GreatestNumberOfTokensPerRun, breaker.LapGreatestNumberOfTokens);
			TotalCountOfAltTokens += breaker.LapCountOfAltTokens;
			TotalCountOfTextProcessed += breaker.LapCountOfTextProcessed;
			LargestTextProcessedPerRun += Math.Max(LargestTextProcessedPerRun, breaker.LapLargestTextProcessed);
			TotalCountOfTextInput += breaker.LapCountOfTextInput;
			AccumulativeTime += breaker.LapAccumulativeTime;
			TotalNumberOfProcessedDocuments += breaker.LastCountOfDocuments;
			TotalNumberOfTimeOutDocuments += breaker.LastCountOfTimedOutDocuments;
			TotalNumberOfTruncatedFields += breaker.LastCountOfTruncatedFields;
			TotalNumberOfInternalErrors += breaker.LastCountOfInternalErrors;
		}
		base.Return(breaker);
	}

	internal void SendMonitoringEvent(bool ignoreThrottling = false)
	{
		int tickCount = Environment.TickCount;
		if (ignoreThrottling || lastMonitoringEventSent > tickCount || tickCount - lastMonitoringEventSent > 100)
		{
			ULSEvent.eventLinguisticsWordBreakerServiceMonitoring.Send(ULS.LogSourceName, WordBreakerService.Instance.ServiceId, Info.Language, (!base.InitializationFailed) ? ((short)1) : ((short)0), base.NumberOfExistingInstances, base.TotalFailedInits, TotalNumberOfProcessedDocuments, TotalNumberOfTimeOutDocuments, TotalNumberOfTruncatedFields, TotalNumberOfInternalErrors, TotalCountOfTokenizeCalls, TotalCountOfTextInput, TotalCountOfTextProcessed, TotalCountOfTokens, TotalCountOfAltTokens, AccumulativeTime);
			lastMonitoringEventSent = tickCount;
		}
	}
}
