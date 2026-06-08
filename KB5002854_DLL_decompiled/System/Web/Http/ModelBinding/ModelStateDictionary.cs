using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.ModelBinding;

[Serializable]
public class ModelStateDictionary : IDictionary<string, ModelState>, ICollection<KeyValuePair<string, ModelState>>, IEnumerable<KeyValuePair<string, ModelState>>, IEnumerable
{
	private readonly Dictionary<string, ModelState> _innerDictionary;

	public int Count => _innerDictionary.Count;

	public bool IsReadOnly => ((ICollection<KeyValuePair<string, ModelState>>)_innerDictionary).IsReadOnly;

	public bool IsValid => Values.All((ModelState modelState) => modelState.Errors.Count == 0);

	public ICollection<string> Keys => _innerDictionary.Keys;

	public ICollection<ModelState> Values => _innerDictionary.Values;

	public ModelState this[string key]
	{
		get
		{
			_innerDictionary.TryGetValue(key, out var value);
			return value;
		}
		set
		{
			_innerDictionary[key] = value;
		}
	}

	public ModelStateDictionary()
	{
		_innerDictionary = new Dictionary<string, ModelState>(StringComparer.OrdinalIgnoreCase);
	}

	public ModelStateDictionary(ModelStateDictionary dictionary)
	{
		if (dictionary == null)
		{
			throw Error.ArgumentNull("dictionary");
		}
		_innerDictionary = new Dictionary<string, ModelState>(dictionary, StringComparer.OrdinalIgnoreCase);
	}

	public void Add(KeyValuePair<string, ModelState> item)
	{
		((ICollection<KeyValuePair<string, ModelState>>)_innerDictionary).Add(item);
	}

	public void Add(string key, ModelState value)
	{
		_innerDictionary.Add(key, value);
	}

	public void AddModelError(string key, Exception exception)
	{
		GetModelStateForKey(key).Errors.Add(exception);
	}

	public void AddModelError(string key, string errorMessage)
	{
		GetModelStateForKey(key).Errors.Add(errorMessage);
	}

	public void Clear()
	{
		_innerDictionary.Clear();
	}

	public bool Contains(KeyValuePair<string, ModelState> item)
	{
		return ((ICollection<KeyValuePair<string, ModelState>>)_innerDictionary).Contains(item);
	}

	public bool ContainsKey(string key)
	{
		return _innerDictionary.ContainsKey(key);
	}

	public void CopyTo(KeyValuePair<string, ModelState>[] array, int arrayIndex)
	{
		((ICollection<KeyValuePair<string, ModelState>>)_innerDictionary).CopyTo(array, arrayIndex);
	}

	public IEnumerator<KeyValuePair<string, ModelState>> GetEnumerator()
	{
		return _innerDictionary.GetEnumerator();
	}

	private ModelState GetModelStateForKey(string key)
	{
		if (key == null)
		{
			throw Error.ArgumentNull("key");
		}
		if (!TryGetValue(key, out var value))
		{
			value = (this[key] = new ModelState());
		}
		return value;
	}

	public bool IsValidField(string key)
	{
		if (key == null)
		{
			throw Error.ArgumentNull("key");
		}
		foreach (KeyValuePair<string, ModelState> item in this.FindKeysWithPrefix(key))
		{
			if (item.Value.Errors.Count != 0)
			{
				return false;
			}
		}
		return true;
	}

	public void Merge(ModelStateDictionary dictionary)
	{
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<string, ModelState> item in dictionary)
		{
			this[item.Key] = item.Value;
		}
	}

	public bool Remove(KeyValuePair<string, ModelState> item)
	{
		return ((ICollection<KeyValuePair<string, ModelState>>)_innerDictionary).Remove(item);
	}

	public bool Remove(string key)
	{
		return _innerDictionary.Remove(key);
	}

	public void SetModelValue(string key, ValueProviderResult value)
	{
		GetModelStateForKey(key).Value = value;
	}

	public bool TryGetValue(string key, out ModelState value)
	{
		return _innerDictionary.TryGetValue(key, out value);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable)_innerDictionary).GetEnumerator();
	}
}
