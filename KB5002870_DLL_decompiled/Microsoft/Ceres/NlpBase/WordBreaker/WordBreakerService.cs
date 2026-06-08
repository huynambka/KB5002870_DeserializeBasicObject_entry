using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Timers;
using Microsoft.Ceres.Common.Utils.Collections;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.Processing;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

public sealed class WordBreakerService
{
	private delegate int GetProperty(string code);

	internal const string DefaultFallBackLanguage = "en";

	internal const int MaximumFailedInitsBeforeAlert = 100;

	private const int TimerInterval = 180000;

	private const int QueueSize = 10;

	private const int WordBreakerAdapterBufferSize = 1000;

	private const int MaximumWaitTimeInMilliseconds = 5000;

	internal bool ReportedInitialStatusForFallBackLanguage;

	internal bool WaitingOnSuccessLoadingTheFallBackLanguage;

	private static WordBreakerService singleton;

	internal readonly Guid ServiceId = Guid.NewGuid();

	private static string wordBreakerPath;

	private static readonly object InstanceLock = new object();

	private readonly Dictionary<string, WordBreakerOnDemandPool> wordbreakers = new Dictionary<string, WordBreakerOnDemandPool>();

	private readonly System.Timers.Timer monitoringTimer = new System.Timers.Timer(180000.0);

	private readonly WordBreakerContext dummyContext = new WordBreakerContext();

	internal string FallBackLanguage { get; private set; }

	public static string WordBreakerPath
	{
		get
		{
			if (string.IsNullOrEmpty(wordBreakerPath))
			{
				WordBreakerPath = WordBreakerUtils.GetWordBreakerDLLLoadingPath();
			}
			return wordBreakerPath;
		}
		set
		{
			wordBreakerPath = value;
		}
	}

	[Obsolete("Use the static WordBreakerPath instead (mail lingdevs for help)")]
	public string WordBreakerLocation
	{
		get
		{
			return WordBreakerPath;
		}
		set
		{
			WordBreakerPath = value;
		}
	}

	public static WordBreakerService Instance
	{
		get
		{
			if (singleton == null)
			{
				lock (InstanceLock)
				{
					if (singleton == null)
					{
						singleton = new WordBreakerService();
					}
				}
			}
			return singleton;
		}
	}

	public int CounterOfTokenizeUsage { get; private set; }

	public int CounterOfLegacyTokenizeUsage { get; private set; }

	public int CounterOfTokenizeUsingFallBackDueToError { get; private set; }

	public int CounterOfTokenizeUsingFallBackInsteadOfRequestedLanguage { get; private set; }

	public ICollection<string> LoadedLanguages => wordbreakers.Keys;

	private WordBreakerService()
	{
		monitoringTimer.Elapsed += OnMonitoringTimerElapsed;
		monitoringTimer.Enabled = true;
		FallBackLanguage = "en";
		WordBreakerConfiguration.Initialize();
	}

	public WordBreakerContext CreateWordBreakerContext()
	{
		return new WordBreakerContext();
	}

	[Obsolete("Use the version without a logger instead; logging is done via ULS.")]
	public WordBreakerContext CreateWordBreakerContext(ILogWriter logger)
	{
		return new WordBreakerContext();
	}

	public WordBreakerContext CreateWordBreakerContext(IEvaluationContext evaluationContext)
	{
		if (evaluationContext == null)
		{
			throw new ArgumentNullException("evaluationContext");
		}
		return new WordBreakerContext();
	}

	private static string GetWordBreakerLanguage(string language, bool query)
	{
		return WordBreakerConfiguration.GetWordBreakerLanguage(language, Instance.FallBackLanguage, query);
	}

