using System.Collections.Generic;
using System.IO;
using Microsoft.Office.Server.Search.ClickPredict.Gaussians;

namespace Microsoft.Office.Server.Search.ClickPredict.Features;

public class DictionaryFeatureDifference<TKey> : IFeatureDifference
{
	private int id;

	private string name;

	private GaussianDictionaryOperations<TKey> dictOps = new GaussianDictionaryOperations<TKey>();

	public IDictionary<TKey, GaussianWithTime> Dictionary { get; private set; }

	public int Id => id;

	public string Name => name;

	public int ValueCount => Dictionary.Count;

	public DictionaryFeatureDifference(int featureId, string featureName, IDictionary<TKey, GaussianWithTime> dictionary)
	{
		id = featureId;
		name = featureName;
		Dictionary = dictionary;
	}

	public IEnumerable<FeatureValue<object>> GetValues()
	{
		return dictOps.GetValuesUntyped(Dictionary);
	}

	public void SetValue(FeatureValue<object> value)
	{
		dictOps.SetValueUntyped(Dictionary, value);
	}

	public IEnumerable<SerializedFeatureValue> GetSerializedValues()
	{
		return dictOps.GetSerializedValues(Dictionary);
	}

	public void SetSerializedValue(SerializedFeatureValue value)
	{
		dictOps.SetSerializedValue(Dictionary, value);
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

	public void Add(IFeatureDifference difference)
	{
		IDictionary<TKey, GaussianWithTime> dictionary = ((DictionaryFeatureDifference<TKey>)difference).Dictionary;
		dictOps.Add(dictionary, Dictionary, new GaussianWithTime(new Gaussian(0.0, 0.0)));
	}
}
