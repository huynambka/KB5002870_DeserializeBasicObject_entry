namespace Microsoft.Office.Server.Search.ClickPredict.Features;

public interface IDeltaFeature<TData> : IFeature<TData>, IReadOnlyFeature
{
	IFeature<TData> GetPriorValues();

	IFeature<TData> GetPosteriorValues();

	IFeatureDifference GetDeltas();

	void ApplyDeltas();
}
