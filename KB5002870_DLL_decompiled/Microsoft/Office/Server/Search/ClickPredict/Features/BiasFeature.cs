using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Office.Server.Search.ClickPredict.Gaussians;
using Microsoft.Office.Server.Search.ClickPredict.Time;

namespace Microsoft.Office.Server.Search.ClickPredict.Features;

public class BiasFeature<TData> : IFeature<TData>, IReadOnlyFeature
{
	private int id;

	private string name;

	private ISerializer<GaussianWithTime> serializer = SerializerTools.Compute<GaussianWithTime>();

	public GaussianWithTime Belief { get; set; }

	public int FeatureCount { get; private set; }

	public double PriorClickProbability { get; private set; }

	public double NoiseRatio { get; private set; }

	public bool AlwaysUsePrior
	{
		get
		{
			return false;
		}
		set
		{
			throw new NotSupportedException("The bias feature does not have a prior belief.");
		}
	}

	public int Id => id;

	public string Name => name;

	public int ValueCount => 1;

	public BiasFeature(int featureId, string featureName, int featureCount, double priorClickProbability, double noiseRatio)
	{
		Belief = new GaussianWithTime(PriorDistributions.Bias(featureCount, priorClickProbability, noiseRatio));
		id = featureId;
		name = featureName;
		FeatureCount = featureCount;
		PriorClickProbability = priorClickProbability;
		NoiseRatio = noiseRatio;
	}

	public BiasFeature(int featureId, string featureName)
		: this(featureId, featureName, 1, 0.5, 1.0)
	{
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
		return Belief;
	}

	public void SetBelief(TData data, GaussianWithTime belief)
	{
		Belief = belief;
	}

	public GaussianWithTime GetCachedBelief(TData data)
	{
		return Belief;
	}

	public void SetCachedBelief(GaussianWithTime belief)
	{
		Belief = belief;
	}

	public IFeature<TData> Clone()
	{
		BiasFeature<TData> biasFeature = new BiasFeature<TData>(id, name, FeatureCount, PriorClickProbability, NoiseRatio);
		biasFeature.SetCachedBelief(Belief);
		return biasFeature;
	}

	public void SetValue(FeatureValue<object> value)
	{
		if (value.Key != null)
		{
			throw new ArgumentException("Key must be null.", "value");
		}
		Belief = value.Belief;
	}

	public void SetSerializedValue(SerializedFeatureValue value)
	{
		if (value.SerializedKey.Length > 0)
		{
			throw new ArgumentException("Serialized key must be empty.", "value");
		}
		Belief = value.Belief;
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
		GaussianWithTime belief = ((BiasFeature<TData>)otherFeature).Belief;
		BiasFeatureDifference biasFeatureDifference = new BiasFeatureDifference(id, name);
		biasFeatureDifference.Belief = new GaussianWithTime(Belief.Value / belief.Value, Belief.Time);
		return biasFeatureDifference;
	}

	public void Add(IFeatureDifference difference)
	{
		GaussianWithTime belief = ((BiasFeatureDifference)difference).Belief;
		Belief = new GaussianWithTime(Belief.Value * belief.Value, ModuloTimeOption.GetLatest(Belief.Time, belief.Time));
	}

	public IEnumerable<FeatureValue<object>> GetValues()
	{
		return new FeatureValue<object>[1]
		{
			new FeatureValue<object>(null, Belief)
		};
	}

	public IEnumerable<SerializedFeatureValue> GetSerializedValues()
	{
		return new SerializedFeatureValue[1]
		{
			new SerializedFeatureValue(new byte[0], Belief)
		};
	}

	public IEnumerable<NamedFeatureValue> GetNamedValues()
	{
		return new NamedFeatureValue[1]
		{
			new NamedFeatureValue(name, Belief)
		};
	}

	public void ReadFromBinary(BinaryReader reader)
	{
		Belief = serializer.BinaryDeserialize(reader);
	}

	public void WriteToBinary(BinaryWriter writer)
	{
		serializer.BinarySerialize(writer, Belief);
	}

	public IEnumerable<SerializedFeatureValue> StreamSerializedValues(BinaryReader reader)
	{
		return new SerializedFeatureValue[1]
		{
			new SerializedFeatureValue(new byte[0], serializer.BinaryDeserialize(reader))
		};
	}

	public IEnumerable<NamedFeatureValue> StreamNamedValues(BinaryReader reader)
	{
		return new NamedFeatureValue[1]
		{
			new NamedFeatureValue("", serializer.BinaryDeserialize(reader))
		};
	}

	public IEnumerable<FeatureValue<object>> StreamValues(BinaryReader reader)
	{
		return new FeatureValue<object>[1]
		{
			new FeatureValue<object>(null, serializer.BinaryDeserialize(reader))
		};
	}
}
