using System;

namespace Microsoft.Office.Server.Search.ClickPredict;

public class UpdateResult
{
	public double PriorClickProbability { get; private set; }

	public double PosteriorClickProbability { get; private set; }

	public double KLDivergence
	{
		get
		{
			double posteriorClickProbability = PosteriorClickProbability;
			double priorClickProbability = PriorClickProbability;
			return posteriorClickProbability * Math.Log(posteriorClickProbability / priorClickProbability) + (1.0 - posteriorClickProbability) * Math.Log((1.0 - posteriorClickProbability) / (1.0 - priorClickProbability));
		}
	}

	public UpdateResult(double priorClickProbability, double posteriorClickProbability)
	{
		PriorClickProbability = priorClickProbability;
		PosteriorClickProbability = posteriorClickProbability;
	}
}
