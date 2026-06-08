using System.Collections;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;

namespace Microsoft.Ceres.NlpBase.Dictionaries.Util;

internal struct RecordAsReadOnlyDictionaryAdapter : IReadOnlyDictionary<string, string>, IReadOnlyCollection<KeyValuePair<string, string>>, IEnumerable<KeyValuePair<string, string>>, IEnumerable
{
	private readonly IRecord record;

	public int Count { get; private set; }

	public string this[string key] => ((object)record[key]).ToString();

	public IEnumerable<string> Keys
	{
		get
		{
			foreach (FieldOccurrence field in (IEnumerable<FieldOccurrence>)record.Descriptor.Type)
			{
				yield return field.Name;
			}
		}
	}

	public IEnumerable<string> Values
	{
		get
		{
			foreach (IField field in (IEnumerable<IField>)record)
			{
				yield return field.Value.ToString();
			}
		}
	}

	public RecordAsReadOnlyDictionaryAdapter(IRecord theRecord)
	{
		this = default(RecordAsReadOnlyDictionaryAdapter);
		record = theRecord;
		Count = ((IFieldTuple)record).Count;
	}

	public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
	{
		foreach (string key in Keys)
		{
			yield return new KeyValuePair<string, string>(key, ((object)record[key]).ToString());
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public bool ContainsKey(string key)
	{
		return record.Descriptor.Type.Contains(key);
	}

	public bool TryGetValue(string key, out string value)
	{
		if (!ContainsKey(key))
		{
			value = null;
			return false;
		}
		value = ((object)record[key]).ToString();
		return true;
	}
}