	public bool Tokenize(WordBreakerContext context, TextReader reader, string requestedLanguage, bool queryTokenize, IWordBreakerConsumer consumer)
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		if (context == null)
		{
			throw new ArgumentNullException("context", "The WordBreakerContext parameter cannot be null: create one using CreateWordBreakerContext!");
		}
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		if (consumer == null)
		{
			throw new ArgumentNullException("consumer");
		}
		string wordBreakerLanguage = GetWordBreakerLanguage(requestedLanguage, queryTokenize);
		if (wordBreakerLanguage != requestedLanguage)
		{
			CounterOfTokenizeUsingFallBackInsteadOfRequestedLanguage++;
			context.IncrementFallBackCounter();
		}
		if ((context.LastWordBreakerUsed != null && context.LastWordBreakerUsed.LapCountOfTokenizeCalls > 10000) || context.LastLanguageUsed != wordBreakerLanguage || context.LastWordBreakerUsed == null)
		{
			if (context.LastWordBreakerUsed != null)
			{
				ReturnWordBreaker(context.LastWordBreakerUsed, context.LastLanguageUsed, context);
				context.LastWordBreakerUsed = null;
			}
			context.LastLanguageUsed = null;
			context.LastWordBreakerUsed = GetWordBreaker(wordBreakerLanguage, context, queryTokenize);
			if (context.LastWordBreakerUsed == null)
			{
				context.LastLanguageUsed = GetWordBreakerLanguage(FallBackLanguage, queryTokenize);
				context.LastWordBreakerUsed = GetWordBreaker(context.LastLanguageUsed, context, queryTokenize);
				if (context.LastWordBreakerUsed == null)
				{
					context.LastLanguageUsed = null;
					throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Cannot load wordbreaker for {0} or the fall back.", new object[1] { wordBreakerLanguage }));
				}
				CounterOfTokenizeUsingFallBackDueToError++;
				context.IncrementFallBackCounter();
			}
			context.LastLanguageUsed = wordBreakerLanguage;
		}
		context.Tokenize(reader, consumer);
		CounterOfTokenizeUsage++;
		return !context.Adapter.GotAborted();
	}

	public bool Tokenize(WordBreakerContext context, TextReader reader, string requestedLanguage, IWordBreakerConsumer consumer)
	{
		return Tokenize(context, reader, requestedLanguage, queryTokenize: false, consumer);
	}

	private WordBreaker GetWordBreaker(string language, WordBreakerContext context, bool query)
	{
		language = GetWordBreakerLanguage(language, query);
		WordBreakerInfo wordBreakerInfo = null;
		if (!wordbreakers.ContainsKey(language))
		{
			wordBreakerInfo = WordBreakerConfiguration.Get(language);
			lock (wordbreakers)
			{
				if (!wordbreakers.ContainsKey(language))
				{
					wordbreakers.Add(language, new WordBreakerOnDemandPool(wordBreakerInfo, WordBreakerPath));
					SendMonitoringEvent(language);
				}
			}
		}
		WordBreaker result = wordbreakers[language].Get();
		if (!ReportedInitialStatusForFallBackLanguage && FallBackLanguage == language)
		{
			wordBreakerInfo = wordbreakers[language].Info;
			if (wordbreakers[language].InitializationFailed)
			{
				if (wordbreakers[language].TotalFailedInits > 100)
				{
					ULSEvent.eventLinguisticsWordBreakerFallbackLoadingFailed.Send(ULS.LogSourceName, wordBreakerInfo.Language, wordBreakerInfo.DllFileName, wordBreakerInfo.ClsId, wordBreakerInfo.CustomizationInfo);
					WaitingOnSuccessLoadingTheFallBackLanguage = true;
					ReportedInitialStatusForFallBackLanguage = true;
				}
			}
			else
			{
				ULSEvent.eventLinguisticsWordBreakerFallbackLoaded.Send(ULS.LogSourceName, language, wordBreakerInfo.CustomizationInfo);
				ReportedInitialStatusForFallBackLanguage = true;
			}
		}
		if (WaitingOnSuccessLoadingTheFallBackLanguage && FallBackLanguage == language && !wordbreakers[language].InitializationFailed)
		{
			ULSEvent.eventLinguisticsWordBreakerFallbackLoaded.Send(ULS.LogSourceName, language, wordbreakers[language].Info.CustomizationInfo);
			WaitingOnSuccessLoadingTheFallBackLanguage = false;
		}
		return result;
	}

	internal void ReturnWordBreaker(WordBreaker breaker, string language, WordBreakerContext context)
	{
		string wordBreakerLanguage = GetWordBreakerLanguage(language, breaker.IsForQueryTokenizationUseOnly);
		wordbreakers[wordBreakerLanguage].Return(breaker);
	}

	internal void SendMonitoringEvent(string language)
	{
		if (wordbreakers.ContainsKey(language))
		{
			wordbreakers[language].SendMonitoringEvent();
		}
	}

	internal int NumberOfCurrentlyAvailableInstances(string language)
	{
		return GetValueForAllConfigurations(language, (string code) => wordbreakers[code].NumberOfAvailableInstances);
	}

	internal int NumberOfInstancesCreatedTillNow(string language)
	{
		return GetValueForAllConfigurations(language, (string code) => wordbreakers[code].NumberOfExistingInstances);
	}

	private int GetValueForAllConfigurations(string language, GetProperty property)
	{
		if (language != GetWordBreakerLanguage(language, query: false))
		{
			throw new ArgumentException("The provided language code is not a valid id of a wordbreaker.");
		}
		int num = 0;
		if (WordBreakerConfiguration.HasQueryWordBreakerConfiguration(language))
		{
			string languageForQueryConfig = WordBreakerConfiguration.GetLanguageForQueryConfig(language);
			num = (wordbreakers.ContainsKey(languageForQueryConfig) ? property(languageForQueryConfig) : 0);
		}
		return num + (wordbreakers.ContainsKey(language) ? property(language) : 0);
	}

	private static void OnMonitoringTimerElapsed(object source, ElapsedEventArgs eventArgs)
	{
		WordBreakerService instance = Instance;
		lock (instance.wordbreakers)
		{
			foreach (WordBreakerOnDemandPool value in instance.wordbreakers.Values)
			{
				value.SendMonitoringEvent();
			}
		}
	}

	public int GetNumberOfExistingInstance(string language)
	{
		return GetPool(language)?.NumberOfExistingInstances ?? 0;
	}

	public int GetNumberOfAvailableInstance(string language)
	{
		return GetPool(language)?.NumberOfAvailableInstances ?? 0;
	}

	internal int GetNumberOfTotalInits(string language)
	{
		return GetPool(language)?.TotalInits ?? 0;
	}

	internal int GetNumberOfTotalFailedInits(string language)
	{
		return GetPool(language)?.TotalFailedInits ?? 0;
	}

	private WordBreakerOnDemandPool GetPool(string language, bool query = false)
	{
		string wordBreakerLanguage = GetWordBreakerLanguage(language, query);
		if (wordBreakerLanguage == language && !wordbreakers.ContainsKey(language))
		{
			return wordbreakers[language];
		}
		return null;
	}

	[Obsolete("Use Tokenize(WordBreakerContext, TextReader, string, IWordBreakerConsumer):bool instead (mail lingdevs for help)")]
	public IEnumerable<WordBreakerOutput> Tokenize(TextReader reader, string language)
	{
		WordBreaker wb = GetWordBreaker(language, dummyContext, query: false);
		BlockingQueue<List<WordBreakerOutput>> outputQueue = new BlockingQueue<List<WordBreakerOutput>>(10);
		BreakTextWorker worker = new BreakTextWorker(wb, reader, outputQueue, 1000);
		ThreadStart starter = worker.Run;
		Thread workerThread = new Thread(starter);
		workerThread.Start();
		while (true)
		{
			List<WordBreakerOutput> list;
			List<WordBreakerOutput> outputList = (list = outputQueue.Dequeue(5000));
			if (list == null)
			{
				break;
			}
			foreach (WordBreakerOutput item in outputList)
			{
				yield return item;
			}
		}
		if (!workerThread.Join(100))
		{
			workerThread.Abort();
			workerThread.Join(100);
		}
		CounterOfLegacyTokenizeUsage++;
		if (!worker.Success)
		{
			throw new InvalidOperationException(worker.FailureMessage);
		}
		ReturnWordBreaker(wb, language, dummyContext);
	}

	public static WordBreakerRunner CreateWordBreakerRunner()
	{
		return new WordBreakerRunner();
	}

	[Obsolete("Use Tokenize(WordBreakerContext, TextReader, string, IWordBreakerConsumer):bool instead (mail lingdevs for help)")]
	public IEnumerable<WordBreakerOutput> Tokenize(TextReader reader, string language, WordBreakerRunner runner)
	{
		WordBreaker wb = GetWordBreaker(language, dummyContext, query: false);
		BlockingQueue<List<WordBreakerOutput>> outputQueue = new BlockingQueue<List<WordBreakerOutput>>(10);
		BreakTextWorker worker = new BreakTextWorker(wb, reader, outputQueue, 1000);
		runner.SetWorker(worker);
		while (true)
		{
			List<WordBreakerOutput> list;
			List<WordBreakerOutput> outputList = (list = outputQueue.Dequeue(5000));
			if (list == null)
			{
				break;
			}
			foreach (WordBreakerOutput item in outputList)
			{
				yield return item;
			}
		}
		CounterOfLegacyTokenizeUsage++;
		if (!worker.Success)
		{
			throw new InvalidOperationException(worker.FailureMessage);
		}
		ReturnWordBreaker(wb, language, dummyContext);
	}
}
