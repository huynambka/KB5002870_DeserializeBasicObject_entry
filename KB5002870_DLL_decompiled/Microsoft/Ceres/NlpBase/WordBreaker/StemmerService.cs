using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.NlpBase.WordBreaker.Interfaces;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

public sealed class StemmerService
{
	private const string ComponentName = "StemmerService";

	private static readonly StemmerService singleton = new StemmerService();

	private readonly Dictionary<StemmerId, ComInstanceOnDemandPool<IStemmer>> pool = new Dictionary<StemmerId, ComInstanceOnDemandPool<IStemmer>>();

	public static string StemmerLocation { get; set; }

	public static StemmerService Instance => singleton;

	private StemmerService()
	{
		StemmerLocation = WordBreakerUtils.GetWordBreakerDLLLoadingPath();
	}

	public StemmerContext CreateStemmerContext()
	{
		return new StemmerContext();
	}

	public StemmerContext CreateStemmerContext(IEvaluationContext evaluationContext)
	{
		if (evaluationContext == null)
		{
			throw new ArgumentNullException("evaluationContext");
		}
		return new StemmerContext();
	}

	public IEnumerable<string> Stem(StemmerContext context, SeekableTextReader reader, string language, StemmerType stemmerType)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		if (context.LastLanguageUsed != language || context.LastStemmerTypeUsed != stemmerType)
		{
			if (context.LastStemmerUsed != null)
			{
				ReturnStemmer(context.LastStemmerUsed, context.GetLastStemmerIdUsed());
			}
			context.LastLanguageUsed = language;
			context.LastStemmerTypeUsed = stemmerType;
			context.LastStemmerUsed = GetStemmer(context.GetLastStemmerIdUsed());
		}
		if (context.LastStemmerUsed != null)
		{
			context.Adapter.Stem(reader, context.LastStemmerUsed);
			return context.Adapter.WordFormList;
		}
		return Enumerable.Empty<string>();
	}

	private IStemmer GetStemmer(StemmerId stemmerId)
	{
		if (!StemmerConfiguration.Contains(stemmerId.language, stemmerId.stemmerType))
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2220125u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "StemmerService: Could not find a stemmer for language {0} and stemming mode {1}.", new object[2] { stemmerId.language, stemmerId.stemmerType });
			}
			if (stemmerId.stemmerType != StemmerType.Optimized || !StemmerConfiguration.Contains(stemmerId.language, StemmerType.Standard))
			{
				return null;
			}
			stemmerId.stemmerType = StemmerType.Standard;
		}
		if (!pool.ContainsKey(stemmerId))
		{
			StemmerInfo stemmerInfo = StemmerConfiguration.Get(stemmerId);
			lock (pool)
			{
				if (!pool.ContainsKey(stemmerId))
				{
					pool.Add(stemmerId, new ComInstanceOnDemandPool<IStemmer>(stemmerInfo));
					pool[stemmerId].Location = StemmerLocation;
				}
			}
		}
		return pool[stemmerId].Get();
	}

	internal void ReturnStemmer(IStemmer stemmer, StemmerId stemmerId)
	{
		if (!StemmerConfiguration.Contains(stemmerId.language, stemmerId.stemmerType) && stemmerId.stemmerType == StemmerType.Optimized && StemmerConfiguration.Contains(stemmerId.language, StemmerType.Standard))
		{
			stemmerId.stemmerType = StemmerType.Standard;
		}
		pool[stemmerId].Return(stemmer);
	}

	internal int NumberOfInstancesCreatedTillNow(StemmerId id)
	{
		if (!StemmerConfiguration.Contains(id))
		{
			throw new ArgumentException("The provided stemmer id is either invalid or unknown.");
		}
		if (!pool.ContainsKey(id))
		{
			return 0;
		}
		return pool[id].NumberOfExistingInstances;
	}
}
