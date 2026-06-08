using System;
using System.Collections.Generic;
using AngleSharp.Dom.Css;
using AngleSharp.Extensions;
using AngleSharp.Parser.Css;

namespace AngleSharp.Css.ValueConverters;

internal sealed class IdentifierValueConverter : IValueConverter
{
	private sealed class IdentifierValue : IPropertyValue
	{
		private readonly string _identifier;

		private readonly CssValue _value;

		public string CssText => _identifier;

		public CssValue Original => _value;

		public IdentifierValue(string identifier, IEnumerable<CssToken> tokens)
		{
			_identifier = identifier;
			_value = new CssValue(tokens);
		}

		public CssValue ExtractFor(string name)
		{
			return _value;
		}
	}

	private readonly Func<IEnumerable<CssToken>, string> _converter;

	public IdentifierValueConverter(Func<IEnumerable<CssToken>, string> converter)
	{
		_converter = converter;
	}

	public IPropertyValue Convert(IEnumerable<CssToken> value)
	{
		string text = _converter(value);
		if (text == null)
		{
			return null;
		}
		return new IdentifierValue(text, value);
	}

	public IPropertyValue Construct(CssProperty[] properties)
	{
		return properties.Guard<IdentifierValue>();
	}
}
internal sealed class IdentifierValueConverter<T> : IValueConverter
{
	private sealed class IdentifierValue : IPropertyValue
	{
		private readonly string _identifier;

		private readonly T _value;

		private readonly CssValue _original;

		public string CssText => _identifier;

		public CssValue Original => _original;

		public IdentifierValue(string identifier, T value, IEnumerable<CssToken> tokens)
		{
			_identifier = identifier;
			_value = value;
			_original = new CssValue(tokens);
		}

		public CssValue ExtractFor(string name)
		{
			return _original;
		}
	}

	private readonly string _identifier;

	private readonly T _result;

	public IdentifierValueConverter(string identifier, T result)
	{
		_identifier = identifier;
		_result = result;
	}

	public IPropertyValue Convert(IEnumerable<CssToken> value)
	{
		if (!value.Is(_identifier))
		{
			return null;
		}
		return new IdentifierValue(_identifier, _result, value);
	}

	public IPropertyValue Construct(CssProperty[] properties)
	{
		return properties.Guard<IdentifierValue>();
	}
}
