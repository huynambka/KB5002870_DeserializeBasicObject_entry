using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Search.ClickPredict.Features;

namespace Microsoft.Office.Server.Search.ClickPredict;

public class DeltaProbitModel<TData> : ProbitModel<TData>
{
	public DeltaProbitModel(ModelParameters parameters, IEnumerable<IDeltaFeature<TData>> features)
		: base(parameters, features.Select((Func<IDeltaFeature<TData>, IFeature<TData>>)((IDeltaFeature<TData> f) => f)))
	{
	}

	public ProbitModelDifference GetDeltas()
	{
		IEnumerable<IFeatureDifference> features = base.Features.Select((IFeature<TData> feature) => ((IDeltaFeature<TData>)feature).GetDeltas());
		return new ProbitModelDifference(features, base.TrainingStatistics);
	}

	public void ApplyDeltas()
	{
		IFeature<TData>[] features = base.Features;
		for (int i = 0; i < features.Length; i++)
		{
			IDeltaFeature<TData> deltaFeature = (IDeltaFeature<TData>)features[i];
			deltaFeature.ApplyDeltas();
		}
	}
}
