using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;

namespace Microsoft.AnalysisServices.Streaming.Internal;

internal sealed class KeyedReferenceCountedEnumeration<TKey, TValue> : IDisposable, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable where TValue : class, IDisposable
{
	private sealed class Node : IDisposable
	{
		private readonly ConcurrentDictionary<TKey, Node> dictionary;

		private readonly TKey key;

		private int referenceCount;

		private Lazy<TValue> value;

		public TValue Value => value.Value;

		public Node(ConcurrentDictionary<TKey, Node> dictionary, TKey key, Func<TKey, TValue> valueFactory)
		{
			this.dictionary = dictionary;
			this.key = key;
			referenceCount = 1;
			Func<TValue> valueFactory2 = () => valueFactory(key);
			value = new Lazy<TValue>(valueFactory2);
		}

		private void DeleteReference()
		{
			if (Interlocked.Decrement(ref referenceCount) == 0)
			{
				ICollection<KeyValuePair<TKey, Node>> collection = dictionary;
				KeyValuePair<TKey, Node> item = new KeyValuePair<TKey, Node>(key, this);
				collection.Remove(item);
				if (value.IsValueCreated)
				{
					TValue val = value.Value;
					val.Dispose();
				}
			}
		}

		private void CloneReference()
		{
			if (!TryIncrementReferences())
			{
				throw new ObjectDisposedException("this");
			}
		}

		public void Dispose()
		{
			Lazy<TValue> lazy = Interlocked.CompareExchange(ref value, null, value);
			if (lazy != null && lazy.IsValueCreated)
			{
				TValue val = lazy.Value;
				val.Dispose();
			}
		}

		public TrackedObjectReference<TValue> GetReference()
		{
			return new TrackedObjectReference<TValue>(Value, DeleteReference, CloneReference);
		}

		public bool TryAddReference(out TrackedObjectReference<TValue> reference)
		{
			if (TryIncrementReferences())
			{
				reference = new TrackedObjectReference<TValue>(Value, DeleteReference, CloneReference);
				return true;
			}
			reference = null;
			return false;
		}

		private bool TryIncrementReferences()
		{
			int num = Thread.VolatileRead(ref referenceCount);
			while (num > 0)
			{
				int num2 = num;
				int num3 = num + 1;
				num = Interlocked.CompareExchange(ref referenceCount, num3, num2);
				if (num == num2)
				{
					return true;
				}
			}
			return false;
		}
	}

	private ConcurrentDictionary<TKey, Node> innerDictionary;

	public KeyedReferenceCountedEnumeration()
	{
		innerDictionary = new ConcurrentDictionary<TKey, Node>();
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		foreach (KeyValuePair<TKey, Node> kvp in innerDictionary)
		{
			KeyValuePair<TKey, Node> keyValuePair = kvp;
			TKey key = keyValuePair.Key;
			KeyValuePair<TKey, Node> keyValuePair2 = kvp;
			yield return new KeyValuePair<TKey, TValue>(key, keyValuePair2.Value.Value);
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public TrackedObjectReference<TValue> GetOrCreateReference(TKey key, Func<TKey, TValue> valueFactory)
	{
		Lazy<Node> newNode = new Lazy<Node>(() => new Node(innerDictionary, key, valueFactory));
		Node orAdd;
		do
		{
			orAdd = innerDictionary.GetOrAdd(key, (TKey k) => newNode.Value);
			if (newNode.IsValueCreated && newNode.Value == orAdd)
			{
				return newNode.Value.GetReference();
			}
			if (orAdd.TryAddReference(out var reference))
			{
				if (newNode.IsValueCreated)
				{
					newNode.Value.Dispose();
				}
				return reference;
			}
		}
		while (!innerDictionary.TryUpdate(key, newNode.Value, orAdd));
		return newNode.Value.GetReference();
	}

	public void Dispose()
	{
		foreach (KeyValuePair<TKey, Node> item in innerDictionary)
		{
			item.Value.Dispose();
		}
		innerDictionary.Clear();
		innerDictionary = null;
	}

	public bool TryGetReference(TKey key, out TrackedObjectReference<TValue> result)
	{
		result = null;
		if (innerDictionary.TryGetValue(key, out var value))
		{
			return value.TryAddReference(out result);
		}
		return false;
	}
}
