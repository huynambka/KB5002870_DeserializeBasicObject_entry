using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData;

internal abstract class HttpHeaderValueLexer
{
	internal enum HttpHeaderValueItemType
	{
		Start,
		Token,
		QuotedString,
		ElementSeparator,
		ParameterSeparator,
		ValueSeparator,
		End
	}

	private sealed class HttpHeaderStart : HttpHeaderValueLexer
	{
		internal override HttpHeaderValueItemType Type => HttpHeaderValueItemType.Start;

		internal HttpHeaderStart(string httpHeaderName, string httpHeaderValue)
			: base(httpHeaderName, httpHeaderValue, null, null, 0)
		{
		}

		internal override HttpHeaderValueLexer ReadNext()
		{
			if (httpHeaderValue == null || EndOfHeaderValue())
			{
				return HttpHeaderEnd.Instance;
			}
			return ReadNextToken();
		}
	}

	private sealed class HttpHeaderToken : HttpHeaderValueLexer
	{
		internal override HttpHeaderValueItemType Type => HttpHeaderValueItemType.Token;

		internal HttpHeaderToken(string httpHeaderName, string httpHeaderValue, string value, int startIndexOfNextItem)
			: base(httpHeaderName, httpHeaderValue, value, value, startIndexOfNextItem)
		{
		}

		internal override HttpHeaderValueLexer ReadNext()
		{
			if (EndOfHeaderValue())
			{
				return HttpHeaderEnd.Instance;
			}
			return ReadNextSeparator();
		}
	}

	private sealed class HttpHeaderQuotedString : HttpHeaderValueLexer
	{
		internal override HttpHeaderValueItemType Type => HttpHeaderValueItemType.QuotedString;

		internal HttpHeaderQuotedString(string httpHeaderName, string httpHeaderValue, string value, string originalText, int startIndexOfNextItem)
			: base(httpHeaderName, httpHeaderValue, value, originalText, startIndexOfNextItem)
		{
		}

		internal override HttpHeaderValueLexer ReadNext()
		{
			if (EndOfHeaderValue())
			{
				return HttpHeaderEnd.Instance;
			}
			HttpHeaderSeparator httpHeaderSeparator = ReadNextSeparator();
			if (httpHeaderSeparator.Value == "," || httpHeaderSeparator.Value == ";")
			{
				return httpHeaderSeparator;
			}
			throw new ODataException(Strings.HttpHeaderValueLexer_InvalidSeparatorAfterQuotedString(httpHeaderName, httpHeaderValue, startIndexOfNextItem, httpHeaderSeparator.Value));
		}
	}

	private sealed class HttpHeaderSeparator : HttpHeaderValueLexer
	{
		internal override HttpHeaderValueItemType Type => base.Value switch
		{
			"," => HttpHeaderValueItemType.ElementSeparator, 
			";" => HttpHeaderValueItemType.ParameterSeparator, 
			_ => HttpHeaderValueItemType.ValueSeparator, 
		};

		internal HttpHeaderSeparator(string httpHeaderName, string httpHeaderValue, string value, int startIndexOfNextItem)
			: base(httpHeaderName, httpHeaderValue, value, value, startIndexOfNextItem)
		{
		}

		internal override HttpHeaderValueLexer ReadNext()
		{
			if (EndOfHeaderValue())
			{
				throw new ODataException(Strings.HttpHeaderValueLexer_EndOfFileAfterSeparator(httpHeaderName, httpHeaderValue, startIndexOfNextItem, originalText));
			}
			if (base.Value == "=")
			{
				return ReadNextTokenOrQuotedString();
			}
			return ReadNextToken();
		}
	}

	private sealed class HttpHeaderEnd : HttpHeaderValueLexer
	{
		internal static readonly HttpHeaderEnd Instance = new HttpHeaderEnd();

		internal override HttpHeaderValueItemType Type => HttpHeaderValueItemType.End;

		private HttpHeaderEnd()
			: base(null, null, null, null, -1)
		{
		}

		internal override HttpHeaderValueLexer ReadNext()
		{
			return null;
		}
	}

	internal const string ElementSeparator = ",";

	internal const string ParameterSeparator = ";";

	internal const string ValueSeparator = "=";

	private readonly string httpHeaderName;

	private readonly string httpHeaderValue;

	private readonly int startIndexOfNextItem;

	private readonly string value;

	private readonly string originalText;

	internal string Value => value;

	internal string OriginalText => originalText;

	internal abstract HttpHeaderValueItemType Type { get; }

