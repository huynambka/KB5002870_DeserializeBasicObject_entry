using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.ServiceModel;
using Microsoft.Office.Server.Search.Analytics.SignalStore;

namespace Microsoft.Office.Server.Search.Analytics;

internal class InsertedSignalsLogSession
{
	internal const int MaxSignalSourceSize = 64;

	private readonly Stopwatch stopwatch;

	private readonly IInsertedSignalsLogger logger;

	private readonly InsertedSignalsLoggerData data;

	public InsertedSignalsLogSession(InsertionPoint insertionPoint, IEnumerable<AnalyticsSignal> signals, IInsertedSignalsLogger logger)
	{
		stopwatch = Stopwatch.StartNew();
		data = new InsertedSignalsLoggerData
		{
			InsertionPointValue = insertionPoint.ToString(),
			NumberOfSignals = 0,
			NumberOfCharactersInBatch = 0L,
			Exception = "",
			NumberOfWrittenSignals = 0,
			InsertionTime = DateTime.UtcNow,
			DurationInMilliseconds = 0L,
			IsClientError = false,
			SignalsSource = "",
			NumberOfDifferentUsers = 0
		};
		this.logger = logger;
		if (signals == null)
		{
			return;
		}
		foreach (AnalyticsSignal signal in signals)
		{
			data.NumberOfSignals++;
			data.NumberOfCharactersInBatch += GetNumberOfStringCharactersInSignal(signal);
		}
		data.SignalsSource = GetSignalsSource(signals);
		data.NumberOfDifferentUsers = (from signal in signals
			where signal.Actor != null && signal.Actor.Id != null
			group signal by signal.Actor.Id).Count();
	}

	private string GetSignalsSource(IEnumerable<AnalyticsSignal> signals)
	{
		foreach (AnalyticsSignal signal in signals)
		{
			if (signal.Source != null)
			{
				return (signal.Source.Length > 64) ? signal.Source.Substring(0, 64) : signal.Source;
			}
		}
		return "";
	}

	private long GetNumberOfStringCharactersInSignal(AnalyticsSignal signal)
	{
		long num = 0L;
		if (signal.Action != null)
		{
			num += GetNumberOfStringCharacters(signal.Action.ActionType);
			num += GetNumberOfStringCharactersInPropertyBag(signal.Action.Properties);
		}
		if (signal.Actor != null)
		{
			num += GetNumberOfStringCharacters(signal.Actor.Id);
			num += GetNumberOfStringCharactersInPropertyBag(signal.Actor.Properties);
		}
		if (signal.Item != null)
		{
			num += GetNumberOfStringCharacters(signal.Item.Id);
			num += GetNumberOfStringCharactersInPropertyBag(signal.Item.Properties);
		}
		if (signal.Source != null)
		{
			num += signal.Source.Length;
		}
		return num;
	}

	private long GetNumberOfStringCharacters(string theString)
	{
		if (theString == null)
		{
			return 0L;
		}
		return theString.Length;
	}

	private long GetNumberOfStringCharactersInPropertyBag(Dictionary<string, string> propertyBag)
	{
		if (propertyBag != null)
		{
			return propertyBag.Sum((KeyValuePair<string, string> property) => ((property.Key != null) ? property.Key.Length : 0) + ((property.Value != null) ? property.Value.Length : 0));
		}
		return 0L;
	}

	public void ReadException(Exception exception)
	{
		data.IsClientError = exception.Message.Contains("{B9B1C366-ADE3-44CE-BBE8-D5DECDE0C337}");
		if (exception is FaultException<ExceptionDetail> { Detail: not null } ex && ex.Detail.Type != null)
		{
			data.Exception = ex.Detail.Type;
		}
		else
		{
			data.Exception = exception.GetBaseException().GetType().ToString();
		}
	}

	public void ReadSignalStoreResult(SignalStoreResult result)
	{
		if (result.NumberOfInsertedSignals != null)
		{
			SignalStoreCountResult signalStoreCountResult = result.NumberOfInsertedSignals.FirstOrDefault();
			if (signalStoreCountResult != null)
			{
				data.NumberOfWrittenSignals = (int)signalStoreCountResult.Count;
			}
		}
	}

	public void Log()
	{
		stopwatch.Stop();
		data.NumberOfWrittenSignals = ((data.Exception.Length <= 0) ? data.NumberOfSignals : 0);
		data.DurationInMilliseconds = (long)stopwatch.Elapsed.TotalMilliseconds;
		logger.Log(data);
	}
}
