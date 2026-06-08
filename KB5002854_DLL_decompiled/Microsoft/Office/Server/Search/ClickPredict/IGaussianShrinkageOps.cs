using Microsoft.Office.Server.Search.ClickPredict.Gaussians;

namespace Microsoft.Office.Server.Search.ClickPredict;

public interface IGaussianShrinkageOps
{
	int AdditionsBetweenShrink { get; }

	double Epsilon { get; }

	double Distance(GaussianWithTime current, GaussianWithTime prior);

	IGaussianShrinkageOps Clone();
}
