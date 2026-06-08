using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal class RelationshipDetectionHelperObject
{
	private struct KeyValuePair
	{
		public object Key;

		public object Value;
	}

	private List<KeyValuePair> _cache;

	internal object GetAttachedValue(object key)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		if (_cache == null)
		{
			return null;
		}
		for (int i = 0; i < _cache.Count; i++)
		{
			KeyValuePair keyValuePair = _cache[i];
			if (keyValuePair.Key == key)
			{
				return keyValuePair.Value;
			}
		}
		return null;
	}

	internal void SetAttachedValue(object key, object value)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		if (_cache == null)
		{
			_cache = new List<KeyValuePair>();
		}
		KeyValuePair keyValuePair = new KeyValuePair
		{
			Key = key,
			Value = value
		};
		for (int i = 0; i < _cache.Count; i++)
		{
			if (_cache[i].Key == key)
			{
				_cache[i] = keyValuePair;
				return;
			}
		}
		_cache.Add(keyValuePair);
	}
}
