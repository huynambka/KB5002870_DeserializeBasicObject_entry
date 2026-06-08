namespace Microsoft.OData.Edm;

internal static class TupleInternal
{
	public static TupleInternal<T1, T2> Create<T1, T2>(T1 item1, T2 item2)
	{
		return new TupleInternal<T1, T2>(item1, item2);
	}
}
internal class TupleInternal<T1, T2>
{
	public T1 Item1 { get; private set; }

	public T2 Item2 { get; private set; }

	public TupleInternal(T1 item1, T2 item2)
	{
		Item1 = item1;
		Item2 = item2;
	}
}
