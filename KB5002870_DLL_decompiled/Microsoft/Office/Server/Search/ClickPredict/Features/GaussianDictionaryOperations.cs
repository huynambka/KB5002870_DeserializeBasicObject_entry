using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Office.Server.Search.ClickPredict.Gaussians;
using Microsoft.Office.Server.Search.ClickPredict.Time;

namespace Microsoft.Office.Server.Search.ClickPredict.Features;

internal class GaussianDictionaryOperations<TKey>
{
	private ISerializer<TKey> keySerializer = SerializerTools.Compute<TKey>();

	private ISerializer<GaussianWithTime> valueSerializer = SerializerTools.Compute<GaussianWithTime>();

	public void WriteBinary(BinaryWriter writer, IDictionary<TKey, GaussianWithTime> dictionary)
	{
		writer.Write(dictionary.Count);
		foreach (KeyValuePair<TKey, GaussianWithTime> item in dictionary)
		{
			keySerializer.BinarySerialize(writer, item.Key);
			valueSerializer.BinarySerialize(writer, item.Value);
		}
	}

	public void WriteBinary(BinaryWriter writer, IEnumerable<FeatureValue<TKey>> values, int count)
	{
		writer.Write(count);
		int num = 0;
		foreach (FeatureValue<TKey> value in values)
		{
			keySerializer.BinarySerialize(writer, value.Key);
			valueSerializer.BinarySerialize(writer, value.Belief);
			num++;
		}
		if (count != num)
		{
			throw new ArgumentException("Actual value count is different from the count parameter.", "count");
		}
	}

