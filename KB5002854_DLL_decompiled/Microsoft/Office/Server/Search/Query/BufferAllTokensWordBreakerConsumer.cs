using System.Collections.Generic;
using Microsoft.Ceres.NlpBase.WordBreaker;

namespace Microsoft.Office.Server.Search.Query;

internal class BufferAllTokensWordBreakerConsumer : IWordBreakerConsumer
{
	public List<WordBreakerOutput> Tokens { get; private set; }

	public WordBreakerOutput[] TokenArray => Tokens.ToArray();

	public BufferAllTokensWordBreakerConsumer()
	{
		Tokens = new List<WordBreakerOutput>();
	}

	public bool OnToken(WordBreakerOutput token)
	{
		Tokens.Add(token);
		return true;
	}

	public bool Flush()
	{
		return true;
	}
}
