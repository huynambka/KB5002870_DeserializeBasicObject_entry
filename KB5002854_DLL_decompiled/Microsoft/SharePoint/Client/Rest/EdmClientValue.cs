using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Client.Rest;

internal class EdmClientValue : ClientValue
{
	private static Dictionary<Type, Func<EdmParserNode, object>> s_converter;

	private EdmParserNode m_parserNode;

	internal override bool? IsNull => m_parserNode.TokenType == Tokens.Null;

	static EdmClientValue()
	{
		s_converter = new Dictionary<Type, Func<EdmParserNode, object>>();
		s_converter[typeof(object)] = FuncToObject;
		s_converter[typeof(bool)] = FuncToBoolean;
		s_converter[typeof(byte)] = FuncToByte;
		s_converter[typeof(sbyte)] = FuncToSByte;
		s_converter[typeof(short)] = FuncToInt16;
		s_converter[typeof(ushort)] = FuncToUInt16;
		s_converter[typeof(int)] = FuncToInt32;
		s_converter[typeof(uint)] = FuncToUInt32;
		s_converter[typeof(long)] = FuncToInt64;
		s_converter[typeof(ulong)] = FuncToUInt64;
		s_converter[typeof(Guid)] = FuncToGuid;
		s_converter[typeof(string)] = FuncToString;
		s_converter[typeof(char)] = FuncToChar;
		s_converter[typeof(float)] = FuncToSingle;
		s_converter[typeof(double)] = FuncToDouble;
		s_converter[typeof(decimal)] = FuncToDecimal;
		s_converter[typeof(DateTime)] = FuncToDateTime;
		s_converter[typeof(DateTimeOffset)] = FuncToDateTimeOffset;
		s_converter[typeof(TimeSpan)] = FuncToTimeSpan;
		s_converter[typeof(byte[])] = FuncToByteArray;
		s_converter[typeof(Uri)] = FuncToUri;
	}

	private static object FuncToObject(EdmParserNode node)
	{
		if (IsNullNode(node))
		{
			return null;
		}
		return node.ValueObject;
	}

	private static object FuncToBoolean(EdmParserNode node)
	{
		return Convert.ToBoolean(node.Value, CultureInfo.InvariantCulture);
	}

	private static object FuncToByte(EdmParserNode node)
	{
		return Convert.ToByte(node.Value, CultureInfo.InvariantCulture);
	}

	private static object FuncToSByte(EdmParserNode node)
	{
		return Convert.ToSByte(node.Value, CultureInfo.InvariantCulture);
	}

	private static object FuncToInt16(EdmParserNode node)
	{
		return Convert.ToInt16(node.Value, CultureInfo.InvariantCulture);
	}

	private static object FuncToUInt16(EdmParserNode node)
	{
		return Convert.ToUInt16(node.Value, CultureInfo.InvariantCulture);
	}

	private static object FuncToInt32(EdmParserNode node)
	{
		return Convert.ToInt32(node.Value, CultureInfo.InvariantCulture);
	}

	private static object FuncToUInt32(EdmParserNode node)
	{
		return Convert.ToUInt32(node.Value, CultureInfo.InvariantCulture);
	}

	private static object FuncToInt64(EdmParserNode node)
	{
		return Convert.ToInt64(node.Value, CultureInfo.InvariantCulture);
	}

	private static object FuncToUInt64(EdmParserNode node)
	{
		return Convert.ToUInt64(node.Value, CultureInfo.InvariantCulture);
	}

	private static object FuncToGuid(EdmParserNode node)
	{
		return new Guid(node.Value);
	}

	private static object FuncToString(EdmParserNode node)
	{
		if (IsNullNode(node))
		{
			return null;
		}
		return node.Value;
	}

	private static object FuncToChar(EdmParserNode node)
	{
		if (node.TokenType != Tokens.String)
		{
			throw new InvalidClientQueryException(Resources.GetString("InvalidEdmValue", node.TokenValue));
		}
		return node.Value[0];
	}

	private static object FuncToUri(EdmParserNode node)
	{
		if (IsNullNode(node))
		{
			return null;
		}
		return new Uri(node.Value, UriKind.RelativeOrAbsolute);
	}

