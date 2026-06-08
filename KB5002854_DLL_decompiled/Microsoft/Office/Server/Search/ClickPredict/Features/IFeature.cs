using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.ClickPredict.Gaussians;
using Microsoft.Office.Server.Search.ClickPredict.Time;

namespace Microsoft.Office.Server.Search.ClickPredict.Features;

public interface IFeature<TData> : IReadOnlyFeature
{
	bool AlwaysUsePrior { get; set; }

	void ForceShrink(double epsilon);

	IEnumerable<SerializedShrinkageCost> GetSerializedShrinkageCosts();

	void RemoveValuesByAge(ModuloTimeOption currentTime, ushort maximumAge);

	GaussianWithTime GetBelief(TData data);

	void SetBelief(TData data, GaussianWithTime belief);

	GaussianWithTime GetCachedBelief(TData data);

	void SetCachedBelief(GaussianWithTime belief);

	IFeature<TData> Clone();

	void SetValue(FeatureValue<object> value);

	void SetSerializedValue(SerializedFeatureValue value);

	byte[] GetSerializedKey(TData data);

	void FilterValues(Func<SerializedFeatureValue, bool> filter);

	IFeatureDifference DifferenceFrom(IFeature<TData> otherFeature);

	void Add(IFeatureDifference difference);
}
