using System;
using System.Collections;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPWeakReferenceDictionary<TKey, TValue> where TValue : class
{
	private sealed class SPWeakReferenceKey : WeakReference
	{
		private int hashCode;

		public SPWeakReferenceKey(object target)
			: base(target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			hashCode = target.GetHashCode();
		}

		public override int GetHashCode()
		{
			return hashCode;
		}

		public override bool Equals(object o)
		{
			if (object.ReferenceEquals(o, this))
			{
				return true;
			}
			return object.Equals(o, Target);
		}
	}

	private Hashtable m_Hashtable;

	private int m_Capacity;

	public int Count => m_Hashtable.Count;

	public int Capacity => m_Capacity;

	public SPWeakReferenceDictionary(int capacity)
	{
		m_Capacity = capacity;
		m_Hashtable = new Hashtable(capacity);
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		WeakReference weakReference = (WeakReference)m_Hashtable[key];
		if (weakReference != null)
		{
			value = (TValue)weakReference.Target;
			return value != null;
		}
		value = null;
		return false;
	}

	public void Add(TKey key, TValue value)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		m_Hashtable[new SPWeakReferenceKey(key)] = new WeakReference(value);
		GC.KeepAlive(key);
	}
}
