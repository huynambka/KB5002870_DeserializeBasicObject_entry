using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal abstract class LiteralParser
{
	private sealed class DefaultLiteralParser : LiteralParser
	{
		internal override bool TryParseLiteral(Type targetType, string text, out object result)
		{
			targetType = Nullable.GetUnderlyingType(targetType) ?? targetType;
			if (TryRemoveFormattingAndConvert(text, typeof(byte[]), out result))
			{
				byte[] array = (byte[])result;
				if ((object)targetType == typeof(byte[]))
				{
					result = array;
					return true;
				}
				string text2 = Encoding.UTF8.GetString(array, 0, array.Length);
				return TryRemoveFormattingAndConvert(text2, targetType, out result);
			}
			if ((object)targetType == typeof(byte[]))
			{
				result = null;
				return false;
			}
			return TryRemoveFormattingAndConvert(text, targetType, out result);
		}

		private static bool TryRemoveFormattingAndConvert(string text, Type targetType, out object targetValue)
		{
			PrimitiveParser primitiveParser = Parsers[targetType];
			if (!primitiveParser.TryRemoveFormatting(ref text))
			{
				targetValue = null;
				return false;
			}
			return primitiveParser.TryConvert(text, out targetValue);
		}
	}

	private sealed class KeysAsSegmentsLiteralParser : LiteralParser
	{
		internal override bool TryParseLiteral(Type targetType, string text, out object result)
		{
			text = UnescapeLeadingDollarSign(text);
			targetType = Nullable.GetUnderlyingType(targetType) ?? targetType;
			return Parsers[targetType].TryConvert(text, out result);
		}

		private static string UnescapeLeadingDollarSign(string text)
		{
			if (text.Length > 1 && text[0] == '$')
			{
				text = text.Substring(1);
			}
			return text;
		}
	}

	private abstract class PrimitiveParser
	{
		private static readonly char[] XmlWhitespaceChars = new char[4] { ' ', '\t', '\n', '\r' };

		private readonly string prefix;

		private readonly string suffix;

		private readonly bool suffixRequired;

		private readonly Type expectedType;

		protected PrimitiveParser(Type expectedType, string suffix, bool suffixRequired)
			: this(expectedType)
		{
			prefix = null;
			this.suffix = suffix;
			this.suffixRequired = suffixRequired;
		}

		protected PrimitiveParser(Type expectedType, string prefix)
			: this(expectedType)
		{
			this.prefix = prefix;
			suffix = null;
			suffixRequired = false;
		}

		protected PrimitiveParser(Type expectedType)
		{
			this.expectedType = expectedType;
		}

		internal abstract bool TryConvert(string text, out object targetValue);

		internal virtual bool TryRemoveFormatting(ref string text)
		{
			if (prefix != null && !UriParserHelper.TryRemovePrefix(prefix, ref text))
			{
				return false;
			}
			if ((prefix != null || ValueOfTypeCanContainQuotes(expectedType)) && !UriParserHelper.TryRemoveQuotes(ref text))
			{
				return false;
			}
			if (suffix != null && !TryRemoveLiteralSuffix(suffix, ref text) && suffixRequired)
			{
				return false;
			}
			return true;
		}

		internal static bool TryRemoveLiteralSuffix(string suffix, ref string text)
		{
			text = text.Trim(XmlWhitespaceChars);
			if (text.Length <= suffix.Length || IsValidNumericConstant(text) || !text.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			text = text.Substring(0, text.Length - suffix.Length);
			return true;
		}

		private static bool ValueOfTypeCanContainQuotes(Type type)
		{
			return (object)type == typeof(string);
		}

		private static bool IsValidNumericConstant(string text)
		{
			if (!string.Equals(text, "INF", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "-INF", StringComparison.OrdinalIgnoreCase))
			{
				return string.Equals(text, "NaN", StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
	}

	private class DelegatingPrimitiveParser<T> : PrimitiveParser
	{
		private readonly Func<string, T> convertMethod;

		protected DelegatingPrimitiveParser(Func<string, T> convertMethod, string suffix, bool suffixRequired)
			: base(typeof(T), suffix, suffixRequired)
		{
			this.convertMethod = convertMethod;
		}

		private DelegatingPrimitiveParser(Func<string, T> convertMethod)
			: base(typeof(T))
		{
			this.convertMethod = convertMethod;
		}

		private DelegatingPrimitiveParser(Func<string, T> convertMethod, string prefix)
			: base(typeof(T), prefix)
		{
			this.convertMethod = convertMethod;
		}

		internal static DelegatingPrimitiveParser<T> WithoutMarkup(Func<string, T> convertMethod)
		{
			return new DelegatingPrimitiveParser<T>(convertMethod);
		}

		internal static DelegatingPrimitiveParser<T> WithPrefix(Func<string, T> convertMethod, string prefix)
		{
			return new DelegatingPrimitiveParser<T>(convertMethod, prefix);
		}

		internal static DelegatingPrimitiveParser<T> WithSuffix(Func<string, T> convertMethod, string suffix)
		{
			return WithSuffix(convertMethod, suffix, required: true);
		}

		internal static DelegatingPrimitiveParser<T> WithSuffix(Func<string, T> convertMethod, string suffix, bool required)
		{
			return new DelegatingPrimitiveParser<T>(convertMethod, suffix, required);
		}

		internal override bool TryConvert(string text, out object targetValue)
		{
			try
			{
				targetValue = convertMethod(text);
				return true;
			}
			catch (FormatException)
			{
				targetValue = default(T);
				return false;
			}
			catch (OverflowException)
			{
				targetValue = default(T);
				return false;
			}
		}
	}

	private sealed class DecimalPrimitiveParser : DelegatingPrimitiveParser<decimal>
	{
		internal DecimalPrimitiveParser()
			: base((Func<string, decimal>)ConvertDecimal, "M", suffixRequired: false)
		{
		}

		private static decimal ConvertDecimal(string text)
		{
			try
			{
				return XmlConvert.ToDecimal(text);
			}
			catch (FormatException)
			{
				if (decimal.TryParse(text, NumberStyles.Float, NumberFormatInfo.InvariantInfo, out var result))
				{
					return result;
				}
				throw;
			}
		}
	}

	private sealed class BinaryPrimitiveParser : PrimitiveParser
	{
		internal BinaryPrimitiveParser()
			: base(typeof(byte[]))
		{
		}

		internal override bool TryConvert(string text, out object targetValue)
		{
			try
			{
				targetValue = Convert.FromBase64String(text);
			}
			catch (FormatException)
			{
				targetValue = null;
				return false;
			}
			return true;
		}

		internal override bool TryRemoveFormatting(ref string text)
		{
			if (!UriParserHelper.TryRemovePrefix("binary", ref text))
			{
				return false;
			}
			if (!UriParserHelper.TryRemoveQuotes(ref text))
			{
				return false;
			}
			return true;
		}
	}

	private sealed class StringPrimitiveParser : PrimitiveParser
	{
		public StringPrimitiveParser()
			: base(typeof(string))
		{
		}

		internal override bool TryConvert(string text, out object targetValue)
		{
			targetValue = text;
			return true;
		}

		internal override bool TryRemoveFormatting(ref string text)
		{
			return UriParserHelper.TryRemoveQuotes(ref text);
		}
	}

	private sealed class DatePrimitiveParser : PrimitiveParser
	{
		public DatePrimitiveParser()
			: base(typeof(Date))
		{
		}

		internal override bool TryConvert(string text, out object targetValue)
		{
			Date? result2;
			bool result = EdmValueParser.TryParseDate(text, out result2);
			targetValue = result2;
			return result;
		}
	}

	private static readonly LiteralParser DefaultInstance = new DefaultLiteralParser();

	private static readonly LiteralParser KeysAsSegmentsInstance = new KeysAsSegmentsLiteralParser();

	private static readonly IDictionary<Type, PrimitiveParser> Parsers = new Dictionary<Type, PrimitiveParser>(ReferenceEqualityComparer<Type>.Instance)
	{
		{
			typeof(byte[]),
			new BinaryPrimitiveParser()
		},
		{
			typeof(string),
			new StringPrimitiveParser()
		},
		{
			typeof(decimal),
			new DecimalPrimitiveParser()
		},
		{
			typeof(Date),
			new DatePrimitiveParser()
		},
		{
			typeof(bool),
			DelegatingPrimitiveParser<bool>.WithoutMarkup(XmlConvert.ToBoolean)
		},
		{
			typeof(byte),
			DelegatingPrimitiveParser<byte>.WithoutMarkup(XmlConvert.ToByte)
		},
		{
			typeof(sbyte),
			DelegatingPrimitiveParser<sbyte>.WithoutMarkup(XmlConvert.ToSByte)
		},
		{
			typeof(short),
			DelegatingPrimitiveParser<short>.WithoutMarkup(XmlConvert.ToInt16)
		},
		{
			typeof(int),
			DelegatingPrimitiveParser<int>.WithoutMarkup(XmlConvert.ToInt32)
		},
		{
			typeof(DateTimeOffset),
			DelegatingPrimitiveParser<DateTimeOffset>.WithoutMarkup(XmlConvert.ToDateTimeOffset)
		},
		{
			typeof(Guid),
			DelegatingPrimitiveParser<Guid>.WithoutMarkup(XmlConvert.ToGuid)
		},
		{
			typeof(TimeSpan),
			DelegatingPrimitiveParser<TimeSpan>.WithPrefix(EdmValueParser.ParseDuration, "duration")
		},
		{
			typeof(long),
			DelegatingPrimitiveParser<long>.WithSuffix(XmlConvert.ToInt64, "L", required: false)
		},
		{
			typeof(float),
			DelegatingPrimitiveParser<float>.WithSuffix(XmlConvert.ToSingle, "f", required: false)
		},
		{
			typeof(double),
			DelegatingPrimitiveParser<double>.WithSuffix(XmlConvert.ToDouble, "D", required: false)
		}
	};

	internal static LiteralParser ForETags => DefaultInstance;

	internal static LiteralParser ForKeys(bool keyAsSegment)
	{
		if (!keyAsSegment)
		{
			return DefaultInstance;
		}
		return KeysAsSegmentsInstance;
	}

	internal abstract bool TryParseLiteral(Type targetType, string text, out object result);
}
