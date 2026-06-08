using Microsoft.Office.Server.Search.ClickPredict.Features;

namespace Microsoft.Office.Server.Search.ClickPredict;

public class ReadOnlyProbitModel
{
	public ModelParameters Parameters { get; private set; }

	public IReadOnlyFeature[] Features { get; private set; }

	public PredictionStatistics TrainingStatistics { get; private set; }

	public ReadOnlyProbitModel(ModelParameters parameters, IReadOnlyFeature[] features, PredictionStatistics trainingStatistics)
	{
		Parameters = parameters;
		Features = features;
		TrainingStatistics = trainingStatistics;
	}
}
