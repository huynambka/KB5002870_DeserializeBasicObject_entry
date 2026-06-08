using System;
using System.Collections.Generic;
using System.Linq;
using AngleSharp.Dom.Css;
using AngleSharp.Extensions;
using AngleSharp.Parser.Css;

namespace AngleSharp.Css.ValueConverters;

internal sealed class EndListValueConverter : IValueConverter
{
	private sealed class ListValue : IPropertyValue
	{
		private readonly IPropertyValue[] _values;

		private readonly CssValue _value;

		public string CssText => string.Join(", ", _values.Select((IPropertyValue m) => m.CssText));

		public CssValue Original => _value;

		public ListValue(IPropertyValue[] values, IEnumerable<CssToken> tokens)
		{
			_values = values;
			_value = new CssValue(tokens);
		}

		public CssValue ExtractFor(string name)
		{
			List<CssToken> list = new List<CssToken>();
			IPropertyValue[] values = _values;
			for (int i = 0; i < values.Length; i++)
			{
				CssValue cssValue = values[i].ExtractFor(name);
				if (cssValue != null)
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
	}

	private readonly IValueConverter _listConverter;

	private readonly IValueConverter _endConverter;

	public EndListValueConverter(IValueConverter listConverter, IValueConverter endConverter)
	{
		_listConverter = listConverter;
		_endConverter = endConverter;
	}

	public IPropertyValue Convert(IEnumerable<CssToken> value)
	{
		List<List<CssToken>> list = value.ToList();
		int num = list.Count - 1;
		IPropertyValue[] array = new IPropertyValue[num + 1];
		for (int i = 0; i < num; i++)
		{
			array[i] = _listConverter.Convert(list[i]);
			if (array[i] == null)
			{
				return null;
			}
		}
		array[num] = _endConverter.Convert(list[num]);
		if (array[num] == null)
		{
			return null;
		}
		return new ListValue(array, value);
	}

	public IPropertyValue Construct(CssProperty[] properties)
	{
		List<List<CssToken>>[] array = new List<List<CssToken>>[properties.Length];
		CssProperty[] array2 = new CssProperty[properties.Length];
		int num = 0;
		for (int i = 0; i < properties.Length; i++)
		{
			IPropertyValue declaredValue = properties[i].DeclaredValue;
			array[i] = ((declaredValue != null) ? declaredValue.Original.ToList() : new List<List<CssToken>>());
			array2[i] = Factory.Properties.CreateLonghand(properties[i].Name);
			num = Math.Max(num, array[i].Count);
		}
		IPropertyValue[] array3 = new IPropertyValue[num];
		for (int j = 0; j < num; j++)
		{
			for (int k = 0; k < array2.Length; k++)
			{
				List<List<CssToken>> list = array[k];
				IEnumerable<CssToken> enumerable;
				if (list.Count <= j)
				{
					enumerable = Enumerable.Empty<CssToken>();
				}
				else
				{
					IEnumerable<CssToken> enumerable2 = list[j];
					enumerable = enumerable2;
				}
				IEnumerable<CssToken> tokens = enumerable;
				array2[k].TrySetValue(new CssValue(tokens));
			}
			IValueConverter valueConverter = ((j < num - 1) ? _listConverter : _endConverter);
			array3[j] = valueConverter.Construct(array2);
		}
		return new ListValue(array3, Enumerable.Empty<CssToken>());
	}
}
