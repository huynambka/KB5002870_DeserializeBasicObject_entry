using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Office.Server.Search.ClickPredict.Collections;
using Microsoft.Office.Server.Search.ClickPredict.Gaussians;
using Microsoft.Office.Server.Search.ClickPredict.Time;

namespace Microsoft.Office.Server.Search.ClickPredict.Features;

public class DictionaryDeltaFeature<TData, TKey, TDictionary> : IDeltaFeature<TData>, IFeature<TData>, IReadOnlyFeature where TDictionary : IDictionary<TKey, GaussianWithTime>, ICloneable<TDictionary>
{
	private int id;

	private string name;

	private Func<TData, TKey> extract;

	private TKey cachedKey;

	private bool hasCachedKey;

	private int count;

	private GaussianWithTime priorCache;

	private GaussianWithTime deltaCache;

	private GaussianDictionaryOperations<TKey> dictOps = new GaussianDictionaryOperations<TKey>();

	private IGaussianShrinkageOps shrinkage;

	public int AdditionsSinceLastShrink { get; private set; }

	public GaussianWithTime Prior { get; private set; }

	public TDictionary PriorDictionary { get; private set; }

	public TDictionary DeltaDictionary { get; private set; }

	public bool AlwaysUsePrior { get; set; }

	public int Id => id;

	public string Name => name;

	public int ValueCount => count;

	public DictionaryDeltaFeature(int featureId, string featureName, TDictionary priorDictionary, TDictionary deltaDictionary, IGaussianShrinkageOps shrinkage, Func<TData, TKey> extract)
	{
		AlwaysUsePrior = false;
		Prior = new GaussianWithTime(PriorDistributions.NonBias());
		id = featureId;
		name = featureName;
		PriorDictionary = priorDictionary;
		DeltaDictionary = deltaDictionary;
		this.shrinkage = shrinkage;
		this.extract = extract;
		if (deltaDictionary.Count > 0)
		{
			count = EnumeratePosteriorValues().Count();
		}
		else
		{
			count = priorDictionary.Count;
		}
	}

	public DictionaryDeltaFeature(int featureId, string featureName)
		: this(featureId, featureName, Activator.CreateInstance<TDictionary>(), Activator.CreateInstance<TDictionary>(), (IGaussianShrinkageOps)new GaussianShrinkageOps(1, 1.0, 1, 0.0), (Func<TData, TKey>)((TData data) => ThrowInvalidOperation()))
	{
	}

	private static TKey ThrowInvalidOperation()
	{
		throw new InvalidOperationException();
	}

	private void ShrinkFeature(double epsilon)
	{
		List<TKey> list = (from value in EnumeratePosteriorValues()
			where shrinkage.Distance(value.Belief, Prior) < epsilon
			select value.Key).ToList();
		foreach (TKey item in list)
		{
			PriorDictionary.Remove(item);
			DeltaDictionary.Remove(item);
			count--;
		}
		AdditionsSinceLastShrink = 0;
	}

	private void RemoveOldValues(ModuloTimeOption currentTime, ushort maximumAge)
	{
		List<TKey> list = (from value in EnumeratePosteriorValues()
			where currentTime - value.Belief.Time > maximumAge
			select value.Key).ToList();
		foreach (TKey item in list)
		{
			PriorDictionary.Remove(item);
			DeltaDictionary.Remove(item);
			count--;
		}
	}

