using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Office.Server.Search.ClickPredict.Gaussians;
using Microsoft.Office.Server.Search.ClickPredict.Time;

namespace Microsoft.Office.Server.Search.ClickPredict.Features;

public class BiasFeatureDifference : IFeatureDifference
{
	private int id;

	private string name;

	private ISerializer<GaussianWithTime> serializer = SerializerTools.Compute<GaussianWithTime>();

	public GaussianWithTime Belief { get; set; }

	public int Id => id;

	public string Name => name;

	public int ValueCount => 1;

	public BiasFeatureDifference(int featureId, string featureName)
	{
		id = featureId;
		name = featureName;
	}

	public IEnumerable<FeatureValue<object>> GetValues()
	{
		return new FeatureValue<object>[1]
		{
			new FeatureValue<object>(null, Belief)
		};
	}

	public void SetValue(FeatureValue<object> value)
	{
		if (value.Key != null)
		{
			throw new ArgumentException("Key must be null", "value");
		}
		Belief = value.Belief;
	}

	public IEnumerable<SerializedFeatureValue> GetSerializedValues()
	{
		return new SerializedFeatureValue[1]
		{
			new SerializedFeatureValue(new byte[0], Belief)
		};
	}

	public void SetSerializedValue(SerializedFeatureValue value)
	{
		if (value.SerializedKey.Length > 0)
		{
			throw new ArgumentException("Serialized key must be empty.", "value");
		}
		Belief = value.Belief;
	}

	public IEnumerable<NamedFeatureValue> GetNamedValues()
	{
		return new NamedFeatureValue[1]
		{
			new NamedFeatureValue("", Belief)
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

	public void Add(IFeatureDifference difference)
	{
		GaussianWithTime belief = ((BiasFeatureDifference)difference).Belief;
		Belief = new GaussianWithTime(Belief.Value * belief.Value, ModuloTimeOption.GetLatest(Belief.Time, belief.Time));
	}
}
