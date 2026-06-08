using System;
using Microsoft.Ceres.NlpBase.WordBreaker.Interfaces;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

public sealed class StemmerContext : IDisposable
{
	internal IStemmer LastStemmerUsed { get; set; }

	internal string LastLanguageUsed { get; set; }

	internal StemmerType LastStemmerTypeUsed { get; set; }

	internal StemmerAdapter Adapter { get; private set; }

	internal StemmerId GetLastStemmerIdUsed()
	{
		return new StemmerId(LastLanguageUsed, LastStemmerTypeUsed);
	}

	internal StemmerContext()
	{
		Adapter = new StemmerAdapter();
		LastStemmerUsed = null;
	}

	public void Dispose()
	{
		if (LastStemmerUsed != null)
		{
			StemmerService.Instance.ReturnStemmer(LastStemmerUsed, GetLastStemmerIdUsed());
			LastLanguageUsed = null;
		}
		if (Adapter != null)
		{
			Adapter.Dispose();
		}
	}
}
