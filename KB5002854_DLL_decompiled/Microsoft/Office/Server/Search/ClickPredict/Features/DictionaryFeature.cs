using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Office.Server.Search.ClickPredict.Collections;
using Microsoft.Office.Server.Search.ClickPredict.Gaussians;
using Microsoft.Office.Server.Search.ClickPredict.Time;

namespace Microsoft.Office.Server.Search.ClickPredict.Features;

public class DictionaryFeature<TData, TKey, TDictionary> : IFeature<TData>, IReadOnlyFeature where TDictionary : IDictionary<TKey, GaussianWithTime>, ICloneable<TDictionary>
{
	private int id;

	private string name;

	private Func<TData, TKey> extract;

	private TKey cachedKey;

	private bool hasCachedKey;

	private GaussianWithTime valueCache;

	private GaussianDictionaryOperations<TKey> dictOps = new GaussianDictionaryOperations<TKey>();

	private IGaussianShrinkageOps shrinkage;

	public int AdditionsSinceLastShrink { get; private set; }

	public TDictionary Dictionary { get; private set; }

	public GaussianWithTime Prior { get; private set; }

	public bool AlwaysUsePrior { get; set; }

	public int Id => id;

	public string Name => name;

	public int ValueCount => Dictionary.Count;

	public DictionaryFeature(int featureId, string featureName, TDictionary dictionary, IGaussianShrinkageOps shrinkage, Func<TData, TKey> extract)
	{
		AlwaysUsePrior = false;
		Prior = new GaussianWithTime(PriorDistributions.NonBias());
		id = featureId;
		name = featureName;
		Dictionary = dictionary;
		this.shrinkage = shrinkage;
		this.extract = extract;
	}

	public DictionaryFeature(int featureId, string featureName)
		: this(featureId, featureName, Activator.CreateInstance<TDictionary>(), (IGaussianShrinkageOps)new GaussianShrinkageOps(1, 1.0, 1, 0.0), (Func<TData, TKey>)((TData data) => ThrowInvalidOperation()))
	{
	}

	private static TKey ThrowInvalidOperation()
	{
		throw new InvalidOperationException();
	}

	private void ShrinkDictionary(double epsilon)
	{
		List<TKey> list = (from kvp in Dictionary
			where shrinkage.Distance(kvp.Value, Prior) < epsilon
			select kvp.Key).ToList();
		foreach (TKey item in list)
		{
			Dictionary.Remove(item);
		}
		AdditionsSinceLastShrink = 0;
	}

	private void RemoveOldValues(ModuloTimeOption currentTime, ushort maximumAge)
	{
		List<TKey> list = (from kvp in Dictionary
			where currentTime - kvp.Value.Time > maximumAge
			select kvp.Key).ToList();
		foreach (TKey item in list)
		{
			Dictionary.Remove(item);
		}
	}

	public virtual void ForceShrink(double epsilon)
	{
		ShrinkDictionary(epsilon);
	}

	public virtual IEnumerable<SerializedShrinkageCost> GetSerializedShrinkageCosts()
	{
		IEnumerable<FeatureValue<TKey>> values = Dictionary.Select((KeyValuePair<TKey, GaussianWithTime> kvp) => new FeatureValue<TKey>(kvp.Key, kvp.Value));
		return dictOps.GetSerializedShrinkageCosts(values, shrinkage, Prior);
	}

	public virtual void RemoveValuesByAge(ModuloTimeOption currentTime, ushort maximumAge)
	{
		RemoveOldValues(currentTime, maximumAge);
	}

	public virtual bool HasFeatureValue(TData data)
	{
		return Dictionary.ContainsKey(extract(data));
	}

	public virtual GaussianWithTime GetBelief(TData data)
	{
		if (!AlwaysUsePrior && Dictionary.TryGetValue(extract(data), out valueCache))
		{
			return valueCache;
		}
		return Prior;
	}

	public virtual void SetBelief(TData data, GaussianWithTime belief)
	{
		if (AlwaysUsePrior)
		{
			throw new InvalidOperationException("A feature cannot be updated when AlwaysUsePrior is True.");
		}
		TKey key = extract(data);
		if (Dictionary.ContainsKey(key))
		{
			TDictionary dictionary = Dictionary;
			dictionary[key] = belief;
			return;
		}
		if (shrinkage.AdditionsBetweenShrink > 0 && ++AdditionsSinceLastShrink >= shrinkage.AdditionsBetweenShrink && shrinkage.Epsilon > 0.0)
		{
			ShrinkDictionary(shrinkage.Epsilon);
		}
		Dictionary.Add(key, belief);
	}

