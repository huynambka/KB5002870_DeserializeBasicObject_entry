namespace Microsoft.Office.Web.Common.CrossCompiled.Collections;

public interface IMemoizedLookup<TKey, TValue>
{
	TValue this[TKey key] { get; }
}
