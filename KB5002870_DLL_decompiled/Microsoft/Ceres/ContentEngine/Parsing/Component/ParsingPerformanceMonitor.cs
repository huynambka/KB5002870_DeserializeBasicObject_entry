using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.Common.Utils.Diagnostics;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.DocParsing.Runtime.Client;

namespace Microsoft.Ceres.ContentEngine.Parsing.Component;

internal class ParsingPerformanceMonitor : IParsingPerformanceMonitor
{
	private sealed class CounterSet
	{
		public Counter AverageParsingTime { get; private set; }

		public Counter ParsedDocuments { get; private set; }

		public Counter ParsedDocumentsPerSecond { get; private set; }

		public Counter PartaillyParsedDocuments { get; private set; }

		public Counter TotalParsingTime { get; private set; }

		public Counter FailureDocuments { get; private set; }

		public Counter ParsedDocuementsCompund { get; private set; }

		public Counter FailedDocumentsCompund { get; private set; }

		public CounterSet(Counter averageParsingTime, Counter parsedDocuments, Counter parsedDocumentsPerSecond, Counter partiallyParsedDocuments, Counter totalParsingTime, Counter failureDocuments, Counter parsedDocuementsCompund, Counter failedDocumentsCompund)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			AverageParsingTime = averageParsingTime;
			ParsedDocuments = parsedDocuments;
			ParsedDocumentsPerSecond = parsedDocumentsPerSecond;
			PartaillyParsedDocuments = partiallyParsedDocuments;
			TotalParsingTime = totalParsingTime;
			FailureDocuments = failureDocuments;
			ParsedDocuementsCompund = parsedDocuementsCompund;
			FailedDocumentsCompund = failedDocumentsCompund;
		}
	}

	private static readonly IDictionary<FormatHandlerType, CounterSet> formatHandlerCounters;

	private static ParsingPerformanceMonitor instance;

	public static ParsingPerformanceMonitor Instance => instance;

	static ParsingPerformanceMonitor()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		instance = new ParsingPerformanceMonitor();
		formatHandlerCounters = new Dictionary<FormatHandlerType, CounterSet>();
		foreach (FormatHandlerType value2 in Enum.GetValues(typeof(FormatHandlerType)))
		{
			if ((int)value2 != 0)
			{
				CounterSet value = new CounterSet((Counter)226, (Counter)221, (Counter)223, (Counter)225, (Counter)224, (Counter)222, (Counter)228, (Counter)229);
				formatHandlerCounters.Add(value2, value);
			}
		}
	}

	private ParsingPerformanceMonitor()
	{
	}

	public void SessionCreated(Guid sessionId)
	{
		ParsingComponent.IncrementCounter((Counter)188);
	}

	public void SessionClosed(Guid sessionId)
	{
		ParsingComponent.DecrementCounter((Counter)188);
	}

	public void SandboxWorkerFailedToRestart(int workerId, int remainingWorkersInPool)
	{
		if (ULSEvent.eventSearch_ParserServerWorkerFailedToRestart != null)
		{
			ULS.SendMappedEventTag(3688466u, (ULSEventBase)(object)ULSEvent.eventSearch_ParserServerWorkerFailedToRestart, new object[3]
			{
				ULS.LogSourceName,
				workerId.ToString(CultureInfo.InvariantCulture),
				remainingWorkersInPool.ToString(CultureInfo.InvariantCulture)
			});
		}
		ParsingComponent.IncrementCounter((Counter)210);
	}

	public void NoMoreParserServerWorkers()
	{
		if (ULSEvent.eventSearch_NoMoreParserServerWorkersAvailable != null)
		{
			ULS.SendMappedEventTag(3688467u, (ULSEventBase)(object)ULSEvent.eventSearch_NoMoreParserServerWorkersAvailable, new object[1] { ULS.LogSourceName });
		}
	}

	public void WorkerRequested()
	{
		ParsingComponent.IncrementCounter((Counter)211);
	}

	public void WorkerCheckedOut(int workerId, long waitingTime)
	{
		if (workerId != -1)
		{
			ParsingComponent.IncrementCounter((Counter)209);
		}
		ParsingComponent.DecrementCounter((Counter)211);
		ParsingComponent.IncrementCounterAndBase((Counter)212, waitingTime, 1L);
	}

	public void WorkerCheckedIn(int workerId)
	{
		ParsingComponent.DecrementCounter((Counter)209);
	}

	public void IncrementOrphanTasks()
	{
		ParsingComponent.IncrementCounter((Counter)213);
	}

	public void DecrementOrphanTasks()
	{
		ParsingComponent.DecrementCounter((Counter)213);
	}

	public static void NewRequest(Guid sessionId)
	{
		ParsingComponent.IncrementCounter((Counter)198, (Counter)197);
	}

	public static void DocumentParsed(Guid sessionId, long inputSize, long outputSize, long processingTime, string formatId, FormatHandlerType formatHandlerType, bool sandboxed, bool compound, int embeddedCount, ParsingStatus parsingStatus, bool partiallyProcessingEnabled)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Invalid comparison between Unknown and I4
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Invalid comparison between Unknown and I4
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected I4, but got Unknown
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected I4, but got Unknown
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Expected I4, but got Unknown
		if ((int)parsingStatus == 1)
		{
			ParsingComponent.IncrementCounter((Counter)194);
		}
		if (!partiallyProcessingEnabled && ((int)parsingStatus == 3 || (int)parsingStatus == 1))
		{
			ParsingError(formatHandlerType, formatId, partiallyProcessedEnabled: false, compound, embeddedCount);
			return;
		}
		long value = 10000 * processingTime;
		ParsingComponent.IncrementCounter((Counter)201, outputSize / 2);
		ParsingComponent.IncrementCounterAndBase((Counter)202, outputSize, inputSize);
		ParsingComponent.IncrementCounterAndBase((Counter)203, processingTime, 1L);
		ParsingComponent.IncrementCounter((Counter)204);
		ParsingComponent.IncrementCounter((Counter)199, (Counter)205);
		if (compound)
		{
			ParsingComponent.IncrementCounter((Counter)214);
			ParsingComponent.IncrementCounterAndBase((Counter)218, value, 1L);
			ParsingComponent.IncrementCounterAndBase((Counter)220, embeddedCount, 1L);
			if ((int)parsingStatus == 4)
			{
				ParsingComponent.IncrementCounterAndBase((Counter)219, 1L, 1L);
			}
			else
			{
				ParsingComponent.IncrementBase((Counter)219, 1L);
			}
		}
		if (sandboxed)
		{
			ParsingComponent.IncrementCounter((Counter)207, processingTime);
			ParsingComponent.IncrementCounterAndBase((Counter)206, processingTime, 1L);
			ParsingComponent.IncrementCounter((Counter)208);
		}
		if ((int)formatHandlerType != 0 && formatHandlerCounters.ContainsKey(formatHandlerType) && ParsingComponent.FormatHandlerPerfCounterMap.TryGetValue(formatHandlerType, out var value2))
		{
			value2.Increment(formatHandlerCounters[formatHandlerType].TotalParsingTime, processingTime);
			value2.Increment(formatHandlerCounters[formatHandlerType].AverageParsingTime, processingTime, 1L);
			value2.Increment((Counter[])(object)new Counter[2]
			{
				(Counter)(int)formatHandlerCounters[formatHandlerType].ParsedDocuments,
				(Counter)(int)formatHandlerCounters[formatHandlerType].ParsedDocumentsPerSecond
			});
			if (compound)
			{
				value2.Increment((Counter[])(object)new Counter[1] { (Counter)(int)formatHandlerCounters[formatHandlerType].ParsedDocuementsCompund });
			}
		}
		if (outputSize == 0)
		{
			ParsingComponent.IncrementCounter((Counter)196);
		}
		if ((int)parsingStatus == 1 || (int)parsingStatus == 3)
		{
			DocumentPartiallyProcessed(formatHandlerType, compound);
		}
	}

	public static void InitializationError(string formatId, string message, FormatHandlerType formatHandlerType, bool enablePartiallyProcessing)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (ULSEvent.eventSearch_FormatHandlerFailedToStart != null)
		{
			ULS.SendMappedEventTag(3688468u, (ULSEventBase)(object)ULSEvent.eventSearch_FormatHandlerFailedToStart, new object[3]
			{
				ULS.LogSourceName,
				formatId,
				message
			});
		}
		ParsingComponent.IncrementCounter((Counter)195);
		ParsingError(formatHandlerType, formatId, enablePartiallyProcessing, compound: false, 0);
	}

	public static void ParsingError(FormatHandlerType formatHandlerType, string formatId, bool partiallyProcessedEnabled, bool compound, int embeddedCount)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected I4, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected I4, but got Unknown
		if (partiallyProcessedEnabled)
		{
			DocumentPartiallyProcessed(formatHandlerType, compound);
		}
		if ((int)formatHandlerType == 0)
		{
			if (string.IsNullOrEmpty(formatId))
			{
				ParsingComponent.IncrementCounter((Counter)192);
				GeneralParsingError(compound);
			}
			else
			{
				formatHandlerType = (FormatHandlerType)0;
				UnsupportedFormat(partiallyProcessedEnabled: false, compound);
			}
			return;
		}
		ParsingComponent.IncrementCounter((Counter)190);
		if (ParsingComponent.FormatHandlerPerfCounterMap.TryGetValue(formatHandlerType, out var value))
		{
			value.Increment((Counter[])(object)new Counter[1] { (Counter)(int)formatHandlerCounters[formatHandlerType].FailureDocuments });
			if (compound)
			{
				value.Increment((Counter[])(object)new Counter[1] { (Counter)(int)formatHandlerCounters[formatHandlerType].FailedDocumentsCompund });
				ParsingComponent.IncrementCounterAndBase((Counter)220, embeddedCount, 1L);
			}
		}
		GeneralParsingError(compound);
	}

	public static void UnsupportedFormat(bool partiallyProcessedEnabled, bool compound)
	{
		if (partiallyProcessedEnabled)
		{
			DocumentPartiallyProcessed((FormatHandlerType)0, compound);
		}
		ParsingComponent.IncrementCounter((Counter)191);
		GeneralParsingError(compound);
	}

	public static void UnknownFormat(bool partiallyProcessedEnabled, bool compound)
	{
		if (partiallyProcessedEnabled)
		{
			DocumentPartiallyProcessed((FormatHandlerType)0, compound);
		}
		GeneralParsingError(compound);
	}

	public static void ParsingTimeout(FormatHandlerType formatHandlerType, string formatId, bool compound, int embeddedCount)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		ParsingComponent.IncrementCounter((Counter)193);
		if (compound)
		{
			ParsingComponent.IncrementCounter((Counter)215);
		}
		ParsingError(formatHandlerType, formatId, partiallyProcessedEnabled: false, compound, embeddedCount);
	}

	private static void GeneralParsingError(bool compound)
	{
		ParsingComponent.IncrementCounter((Counter)189);
		if (compound)
		{
			ParsingComponent.IncrementCounter((Counter)216);
		}
	}

	private static void DocumentPartiallyProcessed(FormatHandlerType formatHandlerType, bool compound)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected I4, but got Unknown
		ParsingComponent.IncrementCounter((Counter)200);
		if (compound)
		{
			ParsingComponent.IncrementCounter((Counter)217);
		}
		if ((int)formatHandlerType != 0 && ParsingComponent.FormatHandlerPerfCounterMap.TryGetValue(formatHandlerType, out var value))
		{
			value.Increment((Counter[])(object)new Counter[1] { (Counter)(int)formatHandlerCounters[formatHandlerType].PartaillyParsedDocuments });
		}
	}
}
