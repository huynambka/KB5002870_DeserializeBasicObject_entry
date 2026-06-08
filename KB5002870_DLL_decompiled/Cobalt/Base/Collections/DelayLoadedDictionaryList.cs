using System;
using System.Collections.Generic;

namespace Cobalt.Base.Collections;

public class DelayLoadedDictionaryList<TKey, TElement, TId> : IDelayLoadedDictionaryList<TKey, TElement, TId>, IDelayLoadedList<TElement, TId> where TElement : class, IObjectWithId<TId> where TId : IEquatable<TId>
{
	private struct ElementAccessor : IDelayLoadedListElementAccessor<TElement, TId>
	{
		private readonly DelayLoadedDictionaryList<TKey, TElement, TId> _list;

		private readonly TKey _key;

		private readonly TId _id;

		public TId Id => _id;

		public TElement LoadedElement
		{
			get
			{
				_list._loadedElements.TryGetValue(_key, out var node);
				return node;
			}
		}

		public ElementAccessor(DelayLoadedDictionaryList<TKey, TElement, TId> list, TKey key, TId id)
		{
			_list = list;
			_key = key;
			_id = id;
		}

		public void SetLoaded(TElement loadedElement)
		{
			_list.SetLoaded(_key, loadedElement);
		}
	}

	private ISortedDictionary<TKey, TId> _keyToId;

	private readonly BidirectionalDictionary<TKey, TElement> _loadedElements;

	public int Count => _keyToId.Count;

	public int CountOfLoaded => _loadedElements.Count;

	public bool AreAllLoaded => Count == CountOfLoaded;

	public IEnumerable<TId> ElementIds => _keyToId.Values;

	public IEnumerable<TElement> LoadedElements => _loadedElements.Nodes;

	public ICollection<TKey> Keys => _keyToId.Keys;

	public ICollection<KeyValuePair<TKey, TId>> KeysAndIds => _keyToId;

	public DelayLoadedDictionaryList(ISortedDictionary<TKey, TId> keyToId)
	{
		if (keyToId == null)
		{
			throw new ArgumentNullException("keyToId");
		}
		_keyToId = keyToId;
		_loadedElements = new BidirectionalDictionary<TKey, TElement>();
	}

	public IDelayLoadedListElementAccessor<TElement, TId> GetAccessor(int index)
	{
		KeyValuePair<TKey, TId> atIndex = _keyToId.GetAtIndex(index);
		return new ElementAccessor(this, atIndex.Key, atIndex.Value);
	}

	public IEnumerable<IDelayLoadedListElementAccessor<TElement, TId>> GetAccessors()
	{
		foreach (KeyValuePair<TKey, TId> kv in _keyToId)
		{
			DelayLoadedDictionaryList<TKey, TElement, TId> list = this;
			KeyValuePair<TKey, TId> keyValuePair = kv;
			TKey key = keyValuePair.Key;
			KeyValuePair<TKey, TId> keyValuePair2 = kv;
			yield return new ElementAccessor(list, key, keyValuePair2.Value);
		}
	}

	public int IndexOf(TId id)
	{
		throw new NotImplementedException();
	}

	public int IndexOf(TElement element)
	{
		if (!_loadedElements.TryGetValue(element, out var key))
		{
			return -1;
		}
		return _keyToId.IndexOfKey(key);
	}

	public TId GetElementId(int index)
	{
		return _keyToId.GetAtIndex(index).Value;
	}

	public TElement GetLoadedElement(int index)
	{
		if (!_loadedElements.TryGetValue(_keyToId.GetAtIndex(index).Key, out var node))
		{
			throw new InvalidOperationException();
		}
		return node;
	}

	public bool IsLoaded(int index)
	{
		return _loadedElements.ContainsKey(_keyToId.GetAtIndex(index).Key);
	}

	public void SetLoaded(int index, TElement element)
	{
		if (index > _keyToId.Count)
		{
			throw new ArgumentOutOfRangeException();
		}
		KeyValuePair<TKey, TId> atIndex = _keyToId.GetAtIndex(index);
		if (_loadedElements.ContainsKey(atIndex.Key))
		{
			throw new InvalidOperationException("Element is already loaded");
		}
		if (!EqualityComparer<TId>.Default.Equals(element.Id, atIndex.Value))
		{
			throw new InvalidOperationException("Invalid element id for this index");
		}
		_loadedElements.Add(atIndex.Key, element);
	}

	public void SetElement(int index, TElement element)
	{
		OnBeforeUpdate();
		KeyValuePair<TKey, TId> atIndex = _keyToId.GetAtIndex(index);
		_keyToId.SetAtIndex(index, element.Id);
		_loadedElements[atIndex.Key] = element;
	}

	public void Add(TElement element)
	{
		throw new NotSupportedException("Element must be added by key");
	}

	public void Add(TId id)
	{
		throw new NotSupportedException("Element must be added by key");
	}

	public void Insert(int index, TElement element)
	{
		throw new NotSupportedException("Element must be added by key");
	}

	public void Insert(int index, TId id)
	{
		throw new NotSupportedException("Element must be added by key");
	}

	public void RemoveAt(int index)
	{
		OnBeforeUpdate();
		TKey key = _keyToId.GetAtIndex(index).Key;
		_keyToId.Remove(key);
		_loadedElements.Remove(key);
	}

