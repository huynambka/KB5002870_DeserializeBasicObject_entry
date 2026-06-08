namespace Microsoft.Ceres.NlpBase.WordBreaker;

public interface IWordBreakerConsumer
{
	bool OnToken(WordBreakerOutput wordBreakerOutput);

	bool Flush();
}