	private static object FuncToSingle(EdmParserNode node)
	{
		return float.Parse(node.Value, CultureInfo.InvariantCulture);
	}

	private static object FuncToDouble(EdmParserNode node)
	{
		return double.Parse(node.Value, CultureInfo.InvariantCulture);
	}

	private static object FuncToDecimal(EdmParserNode node)
	{
		return decimal.Parse(node.Value, CultureInfo.InvariantCulture);
	}

	private static object FuncToDateTime(EdmParserNode node)
	{
		return DateTime.Parse(node.Value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
	}

	private static object FuncToDateTimeOffset(EdmParserNode node)
	{
		return DateTimeOffset.Parse(node.Value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
	}

	private static object FuncToTimeSpan(EdmParserNode node)
	{
		return XmlConvert.ToTimeSpan(node.Value);
	}

	private static object FuncToByteArray(EdmParserNode node)
	{
		if (IsNullNode(node))
		{
			return null;
		}
		return ODataUtility.ParseHexBinary(node.Value);
	}

	private static bool IsNullNode(EdmParserNode node)
	{
		return node.TokenType == Tokens.Null;
	}

	internal EdmClientValue(RestRequestProcessor requestProcessor, ProxyContext proxyContext, EdmParserNode edmParserNode)
		: base(proxyContext)
	{
		if (requestProcessor == null)
		{
			throw new ArgumentNullException("requestProcessor");
		}
		if (edmParserNode == null)
		{
			throw new ArgumentNullException("edmParserNode");
		}
		m_parserNode = edmParserNode;
	}

	public override T ConvertTo<T>()
	{
		try
		{
			if (s_converter.TryGetValue(typeof(T), out var value))
			{
				return (T)value(m_parserNode);
			}
			if (typeof(T).IsEnum)
			{
				Type enumUnderlyingType = typeof(T).GetEnumUnderlyingType();
				if (s_converter.TryGetValue(enumUnderlyingType, out value))
				{
					object obj = value(m_parserNode);
					return (T)obj;
				}
			}
		}
		catch (FormatException ex)
		{
			base.ProxyContext.ServiceHost.SendTraceTag(2213446u, TraceLevel.Error, ex.ToString());
			throw new InvalidClientQueryException(ex.Message);
		}
		catch (ArgumentException ex2)
		{
			base.ProxyContext.ServiceHost.SendTraceTag(2213447u, TraceLevel.Error, ex2.ToString());
			throw new InvalidClientQueryException(ex2.Message);
		}
		catch (OverflowException ex3)
		{
			base.ProxyContext.ServiceHost.SendTraceTag(2213448u, TraceLevel.Error, ex3.ToString());
			throw new InvalidClientQueryException(ex3.Message);
		}
		throw new InvalidClientQueryException(Resources.GetString("CannotDeserializeData", typeof(T).FullName));
	}

	internal override object ConvertTo(Type expectedType)
	{
		try
		{
			if (s_converter.TryGetValue(expectedType, out var value))
			{
				return value(m_parserNode);
			}
			if (expectedType.IsEnum)
			{
				Type enumUnderlyingType = expectedType.GetEnumUnderlyingType();
				if (s_converter.TryGetValue(enumUnderlyingType, out value))
				{
					return value(m_parserNode);
				}
			}
		}
		catch (FormatException ex)
		{
			base.ProxyContext.ServiceHost.SendTraceTag(2213449u, TraceLevel.Error, ex.ToString());
			throw new InvalidClientQueryException(ex.Message);
		}
		catch (ArgumentException ex2)
		{
			base.ProxyContext.ServiceHost.SendTraceTag(2213450u, TraceLevel.Error, ex2.ToString());
			throw new InvalidClientQueryException(ex2.Message);
		}
		catch (OverflowException ex3)
		{
			base.ProxyContext.ServiceHost.SendTraceTag(2213451u, TraceLevel.Error, ex3.ToString());
			throw new InvalidClientQueryException(ex3.Message);
		}
		throw new InvalidClientQueryException(Resources.GetString("CannotDeserializeData", expectedType.FullName));
	}
}
