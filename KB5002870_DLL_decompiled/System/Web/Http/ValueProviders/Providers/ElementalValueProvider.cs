using System.Globalization;

namespace System.Web.Http.ValueProviders.Providers;

internal sealed class ElementalValueProvider : IValueProvider
{
	public CultureInfo Culture { get; private set; }

	public string Name { get; private set; }

	public object RawValue { get; private set; }

	public ElementalValueProvider(string name, object rawValue, CultureInfo culture)
	{
		Name = name;
		RawValue = rawValue;
		Culture = culture;
	}

	public bool ContainsPrefix(string prefix)
	{
		return PrefixContainer.IsPrefixMatch(prefix, Name);
	}

	public ValueProviderResult GetValue(string key)
	{
		if (!string.Equals(key, Name, StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		return new ValueProviderResult(RawValue, Convert.ToString(RawValue, Culture), Culture);
	}
}
