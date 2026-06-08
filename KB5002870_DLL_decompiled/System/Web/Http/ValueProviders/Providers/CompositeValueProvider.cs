using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace System.Web.Http.ValueProviders.Providers;

public class CompositeValueProvider : Collection<IValueProvider>, IEnumerableValueProvider, IValueProvider
{
	public CompositeValueProvider()
	{
	}

	public CompositeValueProvider(IList<IValueProvider> list)
		: base(list)
	{
	}

	public virtual bool ContainsPrefix(string prefix)
	{
		using (IEnumerator<IValueProvider> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				IValueProvider current = enumerator.Current;
				if (current.ContainsPrefix(prefix))
				{
					return true;
				}
			}
		}
		return false;
	}

	public virtual ValueProviderResult GetValue(string key)
	{
		int count = base.Items.Count;
		for (int i = 0; i < count; i++)
		{
			IValueProvider valueProvider = base.Items[i];
			ValueProviderResult value = valueProvider.GetValue(key);
			if (value != null)
			{
				return value;
			}
		}
		return null;
	}

	public virtual IDictionary<string, string> GetKeysFromPrefix(string prefix)
	{
		using (IEnumerator<IValueProvider> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				IValueProvider current = enumerator.Current;
				IDictionary<string, string> keysFromPrefixFromProvider = GetKeysFromPrefixFromProvider(current, prefix);
				if (keysFromPrefixFromProvider != null && keysFromPrefixFromProvider.Count > 0)
				{
					return keysFromPrefixFromProvider;
				}
			}
		}
		return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
	}

	internal static IDictionary<string, string> GetKeysFromPrefixFromProvider(IValueProvider provider, string prefix)
	{
		if (!(provider is IEnumerableValueProvider enumerableValueProvider))
		{
			return null;
		}
		return enumerableValueProvider.GetKeysFromPrefix(prefix);
	}

	protected override void InsertItem(int index, IValueProvider item)
	{
		if (item == null)
		{
			throw Error.ArgumentNull("item");
		}
		base.InsertItem(index, item);
	}

	protected override void SetItem(int index, IValueProvider item)
	{
		if (item == null)
		{
			throw Error.ArgumentNull("item");
		}
		base.SetItem(index, item);
	}
}