	public IEnumerable<FeatureValue<TKey>> EnumeratePosteriorValues()
	{
		Dictionary<TKey, bool> deltaKeysNoPrior = new Dictionary<TKey, bool>();
		foreach (TKey key4 in DeltaDictionary.Keys)
		{
			deltaKeysNoPrior.Add(key4, value: true);
		}
		foreach (KeyValuePair<TKey, GaussianWithTime> priorKvp in PriorDictionary)
		{
			TDictionary deltaDictionary = DeltaDictionary;
			KeyValuePair<TKey, GaussianWithTime> keyValuePair = priorKvp;
			if (deltaDictionary.TryGetValue(keyValuePair.Key, out var delta))
			{
				KeyValuePair<TKey, GaussianWithTime> keyValuePair2 = priorKvp;
				TKey key = keyValuePair2.Key;
				KeyValuePair<TKey, GaussianWithTime> keyValuePair3 = priorKvp;
				yield return new FeatureValue<TKey>(key, keyValuePair3.Value.Add(delta));
				KeyValuePair<TKey, GaussianWithTime> keyValuePair4 = priorKvp;
				deltaKeysNoPrior.Remove(keyValuePair4.Key);
			}
			else
			{
				KeyValuePair<TKey, GaussianWithTime> keyValuePair5 = priorKvp;
				TKey key2 = keyValuePair5.Key;
				KeyValuePair<TKey, GaussianWithTime> keyValuePair6 = priorKvp;
				yield return new FeatureValue<TKey>(key2, keyValuePair6.Value);
			}
		}
		foreach (TKey key3 in deltaKeysNoPrior.Keys)
		{
			GaussianWithTime delta = DeltaDictionary[key3];
			yield return new FeatureValue<TKey>(key3, Prior.Add(delta));
		}
	}

	private GaussianWithTime GetPosteriorBelief(TKey key)
	{
		if (!PriorDictionary.TryGetValue(key, out priorCache))
		{
			priorCache = Prior;
		}
		if (DeltaDictionary.TryGetValue(key, out deltaCache))
		{
			return priorCache.Add(deltaCache);
		}
		return priorCache;
	}

	private void SetBelief(TKey key, GaussianWithTime belief, bool allowShrink)
	{
		if (PriorDictionary.TryGetValue(key, out priorCache))
		{
			deltaCache = belief.DifferenceFrom(priorCache);
		}
		else
		{
			deltaCache = belief.DifferenceFrom(Prior);
			if (!DeltaDictionary.ContainsKey(key))
			{
				count++;
				AdditionsSinceLastShrink++;
				if (allowShrink && AdditionsSinceLastShrink > shrinkage.AdditionsBetweenShrink)
				{
					ShrinkFeature(shrinkage.Epsilon);
				}
			}
		}
		TDictionary deltaDictionary = DeltaDictionary;
		deltaDictionary[key] = deltaCache;
	}

	public IFeature<TData> GetPriorValues()
	{
		return new DictionaryFeature<TData, TKey, TDictionary>(id, name, PriorDictionary.Clone(), shrinkage, extract);
	}

	public IFeature<TData> GetPosteriorValues()
	{
		TDictionary dictionary = PriorDictionary.Clone();
		foreach (KeyValuePair<TKey, GaussianWithTime> item in DeltaDictionary)
		{
			TKey key = item.Key;
			if (dictionary.TryGetValue(key, out var value))
			{
				TKey key2 = item.Key;
				GaussianWithTime value2 = value.Add(item.Value);
				dictionary[key2] = value2;
			}
			else
			{
				TKey key3 = item.Key;
				GaussianWithTime value3 = Prior.Add(item.Value);
				dictionary[key3] = value3;
			}
		}
		return new DictionaryFeature<TData, TKey, TDictionary>(id, name, dictionary, shrinkage, extract);
	}

	public IFeatureDifference GetDeltas()
	{
		return new DictionaryFeatureDifference<TKey>(id, name, DeltaDictionary.Clone());
	}

	public void ApplyDeltas()
	{
		foreach (KeyValuePair<TKey, GaussianWithTime> item in DeltaDictionary)
		{
			if (PriorDictionary.TryGetValue(item.Key, out var value))
			{
				TDictionary priorDictionary = PriorDictionary;
				priorDictionary[item.Key] = value.Add(item.Value);
			}
			else
			{
				TDictionary priorDictionary2 = PriorDictionary;
				priorDictionary2[item.Key] = Prior.Add(item.Value);
			}
		}
		DeltaDictionary.Clear();
	}

	public void ForceShrink(double epsilon)
	{
		ShrinkFeature(epsilon);
	}

	public IEnumerable<SerializedShrinkageCost> GetSerializedShrinkageCosts()
	{
		return dictOps.GetSerializedShrinkageCosts(EnumeratePosteriorValues(), shrinkage, Prior);
	}

	public void RemoveValuesByAge(ModuloTimeOption currentTime, ushort maximumAge)
	{
		RemoveOldValues(currentTime, maximumAge);
	}

