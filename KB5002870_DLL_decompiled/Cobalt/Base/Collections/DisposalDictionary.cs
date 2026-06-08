using System;
using System.Collections.Generic;
using System.Linq;

namespace Cobalt.Base.Collections;

public class DisposalDictionary<TKey, TValue> : DictionaryBase<TKey, TValue>, IDisposable where TValue : class, IDisposable
{
	private Dictionary<TKey, TValue> _dictionary = new Dictionary<TKey, TValue>();

	public bool DisposeEnabled { get; private set; }

	public override int Count => _dictionary.Count;

	public override bool IsReadOnly => false;

	public override TValue this[TKey key]
	{
		get
		{
			return _dictionary[key];
		}
		set
		{
			DisposeAnyExisting(key);
			_dictionary[key] = value;
		}
	}

	public override ICollection<TKey> Keys => _dictionary.Keys;

	public override ICollection<TValue> Values => _dictionary.Values;

	public DisposalDictionary(bool enableDispose = true)
	{
		DisposeEnabled = enableDispose;
	}

	public override IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return _dictionary.GetEnumerator();
	}

	public override void Add(KeyValuePair<TKey, TValue> item)
	{
		_dictionary.Add(item.Key, item.Value);
	}

	public override void Clear()
	{
		if (DisposeEnabled)
		{
			foreach (TValue value in _dictionary.Values)
			{
				TValue current = value;
				current?.Dispose();
			}
		}
		_dictionary.Clear();
	}

	public override bool Contains(KeyValuePair<TKey, TValue> item)
	{
		return _dictionary.Contains(item);
	}

	public override bool Remove(KeyValuePair<TKey, TValue> item)
	{
		DisposeAnyExisting(item.Key);
		return _dictionary.Remove(item.Key);
	}

	public override bool ContainsKey(TKey key)
	{
		return _dictionary.ContainsKey(key);
	}

	public override void Add(TKey key, TValue value)
	{
		DisposeAnyExisting(key);
		_dictionary.Add(key, value);
	}

	public override bool Remove(TKey key)
	{
		DisposeAnyExisting(key);
		return _dictionary.Remove(key);
	}

	public override bool TryGetValue(TKey key, out TValue value)
	{
		return _dictionary.TryGetValue(key, out value);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposing)
		{
			return;
		}
		if (_dictionary != null && DisposeEnabled)
		{
			foreach (TValue value in _dictionary.Values)
			{
				TValue current = value;
				current?.Dispose();
			}
		}
		_dictionary = null;
	}

	public void CopyMergeFrom(DisposalDictionary<TKey, TValue> source)
	{
		if (DisposeEnabled)
		{
			throw new InvalidOperationException("This instance must be configured without DisposeEnabled");
		}
		if (source.DisposeEnabled)
		{
			throw new InvalidOperationException("source must be configued without DisposeEnabled");
		}
		foreach (KeyValuePair<TKey, TValue> item in source)
		{
			this[item.Key] = item.Value;
		}
	}

	public void MoveFrom(DisposalDictionary<TKey, TValue> source)
	{
		foreach (KeyValuePair<TKey, TValue> item in source)
		{
			this[item.Key] = item.Value;
		}
		source._dictionary = new Dictionary<TKey, TValue>();
	}

	public void MoveFrom(DisposalDictionary<TKey, TValue> source, DisposalDictionary<TKey, TValue> replaced)
	{
		if (replaced == null)
		{
			throw new ArgumentNullException("replaced");
		}
		foreach (KeyValuePair<TKey, TValue> item in source)
		{
			if (_dictionary.TryGetValue(item.Key, out var value))
			{
				_dictionary[item.Key] = item.Value;
				replaced.Add(item.Key, value);
			}
			else
			{
				_dictionary.Add(item.Key, item.Value);
			}
		}
		source._dictionary = new Dictionary<TKey, TValue>();
	}

	public IEnumerable<TValue> GetValuesNoDisposeAndClear()
	{
		Dictionary<TKey, TValue>.ValueCollection values = _dictionary.Values;
		_dictionary = new Dictionary<TKey, TValue>();
		return values;
	}

	private void DisposeAnyExisting(TKey key)
	{
		if (DisposeEnabled && _dictionary.TryGetValue(key, out var value))
		{
			value?.Dispose();
		}
	}
}
