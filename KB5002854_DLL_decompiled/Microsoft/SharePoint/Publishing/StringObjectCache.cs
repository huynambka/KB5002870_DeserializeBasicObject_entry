using System.Reflection;

namespace Microsoft.SharePoint.Publishing;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class StringObjectCache<V> : ObjectCache<string, V>
{
	private bool alwaysUCaseStrings;

	public bool AlwaysUCaseStrings
	{
		get
		{
			return alwaysUCaseStrings;
		}
		set
		{
			alwaysUCaseStrings = value;
		}
	}

	public override V this[string key]
	{
		get
		{
			if (AlwaysUCaseStrings)
			{
				return base[key.ToUpperInvariant()];
			}
			return base[key];
		}
		set
		{
			if (AlwaysUCaseStrings)
			{
				base[key.ToUpperInvariant()] = value;
			}
			else
			{
				base[key] = value;
			}
		}
	}

	public StringObjectCache(string cacheName)
		: base(cacheName)
	{
	}

	public override bool ContainsKey(string key)
	{
		if (AlwaysUCaseStrings)
		{
			return base.ContainsKey(key.ToUpperInvariant());
		}
		return base.ContainsKey(key);
	}

	public override void RemoveKey(string key)
	{
		if (AlwaysUCaseStrings)
		{
			base.RemoveKey(key.ToUpperInvariant());
		}
		else
		{
			base.RemoveKey(key);
		}
	}

	public override bool TryGetValue(string key, out V value)
	{
		if (AlwaysUCaseStrings)
		{
			return base.TryGetValue(key.ToUpperInvariant(), out value);
		}
		return base.TryGetValue(key, out value);
	}

	public virtual V GetValueDontUpperCase(string key)
	{
		return base[key];
	}
}
