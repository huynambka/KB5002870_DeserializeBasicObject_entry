namespace Microsoft.SharePoint.Portal;

internal struct NGenKeyValuePair<TKey, TValue>
{
	private TKey key;

	private TValue value;

	public TKey Key => key;

	public TValue Value => value;

	public NGenKeyValuePair(TKey key, TValue value)
	{
		this.key = key;
		this.value = value;
	}
}
