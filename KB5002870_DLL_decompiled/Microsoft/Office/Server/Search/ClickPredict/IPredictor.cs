namespace Microsoft.Office.Server.Search.ClickPredict;

public interface IPredictor<TData>
{
	double MeanPredictedProbClick(TData value);

	ClickProbabilityDistribution PredictedProbClickDistribution(TData value, double significanceLevel);

	ClickProbabilityDistribution PredictedProbClickDistribution(TData value);

	double SampleProbClick(TData value);
}
