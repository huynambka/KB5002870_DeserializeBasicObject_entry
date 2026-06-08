using Microsoft.Office.Server.Search.ClickPredict.Features;

namespace Microsoft.Office.Server.Search.ClickPredict;

public class SerializedFeatureKey<TData>
{
	public byte[] SerializedKey { get; private set; }

	public IFeature<TData> Feature { get; private set; }

	public SerializedFeatureKey(IFeature<TData> feature, byte[] serializedKey)
	{
		Feature = feature;
		SerializedKey = serializedKey;
	}
}
