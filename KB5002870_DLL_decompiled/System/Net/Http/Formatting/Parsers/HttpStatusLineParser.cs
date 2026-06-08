using System.Globalization;
using System.Net.Http.Properties;
using System.Text;
using System.Web.Http;

namespace System.Net.Http.Formatting.Parsers;

internal class HttpStatusLineParser
{
	private enum HttpStatusLineState
	{
		BeforeVersionNumbers,
		MajorVersionNumber,
		MinorVersionNumber,
		StatusCode,
		ReasonPhrase,
		AfterCarriageReturn
	}

	internal const int MinStatusLineSize = 15;

	private const int DefaultTokenAllocation = 2048;

	private const int MaxStatusCode = 1000;

	private int _totalBytesConsumed;

	private int _maximumHeaderLength;

	private HttpStatusLineState _statusLineState;

	private HttpUnsortedResponse _httpResponse;

	private StringBuilder _currentToken = new StringBuilder(2048);

	public HttpStatusLineParser(HttpUnsortedResponse httpResponse, int maxStatusLineSize)
	{
		if (maxStatusLineSize < 15)
		{
			throw Error.ArgumentMustBeGreaterThanOrEqualTo("maxStatusLineSize", maxStatusLineSize, 15);
		}
		if (httpResponse == null)
		{
			throw Error.ArgumentNull("httpResponse");
		}
		_httpResponse = httpResponse;
		_maximumHeaderLength = maxStatusLineSize;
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
			return ParseStatusLine(buffer, bytesReady, ref bytesConsumed, ref _statusLineState, _maximumHeaderLength, ref _totalBytesConsumed, _currentToken, _httpResponse);
		}
		catch (Exception)
		{
			return ParserState.Invalid;
		}
	}

	private static ParserState ParseStatusLine(byte[] buffer, int bytesReady, ref int bytesConsumed, ref HttpStatusLineState statusLineState, int maximumHeaderLength, ref int totalBytesConsumed, StringBuilder currentToken, HttpUnsortedResponse httpResponse)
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
		string value4;
		string value5;
		string value7;
		string value8;
		switch (statusLineState)
		{
		case HttpStatusLineState.BeforeVersionNumbers:
		{
			num3 = bytesConsumed;
			while (buffer[bytesConsumed] != 47)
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
			string text = currentToken.ToString();
			if (string.CompareOrdinal("HTTP", text) != 0)
			{
				throw new FormatException(Error.Format(System.Net.Http.Properties.Resources.HttpInvalidVersion, text, "HTTP"));
			}
			currentToken.Clear();
			statusLineState = HttpStatusLineState.MajorVersionNumber;
			if (++bytesConsumed == num2)
			{
				break;
			}
			goto case HttpStatusLineState.MajorVersionNumber;
		}
		case HttpStatusLineState.MajorVersionNumber:
			num3 = bytesConsumed;
			while (buffer[bytesConsumed] != 46)
			{
				if (buffer[bytesConsumed] < 48 || buffer[bytesConsumed] > 57)
				{
					goto IL_0130;
				}
				if (++bytesConsumed != num2)
				{
					continue;
				}
				goto IL_0145;
			}
			if (bytesConsumed > num3)
			{
				string value6 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
				currentToken.Append(value6);
			}
			currentToken.Append('.');
			statusLineState = HttpStatusLineState.MinorVersionNumber;
			if (++bytesConsumed == num2)
			{
				break;
			}
			goto case HttpStatusLineState.MinorVersionNumber;
		case HttpStatusLineState.MinorVersionNumber:
			num3 = bytesConsumed;
			while (buffer[bytesConsumed] != 32)
			{
				if (buffer[bytesConsumed] < 48 || buffer[bytesConsumed] > 57)
				{
					goto IL_01c2;
				}
				if (++bytesConsumed != num2)
				{
					continue;
				}
				goto IL_01d7;
			}
			if (bytesConsumed > num3)
			{
				string value10 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
				currentToken.Append(value10);
			}
			httpResponse.Version = Version.Parse(currentToken.ToString());
			currentToken.Clear();
			statusLineState = HttpStatusLineState.StatusCode;
			if (++bytesConsumed == num2)
			{
				break;
			}
			goto case HttpStatusLineState.StatusCode;
		case HttpStatusLineState.StatusCode:
		{
			num3 = bytesConsumed;
			while (buffer[bytesConsumed] != 32)
			{
				if (buffer[bytesConsumed] < 48 || buffer[bytesConsumed] > 57)
				{
					goto IL_0265;
				}
				if (++bytesConsumed != num2)
				{
					continue;
				}
				goto IL_027a;
			}
			if (bytesConsumed > num3)
			{
				string value3 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
				currentToken.Append(value3);
			}
			int num4 = int.Parse(currentToken.ToString(), CultureInfo.InvariantCulture);
			if (num4 < 100 || num4 > 1000)
			{
				throw new FormatException(Error.Format(System.Net.Http.Properties.Resources.HttpInvalidStatusCode, num4, 100, 1000));
			}
			httpResponse.StatusCode = (HttpStatusCode)num4;
			currentToken.Clear();
			statusLineState = HttpStatusLineState.ReasonPhrase;
			if (++bytesConsumed == num2)
			{
				break;
			}
			goto case HttpStatusLineState.ReasonPhrase;
		}
		case HttpStatusLineState.ReasonPhrase:
			num3 = bytesConsumed;
			while (buffer[bytesConsumed] != 13)
			{
				if (buffer[bytesConsumed] < 32 || buffer[bytesConsumed] > 122)
				{
					goto IL_035e;
				}
				if (++bytesConsumed != num2)
				{
					continue;
				}
				goto IL_0373;
			}
			if (bytesConsumed > num3)
			{
				string value9 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
				currentToken.Append(value9);
			}
			httpResponse.ReasonPhrase = currentToken.ToString();
			currentToken.Clear();
			statusLineState = HttpStatusLineState.AfterCarriageReturn;
			if (++bytesConsumed == num2)
			{
				break;
			}
			goto case HttpStatusLineState.AfterCarriageReturn;
		case HttpStatusLineState.AfterCarriageReturn:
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
			IL_0145:
			value2 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
			currentToken.Append(value2);
			break;
			IL_0060:
			result = ParserState.Invalid;
			break;
			IL_0075:
			value4 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
			currentToken.Append(value4);
			break;
			IL_035e:
			result = ParserState.Invalid;
			break;
			IL_0373:
			value5 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
			currentToken.Append(value5);
			break;
			IL_027a:
			value7 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
			currentToken.Append(value7);
			break;
			IL_0265:
			result = ParserState.Invalid;
			break;
			IL_01d7:
			value8 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
			currentToken.Append(value8);
			break;
			IL_01c2:
			result = ParserState.Invalid;
			break;
			IL_0130:
			result = ParserState.Invalid;
			break;
		}
		totalBytesConsumed += bytesConsumed - num;
		return result;
	}
}