	private HttpHeaderValueLexer(string httpHeaderName, string httpHeaderValue, string value, string originalText, int startIndexOfNextItem)
	{
		this.httpHeaderName = httpHeaderName;
		this.httpHeaderValue = httpHeaderValue;
		this.value = value;
		this.originalText = originalText;
		if (this.httpHeaderValue != null)
		{
			HttpUtils.SkipWhitespace(this.httpHeaderValue, ref startIndexOfNextItem);
		}
		this.startIndexOfNextItem = startIndexOfNextItem;
	}

	internal static HttpHeaderValueLexer Create(string httpHeaderName, string httpHeaderValue)
	{
		return new HttpHeaderStart(httpHeaderName, httpHeaderValue);
	}

	internal HttpHeaderValue ToHttpHeaderValue()
	{
		HttpHeaderValueLexer lexer = this;
		HttpHeaderValue httpHeaderValue = new HttpHeaderValue();
		while (lexer.Type != HttpHeaderValueItemType.End)
		{
			lexer = lexer.ReadNext();
			if (lexer.Type == HttpHeaderValueItemType.Token)
			{
				HttpHeaderValueElement httpHeaderValueElement = ReadHttpHeaderValueElement(ref lexer);
				if (!httpHeaderValue.ContainsKey(httpHeaderValueElement.Name))
				{
					httpHeaderValue.Add(httpHeaderValueElement.Name, httpHeaderValueElement);
				}
			}
		}
		return httpHeaderValue;
	}

	internal abstract HttpHeaderValueLexer ReadNext();

	private static HttpHeaderValueElement ReadHttpHeaderValueElement(ref HttpHeaderValueLexer lexer)
	{
		List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
		list.Add(ReadKeyValuePair(ref lexer));
		List<KeyValuePair<string, string>> list2 = list;
		while (lexer.Type == HttpHeaderValueItemType.ParameterSeparator)
		{
			lexer = lexer.ReadNext();
			list2.Add(ReadKeyValuePair(ref lexer));
		}
		return new HttpHeaderValueElement(list2[0].Key, list2[0].Value, list2.Skip(1).ToArray());
	}

	private static KeyValuePair<string, string> ReadKeyValuePair(ref HttpHeaderValueLexer lexer)
	{
		string key = lexer.OriginalText;
		string text = null;
		lexer = lexer.ReadNext();
		if (lexer.Type == HttpHeaderValueItemType.ValueSeparator)
		{
			lexer = lexer.ReadNext();
			text = lexer.OriginalText;
			lexer = lexer.ReadNext();
		}
		return new KeyValuePair<string, string>(key, text);
	}

	private bool EndOfHeaderValue()
	{
		return startIndexOfNextItem == httpHeaderValue.Length;
	}

	private HttpHeaderValueLexer ReadNextTokenOrQuotedString()
	{
		int textIndex = startIndexOfNextItem;
		bool isQuotedString;
		string text = HttpUtils.ReadTokenOrQuotedStringValue(httpHeaderName, httpHeaderValue, ref textIndex, out isQuotedString, (string message) => new ODataException(message));
		if (textIndex == startIndexOfNextItem)
		{
			throw new ODataException(Strings.HttpHeaderValueLexer_FailedToReadTokenOrQuotedString(httpHeaderName, httpHeaderValue, startIndexOfNextItem));
		}
		if (isQuotedString)
		{
			string text2 = httpHeaderValue.Substring(startIndexOfNextItem, textIndex - startIndexOfNextItem);
			return new HttpHeaderQuotedString(httpHeaderName, httpHeaderValue, text, text2, textIndex);
		}
		return new HttpHeaderToken(httpHeaderName, httpHeaderValue, text, textIndex);
	}

	private HttpHeaderToken ReadNextToken()
	{
		HttpHeaderValueLexer httpHeaderValueLexer = ReadNextTokenOrQuotedString();
		if (httpHeaderValueLexer.Type == HttpHeaderValueItemType.QuotedString)
		{
			throw new ODataException(Strings.HttpHeaderValueLexer_TokenExpectedButFoundQuotedString(httpHeaderName, httpHeaderValue, startIndexOfNextItem));
		}
		return (HttpHeaderToken)httpHeaderValueLexer;
	}

	private HttpHeaderSeparator ReadNextSeparator()
	{
		string text = httpHeaderValue.Substring(startIndexOfNextItem, 1);
		if (text != "," && text != ";" && text != "=")
		{
			throw new ODataException(Strings.HttpHeaderValueLexer_UnrecognizedSeparator(httpHeaderName, httpHeaderValue, startIndexOfNextItem, text));
		}
		return new HttpHeaderSeparator(httpHeaderName, httpHeaderValue, text, startIndexOfNextItem + 1);
	}
}
