using System.Collections.Generic;

namespace Cobalt;

public class FilePropertiesUpdate
{
	private readonly Dictionary<string, PropertyValue> _updates = new Dictionary<string, PropertyValue>();

	private readonly HashSet<string> _removes = new HashSet<string>();

	public IEnumerable<KeyValuePair<string, PropertyValue>> Updates => _updates;

	public IEnumerable<string> Removes => _removes;

	public void Set(string key, PropertyValue value)
	{
		_updates[key] = value;
		_removes.Remove(key);
	}

	public void Remove(string key)
	{
		_removes.Add(key);
		_updates.Remove(key);
	}
}
