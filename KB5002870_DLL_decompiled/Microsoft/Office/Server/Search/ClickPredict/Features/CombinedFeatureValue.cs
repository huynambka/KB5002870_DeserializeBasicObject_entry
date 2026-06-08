namespace Microsoft.Office.Server.Search.ClickPredict.Features;

internal class CombinedFeatureValue<TKey>
{
	public TKey Key { get; private set; }

	public SerializedFeatureValue Value { get; private set; }

	public CombinedFeatureValue(TKey key, SerializedFeatureValue value)
	{
		Key = key;
		Value = value;
	}
}
