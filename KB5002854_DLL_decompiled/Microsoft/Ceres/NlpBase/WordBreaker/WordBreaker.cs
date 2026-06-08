using System;
using System.Globalization;
using System.IO;
using System.Runtime.Remoting.Proxies;
using Microsoft.Ceres.Common.Utils.Com;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.NlpBase.WordBreaker.Interfaces;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

internal sealed class WordBreaker
{
	private ComObject comObject;

	private IWordBreaker wordBreaker1;

	private IWordBreaker2 wordBreaker2;

	private readonly bool isWb2;

	internal bool IsForQueryTokenizationUseOnly { get; private set; }

	internal string Description { get; private set; }

	internal long TotalBreakText { get; private set; }

	internal long TotalLegacyBreakText { get; private set; }

	internal long LapCountOfTokenizeCalls { get; private set; }

	internal long LapCountOfTokens { get; private set; }

	internal long LapGreatestNumberOfTokens { get; private set; }

	internal long LapCountOfAltTokens { get; private set; }

	internal long LapCountOfTextProcessed { get; private set; }

	internal long LapLargestTextProcessed { get; private set; }

	internal long LapCountOfTextInput { get; private set; }

	internal long LapAccumulativeTime { get; private set; }

	internal int LastProcessingTime { get; private set; }

	internal int LastProcessedInput { get; private set; }

	internal int LastOnTokenCalls { get; private set; }

	internal int LastCountOfDocuments { get; set; }

	internal int LastCountOfTimedOutDocuments { get; set; }

	internal int LastCountOfTruncatedFields { get; set; }

	internal int LastCountOfInternalErrors { get; set; }

	internal WordBreaker(WordBreakerInfo config, string path, WordBreakerInfo.Logger logger)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		try
		{
			if (config.IsWb2)
			{
				isWb2 = true;
				comObject = ComLoader.CreateProxyInstanceFromDll<IWordBreaker2>(Path.Combine(path, config.DllFileName), config.ClassId, config.Iid, new LogCallback(logger.Log));
				wordBreaker2 = ((RealProxy)(object)comObject).GetTransparentProxy() as IWordBreaker2;
			}
			else
			{
				isWb2 = false;
				comObject = ComLoader.CreateProxyInstanceFromDll<IWordBreaker>(Path.Combine(path, config.DllFileName), config.ClassId, config.Iid, new LogCallback(logger.Log));
				wordBreaker1 = ((RealProxy)(object)comObject).GetTransparentProxy() as IWordBreaker;
			}
		}
		catch (Exception ex)
		{
			throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Failed to load {0}, ClassId:{1} IID:{2} from path {3}.", config.InterfaceName, config.ClassId, config.Iid, path), ex);
		}
		Description = string.Format(CultureInfo.InvariantCulture, "{0} ({1})", new object[2] { config.InterfaceName, config.ClassId });
	}

	internal WordBreaker(IWordBreaker instance, string interfaceName)
	{
		comObject = null;
		isWb2 = false;
		wordBreaker1 = instance;
		Description = string.Format(CultureInfo.InvariantCulture, "Mock WB {0}", new object[1] { interfaceName });
	}

	internal void Dispose()
	{
		if (comObject != null)
		{
			comObject.Dispose();
		}
		comObject = null;
		wordBreaker1 = null;
		wordBreaker2 = null;
	}

	internal void Init(bool query, uint maxTokenSize, uint typeOutputMask, out bool license)
	{
		if (isWb2)
		{
			wordBreaker2.Init(query, maxTokenSize, typeOutputMask, out license);
		}
		else
		{
			wordBreaker1.Init(query, maxTokenSize, out license);
		}
		IsForQueryTokenizationUseOnly = query;
	}

	internal void BreakText(ref TextSource textSource, WordBreakerTokenAdapter adapter)
	{
		TotalBreakText++;
		int tickCount = Environment.TickCount;
		try
		{
			if (isWb2)
			{
				wordBreaker2.BreakText(ref textSource, adapter, adapter);
			}
			else
			{
				wordBreaker1.BreakText(ref textSource, adapter, adapter);
			}
		}
		finally
		{
			int timeSpent = TickDifference(tickCount, Environment.TickCount);
			SetStatistics(adapter.LastRunsAltTokenCount, adapter.LastRunsTokensSuccessfullyAdded, adapter.LastRunsTextProcessed, timeSpent);
		}
	}

	internal void BreakText(ref TextSource textSource, WordBreakerAdapter adapter)
	{
		TotalLegacyBreakText = TotalBreakText + 1;
		if (isWb2)
		{
			wordBreaker2.BreakText(ref textSource, adapter, adapter);
		}
		else
		{
			wordBreaker1.BreakText(ref textSource, adapter, adapter);
		}
		adapter.ReThrowOutOfMemoryException();
	}

	private void SetStatistics(int tokenCount, int alttokenCount, int textProcessed, int timeSpent)
	{
		LastOnTokenCalls = tokenCount + alttokenCount;
		LastProcessedInput = textProcessed;
		LastProcessingTime = timeSpent;
		LapCountOfTokenizeCalls++;
		LapCountOfTokens += tokenCount;
		LapGreatestNumberOfTokens = Math.Max(LapGreatestNumberOfTokens, tokenCount);
		LapCountOfAltTokens += alttokenCount;
		LapCountOfTextProcessed += textProcessed;
		LapAccumulativeTime += timeSpent;
	}

	internal void SetInputLength(int inputLength)
	{
		LapLargestTextProcessed = Math.Max(LapLargestTextProcessed, inputLength);
		LapCountOfTextInput += inputLength;
	}

	internal void NewLap()
	{
		LapCountOfTokenizeCalls = 0L;
		LapCountOfTokens = 0L;
		LapGreatestNumberOfTokens = 0L;
		LapCountOfAltTokens = 0L;
		LapCountOfTextProcessed = 0L;
		LapLargestTextProcessed = 0L;
		LapCountOfTextInput = 0L;
		LapAccumulativeTime = 0L;
		LastCountOfDocuments = 0;
		LastCountOfTimedOutDocuments = 0;
		LastCountOfTruncatedFields = 0;
		LastCountOfInternalErrors = 0;
	}

	internal static int TickDifference(int startTicks, int endTicks)
	{
		if (startTicks > endTicks)
		{
			return int.MaxValue - startTicks + (endTicks - int.MinValue);
		}
		return endTicks - startTicks;
	}
}
