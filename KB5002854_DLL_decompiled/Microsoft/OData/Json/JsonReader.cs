using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Text;

namespace Microsoft.OData.Json;

[DebuggerDisplay("{NodeType}: {Value}")]
internal class JsonReader : IJsonReader
{
	private enum ScopeType
	{
		Root,
		Array,
		Object,
		Property
	}

	private sealed class Scope
	{
		private readonly ScopeType type;

		public int ValueCount { get; set; }

		public ScopeType Type => type;

		public Scope(ScopeType type)
		{
			this.type = type;
		}
	}

	private const int InitialCharacterBufferSize = 2040;

	private const int MaxCharacterCountToMove = 64;

	private readonly TextReader reader;

	private readonly bool isIeee754Compatible;

	private readonly Stack<Scope> scopes;

	private readonly bool allowAnnotations;

	private bool endOfInputReached;

	private char[] characterBuffer;

	private int storedCharacterCount;

	private int tokenStartIndex;

	private JsonNodeType nodeType;

	private object nodeValue;

	private StringBuilder stringValueBuilder;

	public virtual object Value => nodeValue;

	public virtual JsonNodeType NodeType => nodeType;

	public virtual bool IsIeee754Compatible => isIeee754Compatible;

	public JsonReader(TextReader reader, bool isIeee754Compatible)
	{
		nodeType = JsonNodeType.None;
		nodeValue = null;
		this.reader = reader;
		characterBuffer = new char[2040];
		storedCharacterCount = 0;
		tokenStartIndex = 0;
		endOfInputReached = false;
		this.isIeee754Compatible = isIeee754Compatible;
		allowAnnotations = true;
		scopes = new Stack<Scope>();
		scopes.Push(new Scope(ScopeType.Root));
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Not really feasible to extract code to methods without introducing unnecessary complexity.")]
	public virtual bool Read()
	{
		nodeValue = null;
		if (!SkipWhitespaces())
		{
			return EndOfInput();
		}
		Scope scope = scopes.Peek();
		bool flag = false;
		if (characterBuffer[tokenStartIndex] == ',')
		{
			flag = true;
			tokenStartIndex++;
			if (!SkipWhitespaces())
			{
				return EndOfInput();
			}
		}
		switch (scope.Type)
		{
		case ScopeType.Root:
			if (flag)
			{
				throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnexpectedComma(ScopeType.Root));
			}
			if (scope.ValueCount > 0)
			{
				throw JsonReaderExtensions.CreateException(Strings.JsonReader_MultipleTopLevelValues);
			}
			nodeType = ParseValue();
			break;
		case ScopeType.Array:
			if (flag && scope.ValueCount == 0)
			{
				throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnexpectedComma(ScopeType.Array));
			}
			if (characterBuffer[tokenStartIndex] == ']')
			{
				tokenStartIndex++;
				if (flag)
				{
					throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnexpectedComma(ScopeType.Array));
				}
				PopScope();
				nodeType = JsonNodeType.EndArray;
			}
			else
			{
				if (!flag && scope.ValueCount > 0)
				{
					throw JsonReaderExtensions.CreateException(Strings.JsonReader_MissingComma(ScopeType.Array));
				}
				nodeType = ParseValue();
			}
			break;
		case ScopeType.Object:
			if (flag && scope.ValueCount == 0)
			{
				throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnexpectedComma(ScopeType.Object));
			}
			if (characterBuffer[tokenStartIndex] == '}')
			{
				tokenStartIndex++;
				if (flag)
				{
					throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnexpectedComma(ScopeType.Object));
				}
				PopScope();
				nodeType = JsonNodeType.EndObject;
			}
			else
			{
				if (!flag && scope.ValueCount > 0)
				{
					throw JsonReaderExtensions.CreateException(Strings.JsonReader_MissingComma(ScopeType.Object));
				}
				nodeType = ParseProperty();
			}
			break;
		case ScopeType.Property:
			if (flag)
			{
				throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnexpectedComma(ScopeType.Property));
			}
			nodeType = ParseValue();
			break;
		default:
			throw JsonReaderExtensions.CreateException(Strings.General_InternalError(InternalErrorCodes.JsonReader_Read));
		}
		return true;
	}

	private static bool IsWhitespaceCharacter(char character)
	{
		switch (character)
		{
		default:
			return false;
		case '\t':
		case '\n':
		case '\r':
		case ' ':
			return true;
		}
	}

	private JsonNodeType ParseValue()
	{
		scopes.Peek().ValueCount++;
		char c = characterBuffer[tokenStartIndex];
		switch (c)
		{
		case '{':
			PushScope(ScopeType.Object);
			tokenStartIndex++;
			return JsonNodeType.StartObject;
		case '[':
			PushScope(ScopeType.Array);
			tokenStartIndex++;
			return JsonNodeType.StartArray;
		case '"':
		case '\'':
		{
			nodeValue = ParseStringPrimitiveValue(out var _);
			break;
		}
		case 'n':
			nodeValue = ParseNullPrimitiveValue();
			break;
		case 'f':
		case 't':
			nodeValue = ParseBooleanPrimitiveValue();
			break;
		default:
			if (char.IsDigit(c) || c == '-' || c == '.')
			{
				nodeValue = ParseNumberPrimitiveValue();
				break;
			}
			throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnrecognizedToken);
		}
		TryPopPropertyScope();
		return JsonNodeType.PrimitiveValue;
	}

	private JsonNodeType ParseProperty()
	{
		scopes.Peek().ValueCount++;
		PushScope(ScopeType.Property);
		nodeValue = ParseName();
		if (string.IsNullOrEmpty((string)nodeValue))
		{
			throw JsonReaderExtensions.CreateException(Strings.JsonReader_InvalidPropertyNameOrUnexpectedComma((string)nodeValue));
		}
		if (!SkipWhitespaces() || characterBuffer[tokenStartIndex] != ':')
		{
			throw JsonReaderExtensions.CreateException(Strings.JsonReader_MissingColon((string)nodeValue));
		}
		tokenStartIndex++;
		return JsonNodeType.Property;
	}

	private string ParseStringPrimitiveValue()
	{
		bool hasLeadingBackslash;
		return ParseStringPrimitiveValue(out hasLeadingBackslash);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Splitting the function would make it hard to understand.")]
	private string ParseStringPrimitiveValue(out bool hasLeadingBackslash)
	{
		hasLeadingBackslash = false;
		char c = characterBuffer[tokenStartIndex];
		tokenStartIndex++;
		StringBuilder stringBuilder = null;
		int num = 0;
		while (tokenStartIndex + num < storedCharacterCount || ReadInput())
		{
			char c2 = characterBuffer[tokenStartIndex + num];
			if (c2 == '\\')
			{
				if (num == 0 && stringBuilder == null)
				{
					hasLeadingBackslash = true;
				}
				if (stringBuilder == null)
				{
					if (stringValueBuilder == null)
					{
						stringValueBuilder = new StringBuilder();
					}
					else
					{
						stringValueBuilder.Length = 0;
					}
					stringBuilder = stringValueBuilder;
				}
				stringBuilder.Append(ConsumeTokenToString(num));
				num = 0;
				if (!EnsureAvailableCharacters(2))
				{
					throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnrecognizedEscapeSequence("\\"));
				}
				c2 = characterBuffer[tokenStartIndex + 1];
				tokenStartIndex += 2;
				switch (c2)
				{
				case 'b':
					stringBuilder.Append('\b');
					break;
				case 'f':
					stringBuilder.Append('\f');
					break;
				case 'n':
					stringBuilder.Append('\n');
					break;
				case 'r':
					stringBuilder.Append('\r');
					break;
				case 't':
					stringBuilder.Append('\t');
					break;
				case '"':
				case '\'':
				case '/':
				case '\\':
					stringBuilder.Append(c2);
					break;
				case 'u':
				{
					if (!EnsureAvailableCharacters(4))
					{
						throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnrecognizedEscapeSequence("\\uXXXX"));
					}
					string text = ConsumeTokenToString(4);
					if (!int.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
					{
						throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnrecognizedEscapeSequence("\\u" + text));
					}
					stringBuilder.Append((char)result);
					break;
				}
				default:
					throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnrecognizedEscapeSequence("\\" + c2));
				}
				continue;
			}
			if (c2 == c)
			{
				string text2 = ConsumeTokenToString(num);
				tokenStartIndex++;
				if (stringBuilder != null)
				{
					stringBuilder.Append(text2);
					text2 = stringBuilder.ToString();
				}
				return text2;
			}
			num++;
		}
		throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnexpectedEndOfString);
	}

	private object ParseNullPrimitiveValue()
	{
		string text = ParseName();
		if (!string.Equals(text, "null"))
		{
			throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnexpectedToken(text));
		}
		return null;
	}

	private object ParseBooleanPrimitiveValue()
	{
		string text = ParseName();
		if (string.Equals(text, "false"))
		{
			return false;
		}
		if (string.Equals(text, "true"))
		{
			return true;
		}
		throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnexpectedToken(text));
	}

	private object ParseNumberPrimitiveValue()
	{
		int i;
		for (i = 1; tokenStartIndex + i < storedCharacterCount || ReadInput(); i++)
		{
			char c = characterBuffer[tokenStartIndex + i];
			if (!char.IsDigit(c) && c != '.' && c != 'E' && c != 'e' && c != '-' && c != '+')
			{
				break;
			}
		}
		string text = ConsumeTokenToString(i);
		if (int.TryParse(text, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out var result))
		{
			return result;
		}
		if (!isIeee754Compatible && decimal.TryParse(text, NumberStyles.Number, NumberFormatInfo.InvariantInfo, out var result2))
		{
			return result2;
		}
		if (double.TryParse(text, NumberStyles.Float, NumberFormatInfo.InvariantInfo, out var result3))
		{
			return result3;
		}
		throw JsonReaderExtensions.CreateException(Strings.JsonReader_InvalidNumberFormat(text));
	}

	private string ParseName()
	{
		char c = characterBuffer[tokenStartIndex];
		if (c == '"' || c == '\'')
		{
			return ParseStringPrimitiveValue();
		}
		int num = 0;
		do
		{
			char c2 = characterBuffer[tokenStartIndex + num];
			if (c2 != '_' && !char.IsLetterOrDigit(c2) && c2 != '$' && (!allowAnnotations || (c2 != '.' && c2 != '@')))
			{
				break;
			}
			num++;
		}
		while (tokenStartIndex + num < storedCharacterCount || ReadInput());
		return ConsumeTokenToString(num);
	}

	private bool EndOfInput()
	{
		if (scopes.Count > 1)
		{
			throw JsonReaderExtensions.CreateException(Strings.JsonReader_EndOfInputWithOpenScope);
		}
		nodeType = JsonNodeType.EndOfInput;
		return false;
	}

	private void PushScope(ScopeType newScopeType)
	{
		scopes.Push(new Scope(newScopeType));
	}

	private void PopScope()
	{
		scopes.Pop();
		TryPopPropertyScope();
	}

	private void TryPopPropertyScope()
	{
		if (scopes.Peek().Type == ScopeType.Property)
		{
			scopes.Pop();
		}
	}

	private bool SkipWhitespaces()
	{
		while (true)
		{
			if (tokenStartIndex < storedCharacterCount)
			{
				if (!IsWhitespaceCharacter(characterBuffer[tokenStartIndex]))
				{
					return true;
				}
				tokenStartIndex++;
			}
			else if (!ReadInput())
			{
				break;
			}
		}
		return false;
	}

	private bool EnsureAvailableCharacters(int characterCountAfterTokenStart)
	{
		while (tokenStartIndex + characterCountAfterTokenStart > storedCharacterCount)
		{
			if (!ReadInput())
			{
				return false;
			}
		}
		return true;
	}

	private string ConsumeTokenToString(int characterCount)
	{
		string result = new string(characterBuffer, tokenStartIndex, characterCount);
		tokenStartIndex += characterCount;
		return result;
	}

	private bool ReadInput()
	{
		if (endOfInputReached)
		{
			return false;
		}
		if (storedCharacterCount == characterBuffer.Length)
		{
			if (tokenStartIndex == storedCharacterCount)
			{
				tokenStartIndex = 0;
				storedCharacterCount = 0;
			}
			else if (tokenStartIndex > characterBuffer.Length - 64)
			{
				Array.Copy(characterBuffer, tokenStartIndex, characterBuffer, 0, storedCharacterCount - tokenStartIndex);
				storedCharacterCount -= tokenStartIndex;
				tokenStartIndex = 0;
			}
			else
			{
				int num = characterBuffer.Length * 2;
				char[] destinationArray = new char[num];
				Array.Copy(characterBuffer, 0, destinationArray, 0, characterBuffer.Length);
				characterBuffer = destinationArray;
			}
		}
		int num2 = reader.Read(characterBuffer, storedCharacterCount, characterBuffer.Length - storedCharacterCount);
		if (num2 == 0)
		{
			endOfInputReached = true;
			return false;
		}
		storedCharacterCount += num2;
		return true;
	}
}
