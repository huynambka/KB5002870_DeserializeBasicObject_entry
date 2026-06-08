using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Calculation;

internal sealed class FormulaScanner : IEnumerator<FormulaToken>, IEnumerator, IDisposable
{
	internal struct TokenQueue
	{
		private readonly Queue<FormulaToken> queue;

		private FormulaToken lastToken;

		internal int Count => queue.Count;

		internal FormulaToken LastToken => lastToken;

		internal TokenQueue(Queue<FormulaToken> queue)
		{
			this.queue = queue;
			lastToken = null;
		}

		internal void Enqueue(FormulaToken token)
		{
			queue.Enqueue(token);
			lastToken = token;
		}

		internal FormulaToken Dequeue()
		{
			return queue.Dequeue();
		}

		internal FormulaToken Peek()
		{
			return queue.Peek();
		}
	}

	private StringReader reader;

	private TokenQueue tokenQueue;

	private StringBuilder tokenBuilder;

	private FormulaToken currentToken;

	private EntryContext context;

	public FormulaToken Current => currentToken;

	object IEnumerator.Current => Current;

	internal FormulaScanner(StringReader reader, EntryContext context)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		this.reader = reader;
		tokenQueue = new TokenQueue(new Queue<FormulaToken>());
		tokenBuilder = new StringBuilder();
		this.context = context;
	}

	internal FormulaScanner(string text, EntryContext context)
	{
		reader = new StringReader(text);
		tokenQueue = new TokenQueue(new Queue<FormulaToken>());
		tokenBuilder = new StringBuilder();
		this.context = context;
	}

	public bool MoveNext()
	{
		Scan();
		currentToken = tokenQueue.Dequeue();
		return currentToken.TokenType != TokenType.Done;
	}

	public void Reset()
	{
		throw new InvalidOperationException();
	}

	public void Dispose()
	{
		reader.Dispose();
	}

	internal FormulaToken Peek()
	{
		Scan();
		return tokenQueue.Peek();
	}

	private static bool IsDigit(char c)
	{
		if (c >= '0')
		{
			return c <= '9';
		}
		return false;
	}

	private static bool IsHexDigit(char c)
	{
		if (!IsDigit(c) && (c < 'a' || c > 'f'))
		{
			if (c >= 'A')
			{
				return c <= 'F';
			}
			return false;
		}
		return true;
	}

	private void Scan()
	{
		while (tokenQueue.Count == 0)
		{
			if (reader.Peek() == -1)
			{
				if (currentToken != null && currentToken.TokenType == TokenType.Done)
				{
					string message = "Character expected";
					throw new FormulaParseException(message);
				}
				ResolveTokenBuilder();
				tokenQueue.Enqueue(new Token(TokenType.Done));
			}
			else if (char.IsWhiteSpace((char)checked((ushort)reader.Peek())))
			{
				if (TryResolveTokenBuilder())
				{
					reader.Read();
				}
				else
				{
					tokenBuilder.Append((char)checked((ushort)reader.Read()));
				}
			}
			else if ((!IsDigit((char)checked((ushort)reader.Peek())) || !TryResolveUnitString()) && !TryScanSingleCharacterToken() && !TryScanFuzzyRelationalOperator() && ((currentToken != null && currentToken.IsNumber()) || !TryScanString()) && ((tokenBuilder.Length != 0 && !TryResolveExactRelationalOperator()) || !TryScanNumber()))
			{
				tokenBuilder.Append((char)checked((ushort)reader.Read()));
			}
		}
	}

	private bool TryScanSingleCharacterToken()
	{
		switch ((char)checked((ushort)reader.Peek()))
		{
		case '%':
			reader.Read();
			ResolveTokenBuilder();
			tokenQueue.Enqueue(new Token(TokenType.Percent));
			return true;
		case '^':
			reader.Read();
			ResolveTokenBuilder();
			tokenQueue.Enqueue(new Token(TokenType.Power));
			return true;
		case '*':
			reader.Read();
			ResolveTokenBuilder();
			tokenQueue.Enqueue(new Token(TokenType.Mul));
			return true;
		case '/':
			reader.Read();
			ResolveTokenBuilder();
			tokenQueue.Enqueue(new Token(TokenType.Div));
			return true;
		case '+':
			reader.Read();
			ResolveTokenBuilder();
			if (CheckUnaryOperatorSyntax())
			{
				tokenQueue.Enqueue(new Token(TokenType.OperatorFirst));
			}
			else
			{
				tokenQueue.Enqueue(new Token(TokenType.Add));
			}
			return true;
		case '-':
			reader.Read();
			ResolveTokenBuilder();
			if (CheckUnaryOperatorSyntax())
			{
				tokenQueue.Enqueue(new Token(TokenType.UMinus));
			}
			else
			{
				tokenQueue.Enqueue(new Token(TokenType.Sub));
			}
			return true;
		case '&':
			reader.Read();
			ResolveTokenBuilder();
			tokenQueue.Enqueue(new Token(TokenType.Concat));
			return true;
		case '(':
			reader.Read();
			if (tokenBuilder.Length > 0 && !TryResolveExactRelationalOperator())
			{
				ResolveFunctionToken();
			}
			tokenQueue.Enqueue(new Token(TokenType.LParen));
			return true;
		case ')':
			reader.Read();
			ResolveTokenBuilder();
			tokenQueue.Enqueue(new Token(TokenType.RParen));
			return true;
		case ',':
			reader.Read();
			ResolveTokenBuilder();
			tokenQueue.Enqueue(new Token(TokenType.Comma));
			return true;
		case '[':
			reader.Read();
			ScanIndexer();
			return true;
		case '{':
			return ScanCurlyBraceContent();
		case '\'':
			if (currentToken == null || !currentToken.IsNumber())
			{
				reader.Read();
				ScanQuotedIdentifier();
				return true;
			}
			return false;
		case '!':
			reader.Read();
			ScanIdentifier();
			tokenQueue.Enqueue(new Token(TokenType.FuncScope));
			return true;
		case '.':
			if (tokenBuilder.Length > 0)
			{
				reader.Read();
				ScanIdentifier();
				tokenQueue.Enqueue(new Token(TokenType.Dot));
				return true;
			}
			return false;
		default:
			return false;
		}
	}

	private bool CheckUnaryOperatorSyntax()
	{
		FormulaToken lastToken = tokenQueue.LastToken;
		if (lastToken != null && lastToken.TokenType != TokenType.LParen && lastToken.TokenType != TokenType.Comma)
		{
			if (lastToken.IsOperator())
			{
				return lastToken.TokenType != TokenType.Percent;
			}
			return false;
		}
		return true;
	}

	private bool TryScanFuzzyRelationalOperator()
	{
		switch (reader.Peek())
		{
		case 61:
			reader.Read();
			ResolveTokenBuilder();
			tokenQueue.Enqueue(new Token(TokenType.EQfuzzy));
			return true;
		case 60:
			reader.Read();
			ResolveTokenBuilder();
			switch (reader.Peek())
			{
			case 61:
				reader.Read();
				tokenQueue.Enqueue(new Token(TokenType.LEfuzzy));
				break;
			case 62:
				reader.Read();
				tokenQueue.Enqueue(new Token(TokenType.NEfuzzy));
				break;
			default:
				tokenQueue.Enqueue(new Token(TokenType.LTfuzzy));
				break;
			}
			return true;
		case 62:
		{
			reader.Read();
			ResolveTokenBuilder();
			int num = reader.Peek();
			if (num == 61)
			{
				reader.Read();
				tokenQueue.Enqueue(new Token(TokenType.GEfuzzy));
			}
			else
			{
				tokenQueue.Enqueue(new Token(TokenType.GTfuzzy));
			}
			return true;
		}
		default:
			return false;
		}
	}

	private bool TryScanString()
	{
		if (reader.Peek() != 34)
		{
			return false;
		}
		reader.Read();
		ResolveTokenBuilder();
		while (true)
		{
			switch (reader.Peek())
			{
			case -1:
			{
				string message = "Double quote character is Expected";
				throw new FormulaParseException(message);
			}
			case 34:
				reader.Read();
				if (reader.Peek() == 34)
				{
					tokenBuilder.Append((char)checked((ushort)reader.Read()));
					break;
				}
				tokenQueue.Enqueue(new TString(tokenBuilder.ToString()));
				tokenBuilder.Clear();
				return true;
			default:
				tokenBuilder.Append((char)checked((ushort)reader.Read()));
				break;
			}
		}
	}

	private bool TryScanNumber()
	{
		if (!IsDigit((char)checked((ushort)reader.Peek())) && reader.Peek() != 46)
		{
			return false;
		}
		double number = 0.0;
		StringBuilder strNum = new StringBuilder();
		if (reader.Peek() == 48)
		{
			strNum.Append((char)checked((ushort)reader.Read()));
			if (TryScanHexNumber(ref number, ref strNum))
			{
				tokenQueue.Enqueue(new TDouble(number));
				return true;
			}
		}
		if (!TryScanMajorNumber(ref number, ref strNum))
		{
			string message = "Cannot convert the string into the number";
			throw new FormulaParseException(message);
		}
		if (tokenBuilder.Length == 0 && reader.Peek() == 32 && TryScanFractionalNumber(ref number))
		{
			tokenQueue.Enqueue(new Numeric(number, UnitCode.NumFrac));
			return true;
		}
		tokenQueue.Enqueue(new TDouble(number));
		return true;
	}

	private bool TryScanMajorNumber(ref double number, ref StringBuilder strNum)
	{
		while (reader.Peek() != -1)
		{
			char c = (char)checked((ushort)reader.Peek());
			if (IsDigit(c) || c == '.')
			{
				strNum.Append((char)checked((ushort)reader.Read()));
				continue;
			}
			if (c != 'e' && c != 'E')
			{
				break;
			}
			char value = (char)checked((ushort)reader.Read());
			c = (char)checked((ushort)reader.Peek());
			if (c == '+' || c == '-' || IsDigit(c))
			{
				strNum.Append(value);
				strNum.Append((char)checked((ushort)reader.Read()));
				continue;
			}
			tokenBuilder.Append(value);
			break;
		}
		return double.TryParse(strNum.ToString(), out number);
	}

	private bool TryScanFractionalNumber(ref double number)
	{
		reader.Read();
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		while (IsDigit((char)checked((ushort)reader.Peek())))
		{
			stringBuilder.Append((char)checked((ushort)reader.Read()));
		}
		if (stringBuilder.Length == 0 || (stringBuilder.Length > 0 && reader.Read() != 47))
		{
			return false;
		}
		while (IsDigit((char)checked((ushort)reader.Peek())))
		{
			stringBuilder2.Append((char)checked((ushort)reader.Read()));
		}
		if (double.TryParse(stringBuilder.ToString(), out var result) && double.TryParse(stringBuilder2.ToString(), out var result2))
		{
			number += result / result2;
			return true;
		}
		return false;
	}

	private bool TryScanHexNumber(ref double number, ref StringBuilder strNum)
	{
		if (reader.Peek() == 88 || reader.Peek() == 120)
		{
			strNum.Append((char)checked((ushort)reader.Read()));
			StringBuilder stringBuilder = new StringBuilder();
			while (reader.Peek() != -1 && IsHexDigit((char)checked((ushort)reader.Peek())))
			{
				char value = (char)checked((ushort)reader.Read());
				strNum.Append(value);
				stringBuilder.Append(value);
			}
			if (int.TryParse(stringBuilder.ToString(), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
			{
				number = result;
				return true;
			}
		}
		return false;
	}

	private void ResolveTokenBuilder()
	{
		if (!TryResolveTokenBuilder())
		{
			ScanIdentifier();
		}
	}

	private void ResolveFunctionToken()
	{
		string text = tokenBuilder.ToString();
		text = text.ToUpper(CultureInfo.InvariantCulture);
		ShapeSheetFunction shapeSheetFunction = ShapeSheetLibrary.FindFunction(text);
		if (shapeSheetFunction == null)
		{
			string functionName = "_" + text;
			shapeSheetFunction = ShapeSheetLibrary.FindFunction(functionName);
			if (shapeSheetFunction == null)
			{
				if (!context.VObject.OwnerDocument.Info.IsExtensionFunction(text))
				{
					string message = string.Format(CultureInfo.InvariantCulture, "Unknown function name: {0}", new object[1] { text });
					throw new FormulaParseException(message);
				}
				shapeSheetFunction = ShapeSheetLibrary.FindFunction("EXTENSION");
			}
		}
		tokenQueue.Enqueue(new FunctionToken(shapeSheetFunction.FunctionID, 0u));
		tokenBuilder.Clear();
	}

	private bool TryResolveTokenBuilder()
	{
		if (tokenBuilder.Length != 0 && !TryResolveBoolean() && !TryResolveUnitString())
		{
			return TryResolveExactRelationalOperator();
		}
		return true;
	}

	private bool TryResolveBoolean()
	{
		string theString = tokenBuilder.ToString().ToUpperInvariant();
		if (tokenBuilder.Length == 4 && Helper.GetSpecialStringId(theString) == SpecialStringId.TrueUppercase)
		{
			tokenQueue.Enqueue(TBoolean.True);
			tokenBuilder.Clear();
			return true;
		}
		if (tokenBuilder.Length == 5 && Helper.GetSpecialStringId(theString) == SpecialStringId.FalseUppercase)
		{
			tokenQueue.Enqueue(TBoolean.False);
			tokenBuilder.Clear();
			return true;
		}
		return false;
	}

	private bool TryResolveExactRelationalOperator()
	{
		if (tokenBuilder.Length != 4)
		{
			return false;
		}
		string theString = tokenBuilder.ToString().ToUpperInvariant();
		switch (Helper.GetSpecialStringId(theString))
		{
		case SpecialStringId.RelationEqualUppercase:
			tokenQueue.Enqueue(new Token(TokenType.EQexact));
			break;
		case SpecialStringId.RelationNotEqualUppercase:
			tokenQueue.Enqueue(new Token(TokenType.NEexact));
			break;
		case SpecialStringId.RelationLessThanUppercase:
			tokenQueue.Enqueue(new Token(TokenType.LTexact));
			break;
		case SpecialStringId.RelationLessThanEqualUppercase:
			tokenQueue.Enqueue(new Token(TokenType.LEexact));
			break;
		case SpecialStringId.RelationGreatThanUppercase:
			tokenQueue.Enqueue(new Token(TokenType.GTexact));
			break;
		case SpecialStringId.RelationGreatThanEqualUppercase:
			tokenQueue.Enqueue(new Token(TokenType.GEexact));
			break;
		default:
			return false;
		}
		tokenBuilder.Clear();
		return true;
	}

	private bool TryResolveUnitString()
	{
		if (tokenBuilder.Length == 0 || currentToken == null || !currentToken.IsNumber())
		{
			return false;
		}
		string unitString = tokenBuilder.ToString();
		Unit unit = UnitUtility.ParseUnitString(unitString);
		if (unit.UnitCode != UnitCode.Inval)
		{
			tokenQueue.Enqueue(unit);
			tokenBuilder.Clear();
			return true;
		}
		return false;
	}

	private void ScanIdentifier()
	{
		if (tokenBuilder.Length > 0)
		{
			string text = tokenBuilder.ToString();
			text = text.Trim();
			tokenQueue.Enqueue(new Identifier(text));
			tokenBuilder.Clear();
		}
	}

	private void ScanIndexer()
	{
		ScanIdentifier();
		tokenQueue.Enqueue(new Token(TokenType.LSBracket));
		while (true)
		{
			switch (reader.Peek())
			{
			case -1:
			{
				string message = "Character ']' is expected";
				throw new FormulaParseException(message);
			}
			case 93:
				reader.Read();
				tokenQueue.Enqueue(new Identifier(tokenBuilder.ToString()));
				tokenQueue.Enqueue(new Token(TokenType.RSBracket));
				tokenBuilder.Clear();
				return;
			}
			tokenBuilder.Append((char)checked((ushort)reader.Read()));
		}
	}

	private bool ScanCurlyBraceContent()
	{
		if (tokenBuilder.Length > 0)
		{
			return false;
		}
		tokenBuilder.Append((char)checked((ushort)reader.Read()));
		while (true)
		{
			switch (reader.Peek())
			{
			case -1:
			{
				string message = "Character '}' is expected.";
				throw new FormulaParseException(message);
			}
			case 125:
			{
				tokenBuilder.Append((char)checked((ushort)reader.Read()));
				string text = tokenBuilder.ToString();
				if (text.Length == 38)
				{
					Result<Guid> result = TGuid.ValueFromString(text, EntryContext.Empty, ConvertOptions.Default);
					if (result.ErrorCode == ErrorCode.NoError)
					{
						tokenQueue.Enqueue(new TGuid(result.Value));
						tokenBuilder.Clear();
						return true;
					}
				}
				string message = "Invalid GUID";
				throw new FormulaParseException(message);
			}
			}
			tokenBuilder.Append((char)checked((ushort)reader.Read()));
		}
	}

	private void ScanQuotedIdentifier()
	{
		if (tokenBuilder.Length != 0)
		{
			string message = "Unresolved characters cannot be accepted before the singleQuote";
			throw new FormulaParseException(message);
		}
		tokenQueue.Enqueue(new Token(TokenType.SingleQuote));
		while (true)
		{
			switch (reader.Peek())
			{
			case -1:
			{
				string message2 = "Character ''' is expected";
				throw new FormulaParseException(message2);
			}
			case 39:
				reader.Read();
				tokenQueue.Enqueue(new Identifier(tokenBuilder.ToString()));
				tokenQueue.Enqueue(new Token(TokenType.SingleQuote));
				tokenBuilder.Clear();
				return;
			}
			tokenBuilder.Append((char)checked((ushort)reader.Read()));
		}
	}
}
