using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Office.Server.Search.ClickPredict.Gaussians;
using Microsoft.Office.Server.Search.ClickPredict.Time;

namespace Microsoft.Office.Server.Search.ClickPredict.Features;

public class BiasDeltaFeature<TData> : IDeltaFeature<TData>, IFeature<TData>, IReadOnlyFeature
{
	private int id;

	private string name;

	private ISerializer<GaussianWithTime> serializer = SerializerTools.Compute<GaussianWithTime>();

	public GaussianWithTime PriorBelief { get; private set; }

	public GaussianWithTime Delta { get; private set; }

	public GaussianWithTime Posterior => PriorBelief.Add(Delta);

	public int FeatureCount { get; private set; }

	public double PriorClickProbability { get; set; }

	public double NoiseRatio { get; private set; }

	public bool AlwaysUsePrior
	{
		get
		{
			return false;
		}
		set
		{
			if (value)
			{
				throw new NotSupportedException("AlwaysUsePrior cannot be set to True for this feature bceause bias features do not have a prior belief.");
			}
		}
	}

	public int Id => id;

	public string Name => name;

	public int ValueCount => 1;

	public BiasDeltaFeature(int featureId, string featureName, int featureCount, double priorClickProbability, double noiseRatio)
	{
		PriorBelief = new GaussianWithTime(PriorDistributions.Bias(featureCount, priorClickProbability, noiseRatio));
		Delta = default(GaussianWithTime);
		id = featureId;
		name = featureName;
		FeatureCount = featureCount;
		PriorClickProbability = priorClickProbability;
		NoiseRatio = noiseRatio;
	}

	public BiasDeltaFeature(int featureId, string featureName)
		: this(featureId, featureName, 1, 0.5, 1.0)
	{
	}

	public IFeature<TData> GetPriorValues()
	{
		BiasFeature<TData> biasFeature = new BiasFeature<TData>(id, name, FeatureCount, PriorClickProbability, NoiseRatio);
		biasFeature.Belief = PriorBelief;
		return biasFeature;
	}

	public IFeature<TData> GetPosteriorValues()
	{
		BiasFeature<TData> biasFeature = new BiasFeature<TData>(id, name, FeatureCount, PriorClickProbability, NoiseRatio);
		biasFeature.Belief = Posterior;
		return biasFeature;
	}

	public IFeatureDifference GetDeltas()
	{
		BiasFeatureDifference biasFeatureDifference = new BiasFeatureDifference(id, name);
		biasFeatureDifference.Belief = Delta;
		return biasFeatureDifference;
	}

	public void ApplyDeltas()
	{
		PriorBelief = Posterior;
		Delta = default(GaussianWithTime);
	}

	public void ForceShrink(double epsilon)
	{
	}

	public IEnumerable<SerializedShrinkageCost> GetSerializedShrinkageCosts()
	{
		return new SerializedShrinkageCost[0];
	}

	public void RemoveValuesByAge(ModuloTimeOption currentTime, ushort maximumAge)
	{
	}

	public GaussianWithTime GetBelief(TData data)
	{
		return Posterior;
	}

	public void SetBelief(TData data, GaussianWithTime belief)
	{
		Delta = belief.DifferenceFrom(PriorBelief);
	}

	public GaussianWithTime GetCachedBelief(TData data)
	{
		return Posterior;
	}

	public void SetCachedBelief(GaussianWithTime belief)
	{
		Delta = belief.DifferenceFrom(PriorBelief);
	}

	public IFeature<TData> Clone()
	{
		BiasDeltaFeature<TData> biasDeltaFeature = new BiasDeltaFeature<TData>(id, name, FeatureCount, PriorClickProbability, NoiseRatio);
		biasDeltaFeature.PriorBelief = PriorBelief;
		biasDeltaFeature.Delta = Delta;
		return biasDeltaFeature;
	}

	public void SetValue(FeatureValue<object> value)
	{
		if (value.Key != null)
		{
			throw new ArgumentException("Key must be null.", "value");
		}
		Delta = value.Belief.DifferenceFrom(PriorBelief);
	}

	public void SetSerializedValue(SerializedFeatureValue value)
	{
		if (value.SerializedKey.Length > 0)
		{
			throw new ArgumentException("Serialized key must be empty.", "value");
		}
		Delta = value.Belief.DifferenceFrom(PriorBelief);
	}

	public byte[] GetSerializedKey(TData data)
	{
		return new byte[0];
	}

	public void FilterValues(Func<SerializedFeatureValue, bool> filter)
	{
	}

	public IFeatureDifference DifferenceFrom(IFeature<TData> otherFeature)
	{
		return GetPosteriorValues().DifferenceFrom(otherFeature);
	}

	public void Add(IFeatureDifference difference)
	{
		GaussianWithTime belief = ((BiasFeatureDifference)difference).Belief;
		Delta = Delta.Add(belief);
	}

	public IEnumerable<FeatureValue<object>> GetValues()
	{
		yield return new FeatureValue<object>(null, Posterior);
	}

	public IEnumerable<SerializedFeatureValue> GetSerializedValues()
	{
		yield return new SerializedFeatureValue(new byte[0], Posterior);
	}

	public IEnumerable<NamedFeatureValue> GetNamedValues()
	{
		yield return new NamedFeatureValue(name, Posterior);
	}

	public void ReadFromBinary(BinaryReader reader)
	{
		PriorBelief = GaussianWithTime.ReadBinary(reader);
		Delta = default(GaussianWithTime);
	}

	public void WriteToBinary(BinaryWriter writer)
	{
		Posterior.WriteBinary(writer);
	}

	public IEnumerable<SerializedFeatureValue> StreamSerializedValues(BinaryReader reader)
	{
		yield return new SerializedFeatureValue(new byte[0], GaussianWithTime.ReadBinary(reader));
	}

	public IEnumerable<NamedFeatureValue> StreamNamedValues(BinaryReader reader)
	{
		yield return new NamedFeatureValue(name, GaussianWithTime.ReadBinary(reader));
	}

	public IEnumerable<FeatureValue<object>> StreamValues(BinaryReader reader)
	{
		yield return new FeatureValue<object>(null, GaussianWithTime.ReadBinary(reader));
	}
}
