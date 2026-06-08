using System.Net.Http.Properties;
using System.Text;
using System.Web.Http;

namespace System.Net.Http.Formatting.Parsers;

internal class HttpRequestLineParser
{
	private enum HttpRequestLineState
	{
		RequestMethod,
		RequestUri,
		BeforeVersionNumbers,
		MajorVersionNumber,
		MinorVersionNumber,
		AfterCarriageReturn
	}

	internal const int MinRequestLineSize = 14;

	private const int DefaultTokenAllocation = 2048;

	private int _totalBytesConsumed;

	private int _maximumHeaderLength;

	private HttpRequestLineState _requestLineState;

	private HttpUnsortedRequest _httpRequest;

	private StringBuilder _currentToken = new StringBuilder(2048);

	public HttpRequestLineParser(HttpUnsortedRequest httpRequest, int maxRequestLineSize)
	{
		if (maxRequestLineSize < 14)
		{
			throw Error.ArgumentMustBeGreaterThanOrEqualTo("maxRequestLineSize", maxRequestLineSize, 14);
		}
		if (httpRequest == null)
		{
			throw Error.ArgumentNull("httpRequest");
		}
		_httpRequest = httpRequest;
		_maximumHeaderLength = maxRequestLineSize;
	}

	public ParserState ParseBuffer(byte[] buffer, int bytesReady, ref int bytesConsumed)
	{
		if (buffer == null)
		{
			throw Error.ArgumentNull("buffer");
		}
		ParserState result = ParserState.NeedMoreData;
		if (bytesConsumed >= bytesReady)
		{
			return result;
		}
		try
		{
			return ParseRequestLine(buffer, bytesReady, ref bytesConsumed, ref _requestLineState, _maximumHeaderLength, ref _totalBytesConsumed, _currentToken, _httpRequest);
		}
		catch (Exception)
		{
			return ParserState.Invalid;
		}
	}

