namespace Microsoft.SharePoint.Administration;

internal abstract class SPCache<K, V>
{
	internal bool Enabled;

	internal V this[K key]
	{
		get
		{
			if (!Enabled)
			{
				return default(V);
			}
			return GetValue(key);
		}
		set
		{
			if (Enabled)
			{
				SetValue(key, value);
			}
		}
	}

	internal bool Remove(K key)
	{
		if (!Enabled)
		{
			return false;
		}
		return RemoveByKey(key);
	}

	internal abstract bool Invalidate(K key);

	protected abstract V GetValue(K key);

	protected abstract void SetValue(K key, V value);

	protected abstract bool RemoveByKey(K key);
}
