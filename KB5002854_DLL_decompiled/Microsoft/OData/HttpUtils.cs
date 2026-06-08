using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;

namespace Microsoft.OData;

internal static class HttpUtils
{
	private struct CharsetPart
	{
		internal readonly string Charset;

		internal readonly int Quality;

		internal CharsetPart(string charset, int quality)
		{
			Charset = charset;
			Quality = quality;
		}
	}

	internal static IList<KeyValuePair<string, string>> ReadMimeType(string contentType, out string mediaTypeName, out string mediaTypeCharset)
	{
		if (string.IsNullOrEmpty(contentType))
		{
			throw new ODataContentTypeException(Strings.HttpUtils_ContentTypeMissing);
		}
		IList<KeyValuePair<ODataMediaType, string>> list = ReadMediaTypes(contentType);
		if (list.Count != 1)
		{
			throw new ODataContentTypeException(Strings.HttpUtils_NoOrMoreThanOneContentTypeSpecified(contentType));
		}
		ODataMediaType key = list[0].Key;
		MediaTypeUtils.CheckMediaTypeForWildCards(key);
		mediaTypeName = key.FullTypeName;
		mediaTypeCharset = list[0].Value;
		if (key.Parameters == null)
		{
			return null;
		}
		return key.Parameters.ToList();
	}

	internal static string BuildContentType(ODataMediaType mediaType, Encoding encoding)
	{
		return mediaType.ToText(encoding);
	}

	internal static IList<KeyValuePair<ODataMediaType, string>> MediaTypesFromString(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return ReadMediaTypes(text);
	}

	internal static bool CompareMediaTypeNames(string mediaTypeName1, string mediaTypeName2)
	{
		return string.Equals(mediaTypeName1, mediaTypeName2, StringComparison.OrdinalIgnoreCase);
	}

	internal static bool CompareMediaTypeParameterNames(string parameterName1, string parameterName2)
	{
		return string.Equals(parameterName1, parameterName2, StringComparison.OrdinalIgnoreCase);
	}

	internal static Encoding EncodingFromAcceptableCharsets(string acceptableCharsets, ODataMediaType mediaType, Encoding utf8Encoding, Encoding defaultEncoding)
	{
		Encoding encoding = null;
		if (!string.IsNullOrEmpty(acceptableCharsets))
		{
			CharsetPart[] array = new List<CharsetPart>(AcceptCharsetParts(acceptableCharsets)).ToArray();
			KeyValuePair<int, CharsetPart>[] array2 = array.StableSort((CharsetPart x, CharsetPart y) => y.Quality - x.Quality);
			KeyValuePair<int, CharsetPart>[] array3 = array2;
			foreach (KeyValuePair<int, CharsetPart> keyValuePair in array3)
			{
				CharsetPart value = keyValuePair.Value;
				if (value.Quality > 0)
				{
					if (string.Compare("utf-8", value.Charset, StringComparison.OrdinalIgnoreCase) == 0)
					{
						encoding = utf8Encoding;
						break;
					}
					encoding = GetEncodingFromCharsetName(value.Charset);
					if (encoding != null)
					{
						break;
					}
				}
			}
		}
		if (encoding == null)
		{
			encoding = mediaType.SelectEncoding();
			if (encoding == null)
			{
				return defaultEncoding;
			}
		}
		return encoding;
	}

	internal static void ReadQualityValue(string text, ref int textIndex, out int qualityValue)
	{
		char c = text[textIndex++];
		switch (c)
		{
		case '0':
			qualityValue = 0;
			break;
		case '1':
			qualityValue = 1;
			break;
		default:
			throw new ODataContentTypeException(Strings.HttpUtils_InvalidQualityValueStartChar(text, c));
		}
		if (textIndex < text.Length && text[textIndex] == '.')
		{
			textIndex++;
			int num = 1000;
			while (num > 1 && textIndex < text.Length)
			{
				char c2 = text[textIndex];
				int num2 = DigitToInt32(c2);
				if (num2 < 0)
				{
					break;
				}
				textIndex++;
				num /= 10;
				qualityValue *= 10;
				qualityValue += num2;
			}
			qualityValue *= num;
			if (qualityValue > 1000)
			{
				throw new ODataContentTypeException(Strings.HttpUtils_InvalidQualityValue(qualityValue / 1000, text));
			}
		}
		else
		{
			qualityValue *= 1000;
		}
	}