	public void ReadBinary(BinaryReader reader, IDictionary<TKey, GaussianWithTime> dictionary)
	{
		dictionary.Clear();
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			dictionary[keySerializer.BinaryDeserialize(reader)] = valueSerializer.BinaryDeserialize(reader);
		}
	}

	public IEnumerable<NamedFeatureValue> StreamNamedValues(BinaryReader reader)
	{
		int count = reader.ReadInt32();
		for (int i = 0; i < count; i++)
		{
			TKey key = keySerializer.BinaryDeserialize(reader);
			string name = keySerializer.Serialize(key);
			GaussianWithTime value = valueSerializer.BinaryDeserialize(reader);
			yield return new NamedFeatureValue(name, value);
		}
	}

	public IEnumerable<SerializedFeatureValue> StreamSerializedValues(BinaryReader reader)
	{
		int count = reader.ReadInt32();
		MemoryStream stream = new MemoryStream();
		BinaryWriter writer = new BinaryWriter(stream);
		for (int i = 0; i < count; i++)
		{
			TKey key = keySerializer.BinaryDeserialize(reader);
			stream.SetLength(0L);
			keySerializer.BinarySerialize(writer, key);
			yield return new SerializedFeatureValue(belief: valueSerializer.BinaryDeserialize(reader), serializedKey: stream.ToArray());
		}
	}

	public IEnumerable<FeatureValue<object>> StreamValuesUntyped(BinaryReader reader)
	{
		int count = reader.ReadInt32();
		for (int i = 0; i < count; i++)
		{
			TKey key = keySerializer.BinaryDeserialize(reader);
			yield return new FeatureValue<object>(belief: valueSerializer.BinaryDeserialize(reader), key: key);
		}
	}

	public IEnumerable<FeatureValue<object>> GetValuesUntyped(IDictionary<TKey, GaussianWithTime> dictionary)
	{
		foreach (KeyValuePair<TKey, GaussianWithTime> kvp in dictionary)
		{
			KeyValuePair<TKey, GaussianWithTime> keyValuePair = kvp;
			object key = keyValuePair.Key;
			KeyValuePair<TKey, GaussianWithTime> keyValuePair2 = kvp;
			yield return new FeatureValue<object>(key, keyValuePair2.Value);
		}
	}

	public IEnumerable<FeatureValue<TKey>> GetValues(IDictionary<TKey, GaussianWithTime> dictionary)
	{
		foreach (KeyValuePair<TKey, GaussianWithTime> kvp in dictionary)
		{
			KeyValuePair<TKey, GaussianWithTime> keyValuePair = kvp;
			TKey key = keyValuePair.Key;
			KeyValuePair<TKey, GaussianWithTime> keyValuePair2 = kvp;
			yield return new FeatureValue<TKey>(key, keyValuePair2.Value);
		}
	}

	public void SetValueUntyped(IDictionary<TKey, GaussianWithTime> dictionary, FeatureValue<object> value)
	{
		dictionary[(TKey)value.Key] = value.Belief;
	}

	public IEnumerable<SerializedFeatureValue> GetSerializedValues(IDictionary<TKey, GaussianWithTime> dictionary)
	{
		return GetSerializedValues(GetValues(dictionary));
	}

	public IEnumerable<SerializedFeatureValue> GetSerializedValues(IEnumerable<FeatureValue<TKey>> values)
	{
		MemoryStream stream = new MemoryStream();
		BinaryWriter writer = new BinaryWriter(stream);
		foreach (FeatureValue<TKey> value in values)
		{
			stream.SetLength(0L);
			keySerializer.BinarySerialize(writer, value.Key);
			yield return new SerializedFeatureValue(stream.ToArray(), value.Belief);
		}
	}

	public IEnumerable<CombinedFeatureValue<TKey>> GetCombinedValues(IEnumerable<FeatureValue<TKey>> values)
	{
		MemoryStream stream = new MemoryStream();
		BinaryWriter writer = new BinaryWriter(stream);
		foreach (FeatureValue<TKey> value in values)
		{
			stream.SetLength(0L);
			keySerializer.BinarySerialize(writer, value.Key);
			yield return new CombinedFeatureValue<TKey>(value.Key, new SerializedFeatureValue(stream.ToArray(), value.Belief));
		}
	}

	public IEnumerable<CombinedFeatureValue<TKey>> GetCombinedValues(IDictionary<TKey, GaussianWithTime> dictionary)
	{
		return GetCombinedValues(GetValues(dictionary));
	}

	public void SetSerializedValue(IDictionary<TKey, GaussianWithTime> dictionary, SerializedFeatureValue value)
	{
		BinaryReader reader = new BinaryReader(new MemoryStream(value.SerializedKey));
		TKey key = keySerializer.BinaryDeserialize(reader);
		dictionary[key] = value.Belief;
	}

	public TKey GetKey(SerializedFeatureValue value)
	{
		BinaryReader reader = new BinaryReader(new MemoryStream(value.SerializedKey));
		return keySerializer.BinaryDeserialize(reader);
	}

	public IEnumerable<NamedFeatureValue> GetNamedValues(IDictionary<TKey, GaussianWithTime> dictionary)
	{
		foreach (KeyValuePair<TKey, GaussianWithTime> kvp in dictionary)
		{
			ISerializer<TKey> serializer = keySerializer;
			KeyValuePair<TKey, GaussianWithTime> keyValuePair = kvp;
			string name = serializer.Serialize(keyValuePair.Key);
			KeyValuePair<TKey, GaussianWithTime> keyValuePair2 = kvp;
			yield return new NamedFeatureValue(name, keyValuePair2.Value);
		}
	}

	public IEnumerable<NamedFeatureValue> GetNamedValues(IEnumerable<FeatureValue<TKey>> values)
	{
		foreach (FeatureValue<TKey> value in values)
		{
			yield return new NamedFeatureValue(keySerializer.Serialize(value.Key), value.Belief);
		}
	}

	public void Add(IDictionary<TKey, GaussianWithTime> source, IDictionary<TKey, GaussianWithTime> destination, GaussianWithTime prior)
	{
		GaussianWithTime value = prior;
		foreach (KeyValuePair<TKey, GaussianWithTime> item in source)
		{
			GaussianWithTime gaussianWithTime = (destination.TryGetValue(item.Key, out value) ? value : prior);
			destination[item.Key] = new GaussianWithTime(gaussianWithTime.Value * item.Value.Value, ModuloTimeOption.GetLatest(gaussianWithTime.Time, item.Value.Time));
		}
	}

	public byte[] GetSerializedKey(TKey key)
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter writer = new BinaryWriter(memoryStream);
		keySerializer.BinarySerialize(writer, key);
		return memoryStream.ToArray();
	}

	public IEnumerable<SerializedShrinkageCost> GetSerializedShrinkageCosts(IEnumerable<FeatureValue<TKey>> values, IGaussianShrinkageOps shrinkage, GaussianWithTime prior)
	{
		MemoryStream stream = new MemoryStream();
		BinaryWriter writer = new BinaryWriter(stream);
		foreach (FeatureValue<TKey> value in values)
		{
			writer.BaseStream.Seek(0L, SeekOrigin.Begin);
			valueSerializer.BinarySerialize(writer, value.Belief);
			int valueSize = (int)writer.BaseStream.Position;
			writer.BaseStream.Seek(0L, SeekOrigin.Begin);
			keySerializer.BinarySerialize(writer, value.Key);
			int keySize = (int)writer.BaseStream.Position;
			double distance = shrinkage.Distance(value.Belief, prior);
			yield return new SerializedShrinkageCost(distance, valueSize + keySize);
		}
	}
}