	public void RemoveRange(int index, int count)
	{
		OnBeforeUpdate();
		for (int i = 0; i < count; i = checked(i + 1))
		{
			RemoveAt(index);
		}
	}

	public IDelayLoadedList<TElement, TId> Clone()
	{
		throw new NotImplementedException();
	}

	public TId GetElementId(TKey key)
	{
		return _keyToId[key];
	}

	public bool TryGetElementId(TKey key, out TId id)
	{
		return _keyToId.TryGetValue(key, out id);
	}

	public TKey GetElementKey(int index)
	{
		return _keyToId.GetAtIndex(index).Key;
	}

	public TKey GetElementKey(TElement element)
	{
		if (!_loadedElements.TryGetValue(element, out var key))
		{
			throw new InvalidOperationException();
		}
		return key;
	}

	public IEnumerable<KeyValuePair<TKey, ValueTuple<TId, TElement>>> EnumerateGreaterThanOrEqual(TKey key)
	{
		foreach (KeyValuePair<TKey, TId> kv in _keyToId.EnumerateGreaterThanOrEqual(key))
		{
			BidirectionalDictionary<TKey, TElement> loadedElements = _loadedElements;
			KeyValuePair<TKey, TId> keyValuePair = kv;
			if (loadedElements.TryGetValue(keyValuePair.Key, out var element))
			{
				KeyValuePair<TKey, TId> keyValuePair2 = kv;
				TKey key2 = keyValuePair2.Key;
				KeyValuePair<TKey, TId> keyValuePair3 = kv;
				yield return new KeyValuePair<TKey, ValueTuple<TId, TElement>>(key2, new ValueTuple<TId, TElement>(keyValuePair3.Value, element));
			}
			else
			{
				KeyValuePair<TKey, TId> keyValuePair4 = kv;
				TKey key3 = keyValuePair4.Key;
				KeyValuePair<TKey, TId> keyValuePair5 = kv;
				yield return new KeyValuePair<TKey, ValueTuple<TId, TElement>>(key3, new ValueTuple<TId, TElement>(keyValuePair5.Value, null));
			}
		}
	}

	public IEnumerable<KeyValuePair<TKey, ValueTuple<TId, TElement>>> EnumerateLessThanOrEqual(TKey key)
	{
		foreach (KeyValuePair<TKey, TId> kv in _keyToId.EnumerateLessThanOrEqual(key))
		{
			BidirectionalDictionary<TKey, TElement> loadedElements = _loadedElements;
			KeyValuePair<TKey, TId> keyValuePair = kv;
			if (loadedElements.TryGetValue(keyValuePair.Key, out var element))
			{
				KeyValuePair<TKey, TId> keyValuePair2 = kv;
				TKey key2 = keyValuePair2.Key;
				KeyValuePair<TKey, TId> keyValuePair3 = kv;
				yield return new KeyValuePair<TKey, ValueTuple<TId, TElement>>(key2, new ValueTuple<TId, TElement>(keyValuePair3.Value, element));
			}
			else
			{
				KeyValuePair<TKey, TId> keyValuePair4 = kv;
				TKey key3 = keyValuePair4.Key;
				KeyValuePair<TKey, TId> keyValuePair5 = kv;
				yield return new KeyValuePair<TKey, ValueTuple<TId, TElement>>(key3, new ValueTuple<TId, TElement>(keyValuePair5.Value, null));
			}
		}
	}

	public bool ContainsKey(TKey key)
	{
		return _keyToId.ContainsKey(key);
	}

	public TElement GetLoadedElement(TKey key, bool nullIfNotExist)
	{
		if (!_keyToId.ContainsKey(key))
		{
			if (nullIfNotExist)
			{
				return null;
			}
			throw new KeyNotFoundException();
		}
		if (!_loadedElements.TryGetValue(key, out var node))
		{
			throw new InvalidOperationException("Element is not loaded");
		}
		return node;
	}

	public bool IsLoaded(TKey key)
	{
		return _loadedElements.ContainsKey(key);
	}

	public void SetLoaded(TKey key, TElement element)
	{
		if (!EqualityComparer<TId>.Default.Equals(_keyToId[key], element.Id))
		{
			throw new InvalidOperationException("Element must match unloaded element id");
		}
		if (_loadedElements.ContainsKey(key))
		{
			throw new InvalidOperationException("Element is already loaded");
		}
		_loadedElements.Add(key, element);
	}

	public void Add(TKey key, TElement element)
	{
		OnBeforeUpdate();
		_keyToId.Add(key, element.Id);
		_loadedElements.Add(key, element);
	}

	public void RemoveAt(TKey key)
	{
		OnBeforeUpdate();
		if (!_keyToId.ContainsKey(key))
		{
			throw new KeyNotFoundException();
		}
		_keyToId.Remove(key);
		_loadedElements.Remove(key);
	}

	public IDelayLoadedDictionaryList<TKey, TElement, TId> Clone2()
	{
		throw new NotImplementedException();
	}

	protected virtual void OnBeforeUpdate()
	{
	}

	protected void Substitute(ISortedDictionary<TKey, TId> keyToId)
	{
		_keyToId = keyToId;
	}
}