	public virtual GaussianWithTime GetCachedBelief(TData data)
	{
		cachedKey = extract(data);
		hasCachedKey = true;
		if (!AlwaysUsePrior && Dictionary.TryGetValue(cachedKey, out valueCache))
		{
			return valueCache;
		}
		return Prior;
	}

	public virtual void SetCachedBelief(GaussianWithTime belief)
	{
		if (!hasCachedKey)
		{
			throw new InvalidOperationException("GetCachedBelief must be called before calling SetCachedBelief.");
		}
		if (AlwaysUsePrior)
		{
			throw new InvalidOperationException("A feature cannot be updated when AlwaysUsePrior is True.");
		}
		if (Dictionary.ContainsKey(cachedKey))
		{
			TDictionary dictionary = Dictionary;
			dictionary[cachedKey] = belief;
			return;
		}
		if (shrinkage.AdditionsBetweenShrink > 0 && ++AdditionsSinceLastShrink >= shrinkage.AdditionsBetweenShrink && shrinkage.Epsilon > 0.0)
		{
			ShrinkDictionary(shrinkage.Epsilon);
		}
		Dictionary.Add(cachedKey, belief);
	}

	public virtual IFeature<TData> Clone()
	{
		TDictionary dictionary = Dictionary.Clone();
		DictionaryFeature<TData, TKey, TDictionary> dictionaryFeature = new DictionaryFeature<TData, TKey, TDictionary>(id, name, dictionary, shrinkage.Clone(), extract);
		dictionaryFeature.AdditionsSinceLastShrink = AdditionsSinceLastShrink;
		return dictionaryFeature;
	}

	public virtual void SetValue(FeatureValue<object> value)
	{
		dictOps.SetValueUntyped(Dictionary, value);
	}

	public virtual void SetSerializedValue(SerializedFeatureValue value)
	{
		dictOps.SetSerializedValue(Dictionary, value);
	}

	public byte[] GetSerializedKey(TData data)
	{
		return dictOps.GetSerializedKey(extract(data));
	}

	public void FilterValues(Func<SerializedFeatureValue, bool> filter)
	{
		List<TKey> list = (from CombinedFeatureValue<TKey> value in dictOps.GetCombinedValues(Dictionary)
			where !filter(value.Value)
			select value.Key).ToList();
		foreach (TKey item in list)
		{
			Dictionary.Remove(item);
		}
	}

	public virtual IFeatureDifference DifferenceFrom(IFeature<TData> otherFeature)
	{
		DictionaryFeature<TData, TKey, TDictionary> dictionaryFeature = (DictionaryFeature<TData, TKey, TDictionary>)otherFeature;
		TDictionary dictionary = dictionaryFeature.Dictionary;
		TDictionary val = Dictionary.Clone();
		GaussianWithTime value = Prior;
		foreach (KeyValuePair<TKey, GaussianWithTime> item in Dictionary)
		{
			GaussianWithTime gaussianWithTime = (dictionary.TryGetValue(item.Key, out value) ? value : dictionaryFeature.Prior);
			if (item.Value.Equals(gaussianWithTime))
			{
				TKey key = item.Key;
				val.Remove(key);
			}
			else
			{
				TKey key2 = item.Key;
				GaussianWithTime value2 = new GaussianWithTime(item.Value.Value / gaussianWithTime.Value, item.Value.Time);
				val[key2] = value2;
			}
		}
		return new DictionaryFeatureDifference<TKey>(id, name, val);
	}

	public virtual void Add(IFeatureDifference difference)
	{
		IDictionary<TKey, GaussianWithTime> dictionary = ((DictionaryFeatureDifference<TKey>)difference).Dictionary;
		dictOps.Add(dictionary, Dictionary, Prior);
	}

	public IEnumerable<FeatureValue<object>> GetValues()
	{
		return dictOps.GetValuesUntyped(Dictionary);
	}

	public IEnumerable<SerializedFeatureValue> GetSerializedValues()
	{
		return dictOps.GetSerializedValues(Dictionary);
	}

	public IEnumerable<NamedFeatureValue> GetNamedValues()
	{
		return dictOps.GetNamedValues(Dictionary);
	}

	public void ReadFromBinary(BinaryReader reader)
	{
		dictOps.ReadBinary(reader, Dictionary);
	}

	public void WriteToBinary(BinaryWriter writer)
	{
		dictOps.WriteBinary(writer, Dictionary);
	}

	public IEnumerable<SerializedFeatureValue> StreamSerializedValues(BinaryReader reader)
	{
		return dictOps.StreamSerializedValues(reader);
	}

	public IEnumerable<NamedFeatureValue> StreamNamedValues(BinaryReader reader)
	{
		return dictOps.StreamNamedValues(reader);
	}

	public IEnumerable<FeatureValue<object>> StreamValues(BinaryReader reader)
	{
		return dictOps.StreamValuesUntyped(reader);
	}
}