	internal static void ValidateHttpMethod(string httpMethodString)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(httpMethodString, "httpMethodString");
		if (string.CompareOrdinal(httpMethodString, "GET") != 0 && string.CompareOrdinal(httpMethodString, "DELETE") != 0 && string.CompareOrdinal(httpMethodString, "PATCH") != 0 && string.CompareOrdinal(httpMethodString, "POST") != 0 && string.CompareOrdinal(httpMethodString, "PUT") != 0)
		{
			throw new ODataException(Strings.HttpUtils_InvalidHttpMethodString(httpMethodString));
		}
	}

	internal static bool IsQueryMethod(string httpMethod)
	{
		return string.CompareOrdinal(httpMethod, "GET") == 0;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "This is a large switch on all the Http response codes; no complexity here.")]
	internal static string GetStatusMessage(int statusCode)
	{
		return statusCode switch
		{
			100 => "Continue", 
			101 => "Switching Protocols", 
			200 => "OK", 
			201 => "Created", 
			202 => "Accepted", 
			203 => "Non-Authoritative Information", 
			204 => "No Content", 
			205 => "Reset Content", 
			206 => "Partial Content", 
			300 => "Multiple Choices", 
			301 => "Moved Permanently", 
			302 => "Found", 
			303 => "See Other", 
			304 => "Not Modified", 
			305 => "Use Proxy", 
			307 => "Temporary Redirect", 
			400 => "Bad Request", 
			401 => "Unauthorized", 
			402 => "Payment Required", 
			403 => "Forbidden", 
			404 => "Not Found", 
			405 => "Method Not Allowed", 
			406 => "Not Acceptable", 
			407 => "Proxy Authentication Required", 
			408 => "Request Time-out", 
			409 => "Conflict", 
			410 => "Gone", 
			411 => "Length Required", 
			412 => "Precondition Failed", 
			413 => "Request Entity Too Large", 
			414 => "Request-URI Too Large", 
			415 => "Unsupported Media Type", 
			416 => "Requested range not satisfiable", 
			417 => "Expectation Failed", 
			500 => "Internal Server Error", 
			501 => "Not Implemented", 
			502 => "Bad Gateway", 
			503 => "Service Unavailable", 
			504 => "Gateway Time-out", 
			505 => "HTTP Version not supported", 
			_ => "Unknown Status Code", 
		};
	}

	internal static Encoding GetEncodingFromCharsetName(string charsetName)
	{
		try
		{
			return Encoding.GetEncoding(charsetName);
		}
		catch (ArgumentException)
		{
			return null;
		}
	}

	internal static string ReadTokenOrQuotedStringValue(string headerName, string headerText, ref int textIndex, out bool isQuotedString, Func<string, Exception> createException)
	{
		StringBuilder stringBuilder = new StringBuilder();
		isQuotedString = false;
		if (textIndex < headerText.Length && headerText[textIndex] == '"')
		{
			textIndex++;
			isQuotedString = true;
		}
		char c = '\0';
		while (textIndex < headerText.Length)
		{
			c = headerText[textIndex];
			if (c == '\\' || c == '"')
			{
				if (!isQuotedString)
				{
					throw createException(Strings.HttpUtils_EscapeCharWithoutQuotes(headerName, headerText, textIndex, c));
				}
				textIndex++;
				if (c == '"')
				{
					break;
				}
				if (textIndex >= headerText.Length)
				{
					throw createException(Strings.HttpUtils_EscapeCharAtEnd(headerName, headerText, textIndex, c));
				}
				c = headerText[textIndex];
			}
			else
			{
				if (!isQuotedString && !IsHttpToken(c))
				{
					break;
				}
				if (isQuotedString && !IsValidInQuotedHeaderValue(c))
				{
					throw createException(Strings.HttpUtils_InvalidCharacterInQuotedParameterValue(headerName, headerText, textIndex, c));
				}
			}
			stringBuilder.Append(c);
			textIndex++;
		}
		if (isQuotedString && c != '"')
		{
			throw createException(Strings.HttpUtils_ClosingQuoteNotFound(headerName, headerText, textIndex));
		}
		return stringBuilder.ToString();
	}

	internal static bool SkipWhitespace(string text, ref int textIndex)
	{
		while (textIndex < text.Length && char.IsWhiteSpace(text, textIndex))
		{
			textIndex++;
		}
		return textIndex == text.Length;
	}

	private static IEnumerable<CharsetPart> AcceptCharsetParts(string headerValue)
	{
		bool commaRequired = false;
		int headerIndex = 0;
		while (headerIndex < headerValue.Length && !SkipWhitespace(headerValue, ref headerIndex))
		{
			if (headerValue[headerIndex] == ',')
			{
				commaRequired = false;
				headerIndex++;
				continue;
			}
			if (commaRequired)
			{
				throw new ODataContentTypeException(Strings.HttpUtils_MissingSeparatorBetweenCharsets(headerValue));
			}
			int headerStart = headerIndex;
			int headerNameEnd = headerStart;
			bool endReached = ReadToken(headerValue, ref headerNameEnd);
			if (headerNameEnd == headerIndex)
			{
				throw new ODataContentTypeException(Strings.HttpUtils_InvalidCharsetName(headerValue));
			}
			int qualityValue;
			int headerEnd;
			if (endReached)
			{
				qualityValue = 1000;
				headerEnd = headerNameEnd;
			}
			else
			{
				char c = headerValue[headerNameEnd];
				if (!IsHttpSeparator(c))
				{
					throw new ODataContentTypeException(Strings.HttpUtils_InvalidSeparatorBetweenCharsets(headerValue));
				}
				if (c == ';')
				{
					if (ReadLiteral(headerValue, headerNameEnd, ";q="))
					{
						throw new ODataContentTypeException(Strings.HttpUtils_UnexpectedEndOfQValue(headerValue));
					}
					headerEnd = headerNameEnd + 3;
					ReadQualityValue(headerValue, ref headerEnd, out qualityValue);
				}
				else
				{
					qualityValue = 1000;
					headerEnd = headerNameEnd;
				}
			}
			yield return new CharsetPart(headerValue.Substring(headerStart, headerNameEnd - headerStart), qualityValue);
			commaRequired = true;
			headerIndex = headerEnd;
		}
	}

	private static IList<KeyValuePair<ODataMediaType, string>> ReadMediaTypes(string text)
	{
		List<KeyValuePair<string, string>> parameters = null;
		List<KeyValuePair<ODataMediaType, string>> list = new List<KeyValuePair<ODataMediaType, string>>();
		int textIndex = 0;
		while (!SkipWhitespace(text, ref textIndex))
		{
			ReadMediaTypeAndSubtype(text, ref textIndex, out var type, out var subType);
			string charset = null;
			while (!SkipWhitespace(text, ref textIndex))
			{
				if (text[textIndex] == ',')
				{
					textIndex++;
					break;
				}
				if (text[textIndex] != ';')
				{
					throw new ODataContentTypeException(Strings.HttpUtils_MediaTypeRequiresSemicolonBeforeParameter(text));
				}
				textIndex++;
				if (SkipWhitespace(text, ref textIndex))
				{
					break;
				}
				ReadMediaTypeParameter(text, ref textIndex, ref parameters, ref charset);
			}
			list.Add(new KeyValuePair<ODataMediaType, string>(new ODataMediaType(type, subType, parameters), charset));
			parameters = null;
		}
		return list;
	}

	private static void ReadMediaTypeParameter(string text, ref int textIndex, ref List<KeyValuePair<string, string>> parameters, ref string charset)
	{
		int num = textIndex;
		bool flag = ReadToken(text, ref textIndex);
		string text2 = text.Substring(num, textIndex - num);
		if (text2.Length == 0)
		{
			throw new ODataContentTypeException(Strings.HttpUtils_MediaTypeMissingParameterName);
		}
		if (flag)
		{
			throw new ODataContentTypeException(Strings.HttpUtils_MediaTypeMissingParameterValue(text2));
		}
		if (text[textIndex] != '=')
		{
			throw new ODataContentTypeException(Strings.HttpUtils_MediaTypeMissingParameterValue(text2));
		}
		textIndex++;
		bool isQuotedString;
		string text3 = ReadTokenOrQuotedStringValue("Content-Type", text, ref textIndex, out isQuotedString, (string message) => new ODataContentTypeException(message));
		if (CompareMediaTypeParameterNames("charset", text2))
		{
			charset = text3;
			return;
		}
		if (parameters == null)
		{
			parameters = new List<KeyValuePair<string, string>>(1);
		}
		parameters.Add(new KeyValuePair<string, string>(text2, text3));
	}

	private static void ReadMediaTypeAndSubtype(string mediaTypeName, ref int textIndex, out string type, out string subType)
	{
		int num = textIndex;
		if (ReadToken(mediaTypeName, ref textIndex))
		{
			throw new ODataContentTypeException(Strings.HttpUtils_MediaTypeUnspecified(mediaTypeName));
		}
		if (mediaTypeName[textIndex] != '/')
		{
			throw new ODataContentTypeException(Strings.HttpUtils_MediaTypeRequiresSlash(mediaTypeName));
		}
		type = mediaTypeName.Substring(num, textIndex - num);
		textIndex++;
		int num2 = textIndex;
		ReadToken(mediaTypeName, ref textIndex);
		if (textIndex == num2)
		{
			throw new ODataContentTypeException(Strings.HttpUtils_MediaTypeRequiresSubType(mediaTypeName));
		}
		subType = mediaTypeName.Substring(num2, textIndex - num2);
	}

	private static bool IsHttpToken(char c)
	{
		if (c < '\u007f' && c > '\u001f')
		{
			return !IsHttpSeparator(c);
		}
		return false;
	}

	private static bool IsValidInQuotedHeaderValue(char c)
	{
		if ((c < ' ' && c != ' ' && c != '\t') || c == '\u007f')
		{
			return false;
		}
		return true;
	}

	private static bool IsHttpSeparator(char c)
	{
		if (c != '(' && c != ')' && c != '<' && c != '>' && c != '@' && c != ',' && c != ';' && c != ':' && c != '\\' && c != '"' && c != '/' && c != '[' && c != ']' && c != '?' && c != '=' && c != '{' && c != '}' && c != ' ')
		{
			return c == '\t';
		}
		return true;
	}

	private static bool ReadToken(string text, ref int textIndex)
	{
		while (textIndex < text.Length && IsHttpToken(text[textIndex]))
		{
			textIndex++;
		}
		return textIndex == text.Length;
	}

	private static int DigitToInt32(char c)
	{
		if (c >= '0' && c <= '9')
		{
			return c - 48;
		}
		if (IsHttpElementSeparator(c))
		{
			return -1;
		}
		throw new ODataException(Strings.HttpUtils_CannotConvertCharToInt(c));
	}

	private static bool IsHttpElementSeparator(char c)
	{
		if (c != ',' && c != ' ')
		{
			return c == '\t';
		}
		return true;
	}

	private static bool ReadLiteral(string text, int textIndex, string literal)
	{
		if (string.Compare(text, textIndex, literal, 0, literal.Length, StringComparison.Ordinal) != 0)
		{
			throw new ODataException(Strings.HttpUtils_ExpectedLiteralNotFoundInString(literal, textIndex, text));
		}
		return textIndex + literal.Length == text.Length;
	}
}