	public GaussianWithTime GetBelief(TData data)
	{
		if (AlwaysUsePrior)
		{
			return Prior;
		}
		TKey key = extract(data);
		return GetPosteriorBelief(key);
	}

	public void SetBelief(TData data, GaussianWithTime belief)
	{
		if (AlwaysUsePrior)
		{
			throw new InvalidOperationException("A feature cannot be updated when AlwaysUsePrior is True.");
		}
		TKey key = extract(data);
		SetBelief(key, belief, allowShrink: true);
	}

	public GaussianWithTime GetCachedBelief(TData data)
	{
		cachedKey = extract(data);
		hasCachedKey = true;
		if (AlwaysUsePrior)
		{
			return Prior;
		}
		return GetPosteriorBelief(cachedKey);
	}

	public void SetCachedBelief(GaussianWithTime belief)
	{
		if (!hasCachedKey)
		{
			throw new InvalidOperationException("You must call GetCachedBelief to cache a key before calling SetCachedBelief.");
		}
		if (AlwaysUsePrior)
		{
			throw new InvalidOperationException("A feature cannot be updated when AlwaysUsePrior is True.");
		}
		SetBelief(cachedKey, belief, allowShrink: true);
	}

	public IFeature<TData> Clone()
	{
		return new DictionaryDeltaFeature<TData, TKey, TDictionary>(id, name, PriorDictionary.Clone(), DeltaDictionary.Clone(), shrinkage, extract);
	}

	public void SetValue(FeatureValue<object> value)
	{
		SetBelief((TKey)value.Key, value.Belief, allowShrink: false);
	}

	public void SetSerializedValue(SerializedFeatureValue value)
	{
		SetBelief(dictOps.GetKey(value), value.Belief, allowShrink: false);
	}

	public byte[] GetSerializedKey(TData data)
	{
		return dictOps.GetSerializedKey(extract(data));
	}

	public void FilterValues(Func<SerializedFeatureValue, bool> filter)
	{
		List<TKey> list = (from CombinedFeatureValue<TKey> value in dictOps.GetCombinedValues(EnumeratePosteriorValues())
			where !filter(value.Value)
			select value.Key).ToList();
		foreach (TKey item in list)
		{
			PriorDictionary.Remove(item);
			DeltaDictionary.Remove(item);
		}
		count -= list.Count;
	}

	public IFeatureDifference DifferenceFrom(IFeature<TData> otherFeature)
	{
		return GetPosteriorValues().DifferenceFrom(otherFeature);
	}

	public void Add(IFeatureDifference difference)
	{
		IDictionary<TKey, GaussianWithTime> dictionary = ((DictionaryFeatureDifference<TKey>)difference).Dictionary;
		foreach (KeyValuePair<TKey, GaussianWithTime> item in dictionary)
		{
			bool flag = PriorDictionary.ContainsKey(item.Key);
			if (DeltaDictionary.TryGetValue(item.Key, out var value))
			{
				TDictionary deltaDictionary = DeltaDictionary;
				deltaDictionary[item.Key] = value.Add(item.Value);
				continue;
			}
			if (!flag)
			{
				count++;
			}
			TDictionary deltaDictionary2 = DeltaDictionary;
			deltaDictionary2[item.Key] = item.Value;
		}
	}

	public IEnumerable<FeatureValue<object>> GetValues()
	{
		foreach (FeatureValue<TKey> value in EnumeratePosteriorValues())
		{
			yield return new FeatureValue<object>(value.Key, value.Belief);
		}
	}

	public IEnumerable<SerializedFeatureValue> GetSerializedValues()
	{
		return dictOps.GetSerializedValues(EnumeratePosteriorValues());
	}

	public IEnumerable<NamedFeatureValue> GetNamedValues()
	{
		return dictOps.GetNamedValues(EnumeratePosteriorValues());
	}

	public void ReadFromBinary(BinaryReader reader)
	{
		dictOps.ReadBinary(reader, PriorDictionary);
		DeltaDictionary.Clear();
	}

	public void WriteToBinary(BinaryWriter writer)
	{
		int num = EnumeratePosteriorValues().Count();
		dictOps.WriteBinary(writer, EnumeratePosteriorValues(), num);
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
