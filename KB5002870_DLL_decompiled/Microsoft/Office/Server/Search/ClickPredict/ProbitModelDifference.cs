using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Search.ClickPredict.Features;

namespace Microsoft.Office.Server.Search.ClickPredict;

public class ProbitModelDifference
{
	public IFeatureDifference[] Features { get; private set; }

	public PredictionStatistics TrainingStatistics { get; private set; }

	public void Add(ProbitModelDifference difference)
	{
		TrainingStatistics.Add(difference.TrainingStatistics);
		IFeatureDifference[] features = Features;
		foreach (IFeatureDifference feature in features)
		{
			IFeatureDifference[] features2 = difference.Features;
			Func<IFeatureDifference, bool> predicate = (IFeatureDifference f) => f.Name == feature.Name;
			IFeatureDifference difference2 = features2.Where(predicate).First();
			feature.Add(difference2);
		}
	}

	public ProbitModelDifference(IEnumerable<IFeatureDifference> features, PredictionStatistics trainingStatistics)
	{
		Features = features.ToArray();
		TrainingStatistics = trainingStatistics;
	}
}
