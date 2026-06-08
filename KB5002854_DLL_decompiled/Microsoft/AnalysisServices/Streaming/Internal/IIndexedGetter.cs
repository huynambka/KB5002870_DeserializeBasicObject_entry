namespace Microsoft.AnalysisServices.Streaming.Internal;

internal interface IIndexedGetter<TKey, TValue>
{
	TValue this[TKey key] { get; }
}