	private static ParserState ParseRequestLine(byte[] buffer, int bytesReady, ref int bytesConsumed, ref HttpRequestLineState requestLineState, int maximumHeaderLength, ref int totalBytesConsumed, StringBuilder currentToken, HttpUnsortedRequest httpRequest)
	{
		int num = bytesConsumed;
		ParserState result = ParserState.DataTooBig;
		int num2 = ((maximumHeaderLength <= 0) ? int.MaxValue : (maximumHeaderLength - totalBytesConsumed + bytesConsumed));
		if (bytesReady < num2)
		{
			result = ParserState.NeedMoreData;
			num2 = bytesReady;
		}
		int num3;
		string value2;
		string value5;
		string value6;
		string value8;
		string value10;
		switch (requestLineState)
		{
		case HttpRequestLineState.RequestMethod:
			num3 = bytesConsumed;
			while (buffer[bytesConsumed] != 32)
			{
				if (buffer[bytesConsumed] < 33 || buffer[bytesConsumed] > 122)
				{
					goto IL_0060;
				}
				if (++bytesConsumed != num2)
				{
					continue;
				}
				goto IL_0075;
			}
			if (bytesConsumed > num3)
			{
				string value = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
				currentToken.Append(value);
			}
			httpRequest.Method = new HttpMethod(currentToken.ToString());
			currentToken.Clear();
			requestLineState = HttpRequestLineState.RequestUri;
			if (++bytesConsumed == num2)
			{
				break;
			}
			goto case HttpRequestLineState.RequestUri;
		case HttpRequestLineState.RequestUri:
			num3 = bytesConsumed;
			while (buffer[bytesConsumed] != 32)
			{
				if (buffer[bytesConsumed] == 13)
				{
					goto IL_00fb;
				}
				if (++bytesConsumed != num2)
				{
					continue;
				}
				goto IL_0110;
			}
			if (bytesConsumed > num3)
			{
				string value4 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
				currentToken.Append(value4);
			}
			if (currentToken.Length == 0)
			{
				throw new FormatException(System.Net.Http.Properties.Resources.HttpMessageParserEmptyUri);
			}
			httpRequest.RequestUri = currentToken.ToString();
			currentToken.Clear();
			requestLineState = HttpRequestLineState.BeforeVersionNumbers;
			if (++bytesConsumed == num2)
			{
				break;
			}
			goto case HttpRequestLineState.BeforeVersionNumbers;
		case HttpRequestLineState.BeforeVersionNumbers:
		{
			num3 = bytesConsumed;
			while (buffer[bytesConsumed] != 47)
			{
				if (buffer[bytesConsumed] < 33 || buffer[bytesConsumed] > 122)
				{
					goto IL_01ad;
				}
				if (++bytesConsumed != num2)
				{
					continue;
				}
				goto IL_01c2;
			}
			if (bytesConsumed > num3)
			{
				string value9 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
				currentToken.Append(value9);
			}
			string text = currentToken.ToString();
			if (string.CompareOrdinal("HTTP", text) != 0)
			{
				throw new FormatException(Error.Format(System.Net.Http.Properties.Resources.HttpInvalidVersion, text, "HTTP"));
			}
			currentToken.Clear();
			requestLineState = HttpRequestLineState.MajorVersionNumber;
			if (++bytesConsumed == num2)
			{
				break;
			}
			goto case HttpRequestLineState.MajorVersionNumber;
		}
		case HttpRequestLineState.MajorVersionNumber:
			num3 = bytesConsumed;
			while (buffer[bytesConsumed] != 46)
			{
				if (buffer[bytesConsumed] < 48 || buffer[bytesConsumed] > 57)
				{
					goto IL_027d;
				}
				if (++bytesConsumed != num2)
				{
					continue;
				}
				goto IL_0292;
			}
			if (bytesConsumed > num3)
			{
				string value3 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
				currentToken.Append(value3);
			}
			currentToken.Append('.');
			requestLineState = HttpRequestLineState.MinorVersionNumber;
			if (++bytesConsumed == num2)
			{
				break;
			}
			goto case HttpRequestLineState.MinorVersionNumber;
		case HttpRequestLineState.MinorVersionNumber:
			num3 = bytesConsumed;
			while (buffer[bytesConsumed] != 13)
			{
				if (buffer[bytesConsumed] < 48 || buffer[bytesConsumed] > 57)
				{
					goto IL_030f;
				}
				if (++bytesConsumed != num2)
				{
					continue;
				}
				goto IL_0324;
			}
			if (bytesConsumed > num3)
			{
				string value7 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
				currentToken.Append(value7);
			}
			httpRequest.Version = Version.Parse(currentToken.ToString());
			currentToken.Clear();
			requestLineState = HttpRequestLineState.AfterCarriageReturn;
			if (++bytesConsumed == num2)
			{
				break;
			}
			goto case HttpRequestLineState.AfterCarriageReturn;
		case HttpRequestLineState.AfterCarriageReturn:
			{
				if (buffer[bytesConsumed] != 10)
				{
					result = ParserState.Invalid;
					break;
				}
				result = ParserState.Done;
				bytesConsumed++;
				break;
			}
			IL_00fb:
			result = ParserState.Invalid;
			break;
			IL_0075:
			value2 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
			currentToken.Append(value2);
			break;
			IL_0060:
			result = ParserState.Invalid;
			break;
			IL_0324:
			value5 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
			currentToken.Append(value5);
			break;
			IL_030f:
			result = ParserState.Invalid;
			break;
			IL_0292:
			value6 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
			currentToken.Append(value6);
			break;
			IL_027d:
			result = ParserState.Invalid;
			break;
			IL_01c2:
			value8 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
			currentToken.Append(value8);
			break;
			IL_01ad:
			result = ParserState.Invalid;
			break;
			IL_0110:
			value10 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
			currentToken.Append(value10);
			break;
		}
		totalBytesConsumed += bytesConsumed - num;
		return result;
	}
}
