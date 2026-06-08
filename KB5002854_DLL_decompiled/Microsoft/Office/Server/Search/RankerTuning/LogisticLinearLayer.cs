using System;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class LogisticLinearLayer : MappedLinearLayer
{
	internal LogisticLinearLayer()
	{
		mMap = Map;
		mGradMap = GradMap;
	}

	internal double Map(double a)
	{
		return Math.Tanh(a);
	}

	internal double GradMap(double a)
	{
		double num = Math.Tanh(a);
		return 1.0 - num * num;
	}
}
