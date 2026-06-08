using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AngleSharp.Dom.Css;
using AngleSharp.Extensions;
using AngleSharp.Parser.Css;

namespace AngleSharp.Css.ValueConverters;

internal sealed class OrderedOptionsConverter : IValueConverter
{
	private sealed class OptionsValue : IPropertyValue, IEnumerable<IPropertyValue>, IEnumerable
	{
		private readonly IPropertyValue[] _options;

		private readonly CssValue _original;

		public string CssText => string.Join(" ", from m in _options
			where !string.IsNullOrEmpty(m.CssText)
			select m.CssText);

		public CssValue Original => _original;

		public OptionsValue(IPropertyValue[] options, IEnumerable<CssToken> tokens)
		{
			_options = options;
			_original = new CssValue(tokens);
		}

		public CssValue ExtractFor(string name)
		{
			List<CssToken> list = new List<CssToken>();
			IPropertyValue[] options = _options;
			for (int i = 0; i < options.Length; i++)
			{
				CssValue cssValue = options[i].ExtractFor(name);
				if (cssValue != null && cssValue.Count > 0)
				{
					if (list.Count > 0)
					{
						list.Add(CssToken.Whitespace);
					}
					list.AddRange(cssValue);
				}
			}
			return new CssValue(list);
		}

		IEnumerator<IPropertyValue> IEnumerable<IPropertyValue>.GetEnumerator()
		{
			IPropertyValue[] options = _options;
			for (int i = 0; i < options.Length; i++)
			{
				yield return options[i];
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return _options.GetEnumerator();
		}
	}

	private readonly IValueConverter[] _converters;

	public OrderedOptionsConverter(params IValueConverter[] converters)
	{
		_converters = converters;
	}

	public IPropertyValue Convert(IEnumerable<CssToken> value)
	{
		List<CssToken> list = new List<CssToken>(value);
		IPropertyValue[] array = new IPropertyValue[_converters.Length];
		for (int i = 0; i < _converters.Length; i++)
		{
			array[i] = _converters[i].VaryStart(list);
			if (array[i] == null)
			{
				return null;
			}
		}
		if (list.Count != 0)
		{
			return null;
		}
		return new OptionsValue(array, value);
	}

	public IPropertyValue Construct(CssProperty[] properties)
	{
		IPropertyValue propertyValue = properties.Guard<OptionsValue>();
		if (propertyValue == null)
		{
			IPropertyValue[] array = new IPropertyValue[_converters.Length];
			for (int i = 0; i < _converters.Length; i++)
			{
				IPropertyValue propertyValue2 = _converters[i].Construct(properties);
				if (propertyValue2 == null)
				{
					return null;
				}
				array[i] = propertyValue2;
			}
			propertyValue = new OptionsValue(array, Enumerable.Empty<CssToken>());
		}
		return propertyValue;
	}
}
