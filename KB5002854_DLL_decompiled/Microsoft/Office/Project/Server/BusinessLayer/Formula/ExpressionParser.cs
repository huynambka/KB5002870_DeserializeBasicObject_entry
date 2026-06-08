using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class ExpressionParser
{
	private struct CurrencyValue
	{
		private decimal dValue;

		public decimal Value
		{
			get
			{
				return dValue;
			}
			set
			{
				dValue = value;
			}
		}
	}

	private const char TokenArgumentBegin = '(';

	private const char TokenArgumentEnd = ')';

	private const char TokenDateConstantBegin = '#';

	private const char TokenDateConstantEnd = '#';

	private const char TokenFieldBegin = '[';

	private const char TokenFieldEnd = ']';

	private const char TokenPlus = '+';

	private const char TokenMinus = '-';

	private const char TokenTimes = '*';

	private const char TokenDivide = '/';

	private const char TokenIntegerDivide = '\\';

	private const char TokenPower = '^';

	private const char TokenParenBegin = '(';

	private const char TokenParenEnd = ')';

	private const int ExpressionPriority = 100;

	private const int NotPriority = 90;

	private const int NegatePriority = 90;

	private const int PowerPriority = 50;

	private const int MultiplyPriority = 40;

	private const int AddPriority = 30;

	private const int StringConcatenationPriority = 25;

	private const int ComparePriority = 20;

	private const int EqualPriority = 15;

	private const int AndPriority = 10;

	private const int OrPriority = 7;

	private const int maxNestedParenthesis = 29;

	private static readonly char[] QuoteChars = new char[2] { '"', '\'' };

	private IParserFormulaDataProvider provider;

	private IParseInfoProvider parseInfo;

	private TextConverter textConv;

	private FunctionParseInfo[] functionInfo;

	private bool optimizeConstantExpressions;

	private bool ignoreNotSupported;

	private int parenthesisLevel;

	public bool IgnoreNotSupported
	{
		get
		{
			return ignoreNotSupported;
		}
		set
		{
			ignoreNotSupported = value;
		}
	}

	public bool OptimizeConstantExpressions
	{
		get
		{
			return optimizeConstantExpressions;
		}
		set
		{
			optimizeConstantExpressions = value;
		}
	}

	public ExpressionParser(IFormulaDataProvider provider, IParseInfoProvider parseInfo)
		: this(provider, parseInfo, provider.TextConverter)
	{
	}

	public ExpressionParser(IParserFormulaDataProvider provider, IParseInfoProvider parseInfo, TextConverter textConv)
	{
		this.provider = provider;
		this.parseInfo = parseInfo;
		this.textConv = textConv;
		SetupFunctionInfo();
	}

	public static bool TryParseDateConstant(TextConverter textConverter, string expressionText, out DateTime result)
	{
		bool flag = DateTime.TryParse(expressionText, textConverter.DateFormat, DateTimeStyles.NoCurrentDateDefault, out result);
		if (flag && result.Date.Equals(new DateTime(1, 1, 1)))
		{
			result = FormulaConvert.WinProjBaseDate.Add(result.TimeOfDay);
		}
		return flag;
	}

	public object ParseGIConstant(string expressionText)
	{
		return ParseConstant(expressionText, allowIdentifier: true, stripQuotes: false, allowSpecial: false);
	}

	public object ParseConstant(string expressionText, bool allowIdentifier, bool stripQuotes, bool allowSpecial)
	{
		if (expressionText == null)
		{
			return expressionText;
		}
		object result;
		TextConversionStatus textConversionStatus = Microsoft.Office.Project.Conversion.Utilities.ParseDecimal(expressionText, 0, expressionText.Length, ignoreTrailingChars: false, textConv.NumberFormat, out result);
		if (textConversionStatus == TextConversionStatus.Success || textConversionStatus == TextConversionStatus.LossOfPrecision)
		{
			if (expressionText.StartsWith(textConv.NumberFormat.CurrencySymbol, StringComparison.Ordinal))
			{
				return new CurrencyValue
				{
					Value = (decimal)result
				};
			}
			return result;
		}
		if (textConv.Cost.TryParse(expressionText, out var result2))
		{
			return new CurrencyValue
			{
				Value = System.Convert.ToDecimal(result2)
			};
		}
		if (bool.TryParse(expressionText, out var result3))
		{
			return result3;
		}
		if (allowSpecial && textConv.YesNo.TryParse(expressionText, out result3))
		{
			return result3;
		}
		if (stripQuotes)
		{
			return expressionText.Trim(QuoteChars);
		}
		if (!allowIdentifier)
		{
			return new ParseToken(expressionText, TokenType.FieldExpression);
		}
		return expressionText;
	}

	private bool TestGIConstantFieldType(int fieldType, ref object constant)
	{
		switch (fieldType)
		{
		case 9:
			if (constant is decimal)
			{
				constant = (int)((decimal)constant * 100m);
				return true;
			}
			if (constant is CurrencyValue)
			{
				constant = (int)((CurrencyValue)constant).Value * 100;
				return true;
			}
			return false;
		case 15:
			return constant is decimal;
		case 4:
		case 27:
		case 57:
			return false;
		case 21:
			return true;
		case 6:
		{
			string s2;
			if (constant is string)
			{
				s2 = (string)constant;
			}
			else
			{
				if (!(constant is decimal))
				{
					return false;
				}
				s2 = constant.ToString();
			}
			if (!textConv.Duration.TryParse(s2, out int result2))
			{
				return false;
			}
			int num2 = result2 % Microsoft.Office.Project.Conversion.DurationConverter.DurationUnitsPerMinute * (60 / Microsoft.Office.Project.Conversion.DurationConverter.DurationUnitsPerMinute);
			result2 /= Microsoft.Office.Project.Conversion.DurationConverter.DurationUnitsPerMinute;
			int num3 = result2 % 60;
			result2 /= 60;
			int num4 = result2;
			string text = "";
			string text2 = text;
			text = text2 + "PT" + num4 + "H" + num3 + "M" + num2 + "S";
			constant = text;
			return true;
		}
		case 17:
			if (constant is string)
			{
				string s = (string)constant;
				if (textConv.YesNo.TryParse(s, out var result))
				{
					constant = (result ? 1 : 0);
					return true;
				}
			}
			else if (constant is decimal)
			{
				int num = (int)(decimal)constant;
				if (num == 1 || num == 0)
				{
					constant = num;
					return true;
				}
			}
			return false;
		default:
			return false;
		}
	}

	public Expression ParseGI(Guid entityUid, int entityId, string expressionText, int fieldType, bool doValidation)
	{
		ParseToken parseToken = ParseGIField(expressionText);
		switch (parseToken.Type)
		{
		case TokenType.StringGIConstant:
		{
			object constant = ParseGIConstant(parseToken.Text);
			if (!TestGIConstantFieldType(fieldType, ref constant))
			{
				throw new CustomFieldTypeMismatchException(parseToken.Text);
			}
			if (fieldType == 21)
			{
				return new ConstantGIExpression(parseToken.Text);
			}
			return new ConstantGIExpression(constant);
		}
		case TokenType.DateConstant:
		{
			if (fieldType != 4)
			{
				throw new CustomFieldTypeMismatchException(parseToken.Text);
			}
			if (TryParseDateConstant(textConv, parseToken.Text, out var result))
			{
				return new ConstantExpression(result);
			}
			throw new CustomFieldTypeMismatchException(parseToken.Text);
		}
		case TokenType.FieldExpression:
		{
			int fieldType2 = provider.GetFieldType(entityUid, parseToken.Text);
			if (!doValidation || (fieldType >= 0 && FieldTypesMatch(fieldType, fieldType2)))
			{
				return new FieldExpression(parseToken.Text, entityId, 1);
			}
			if (fieldType2 >= 0)
			{
				throw new CustomFieldTypeMismatchException(parseToken.Text);
			}
			throw new EnterpriseCustomFieldNotFoundException(parseToken.Text);
		}
		default:
			throw new ParseException("Unrecognized GI Field");
		}
	}

	private static bool FieldTypesMatch(int fieldType, int refFieldType)
	{
		if (fieldType == refFieldType)
		{
			return true;
		}
		if (fieldType == 4 && refFieldType == 27)
		{
			return true;
		}
		return false;
	}

	private ParseToken ParseGIField(string text)
	{
		text = text.Trim();
		if (text.Length > 0 && text[0] == '[')
		{
			int num = text.IndexOf(']', 1);
			if (num + 1 == text.Length)
			{
				return new ParseToken(text.Substring(1, text.Length - 2), TokenType.FieldExpression);
			}
		}
		if (double.TryParse(text, out var _))
		{
			return new ParseToken(text, TokenType.StringGIConstant);
		}
		if (text.Length > 0 && text[0] != '#' && TryParseDateConstant(textConv, text, out var _))
		{
			return new ParseToken(text, TokenType.DateConstant);
		}
		return new ParseToken(text, TokenType.StringGIConstant);
	}

	public Expression Parse(int entityId, string expressionText)
	{
		if (expressionText == null)
		{
			return null;
		}
		Stack<Expression> stack = new Stack<Expression>();
		int position = 0;
		parenthesisLevel = 0;
		try
		{
			ParseExpression(stack, expectingOperator: false, 100, left: true, entityId, expressionText, ref position);
		}
		catch (NotSupportedException)
		{
			if (ignoreNotSupported)
			{
				return null;
			}
			throw;
		}
		finally
		{
			parenthesisLevel = 0;
		}
		if (stack.Count == 0)
		{
			return null;
		}
		if (stack.Count > 1)
		{
			throw new ParseException("Invalid expression.");
		}
		return stack.Pop();
	}

	private void ParseExpression(Stack<Expression> stack, bool expectingOperator, int priority, bool left, int entityId, string text, ref int position)
	{
		if (priority == 100)
		{
			if (parenthesisLevel > 29)
			{
				throw new ParseException("Number of nested parenthesis is greater than supported");
			}
			parenthesisLevel++;
		}
		int num = position;
		ParseToken token = GetToken(text, ref position);
		while (token.Type != TokenType.Undefined)
		{
			switch (token.Type)
			{
			case TokenType.Identifier:
				if (token.Text != "GIConstant")
				{
					ParseFunction(stack, priority, left: true, entityId, token, text, ref position);
				}
				else
				{
					stack.Push(new ConstantGIExpression(ParseGIToken(text, ref position)));
				}
				expectingOperator = true;
				break;
			case TokenType.Add:
			case TokenType.Subtract:
				if (!expectingOperator)
				{
					ParseExpression(stack, expectingOperator: false, 90, left: true, entityId, text, ref position);
					if (stack.Count < 1)
					{
						throw new ParseException("Missing argument for unary minus.", position);
					}
					if (token.Type == TokenType.Subtract)
					{
						Push(stack, new NegateExpression(stack.Pop()));
					}
					token.Type = TokenType.Constant;
				}
				else
				{
					ParseExpression(stack, expectingOperator: false, 30, left: true, entityId, text, ref position);
					if (stack.Count < 2)
					{
						throw new ParseException(string.Concat("Missing argument for '", token.Type, "'."), num, position);
					}
					Expression expression15 = stack.Pop();
					Expression expression16 = stack.Pop();
					if (token.Type == TokenType.Add)
					{
						Push(stack, new AddExpression(expression16, expression15));
					}
					else
					{
						Push(stack, new SubtractExpression(expression16, expression15));
					}
				}
				expectingOperator = true;
				break;
			case TokenType.Multiply:
			case TokenType.Divide:
			case TokenType.Mod:
			case TokenType.IntegerDivide:
			{
				ParseExpression(stack, expectingOperator: false, 40, left: true, entityId, text, ref position);
				if (stack.Count < 2)
				{
					throw new ParseException(string.Concat("Missing argument for '", token.Type, "'."), num, position);
				}
				Expression expression17 = stack.Pop();
				Expression expression18 = stack.Pop();
				switch (token.Type)
				{
				case TokenType.Multiply:
					Push(stack, new MultiplyExpression(expression18, expression17));
					break;
				case TokenType.Divide:
					Push(stack, new DivideExpression(expression18, expression17));
					break;
				case TokenType.Mod:
					Push(stack, new ModExpression(expression18, expression17));
					break;
				case TokenType.IntegerDivide:
					Push(stack, new IntegerDivideExpression(expression18, expression17));
					break;
				}
				expectingOperator = true;
				break;
			}
			case TokenType.Power:
			{
				ParseExpression(stack, expectingOperator: false, 50, left: false, entityId, text, ref position);
				if (stack.Count < 2)
				{
					throw new ParseException(string.Concat("Missing argument for '", token.Type, "'."), num, position);
				}
				Expression expression6 = stack.Pop();
				Expression expression7 = stack.Pop();
				Push(stack, new PowerExpression(expression7, expression6));
				expectingOperator = true;
				break;
			}
			case TokenType.LeftParenthesis:
			{
				int position2 = 0;
				int count = stack.Count;
				int position3 = position;
				ParseExpression(stack, expectingOperator: false, 100, left: true, entityId, ReadUntilMatching(text, ref position, ')', trim: false), ref position2);
				CheckStackCount(stack, count + 1, position3);
				Expression expression14 = stack.Pop();
				Push(stack, new ParenthesisExpression(expression14));
				expectingOperator = true;
				break;
			}
			case TokenType.RightParenthesis:
				throw new ParseException("Missing opening '('.", position);
			case TokenType.StringConstant:
				Push(stack, new StringConstantExpression(token.Text.Substring(1, token.Text.Length - 2), token.Text[0]));
				expectingOperator = true;
				break;
			case TokenType.Constant:
			{
				object obj = ParseConstant(token.Text, allowIdentifier: false, stripQuotes: false, allowSpecial: true);
				if (obj is object obj2)
				{
					token = (ParseToken)obj2;
					ParseToken parseToken = (ParseToken)obj2;
					if (parseToken.Type == TokenType.FieldExpression)
					{
						HandleFieldExpression(stack, token, entityId);
						goto IL_03fa;
					}
				}
				if (obj is CurrencyValue)
				{
					throw new ParseException("Currency expressions can't be used in formulas");
				}
				Push(stack, new ConstantExpression(obj));
				goto IL_03fa;
			}
			case TokenType.ConstantIdentifier:
				Push(stack, new ConstantIdentifierExpression(token.Text));
				expectingOperator = true;
				break;
			case TokenType.DateConstant:
			{
				if (TryParseDateConstant(textConv, token.Text, out var result))
				{
					Push(stack, new ConstantExpression(result));
					expectingOperator = true;
					break;
				}
				throw new ParseException("Invalid date constant: " + token.Text);
			}
			case TokenType.Not:
			{
				ParseExpression(stack, expectingOperator: false, 90, left: true, entityId, text, ref position);
				if (stack.Count < 1)
				{
					throw new ParseException("Missing argument for NOT.", num, position);
				}
				Expression expression5 = stack.Pop();
				Push(stack, new NotExpression(expression5));
				expectingOperator = true;
				break;
			}
			case TokenType.And:
			{
				ParseExpression(stack, expectingOperator: false, 10, left: true, entityId, text, ref position);
				if (stack.Count < 2)
				{
					throw new ParseException(string.Concat("Missing argument for '", token.Type, "'."), num, position);
				}
				Expression expression8 = stack.Pop();
				Expression expression9 = stack.Pop();
				Push(stack, new AndExpression(expression9, expression8));
				expectingOperator = true;
				break;
			}
			case TokenType.Or:
			{
				ParseExpression(stack, expectingOperator: false, 7, left: true, entityId, text, ref position);
				if (stack.Count < 2)
				{
					throw new ParseException(string.Concat("Missing argument for '", token.Type, "'."), num, position);
				}
				Expression expression10 = stack.Pop();
				Expression expression11 = stack.Pop();
				Push(stack, new OrExpression(expression11, expression10));
				expectingOperator = true;
				break;
			}
			case TokenType.GreaterThan:
			case TokenType.LessThan:
			case TokenType.GreaterEqual:
			case TokenType.LessEqual:
			{
				ParseExpression(stack, expectingOperator: false, 20, left: true, entityId, text, ref position);
				if (stack.Count < 2)
				{
					throw new ParseException(string.Concat("Missing argument for '", token.Type, "'."), num, position);
				}
				Expression expression12 = stack.Pop();
				Expression expression13 = stack.Pop();
				if (token.Type == TokenType.GreaterThan)
				{
					Push(stack, new GreaterExpression(expression13, expression12));
				}
				else if (token.Type == TokenType.LessThan)
				{
					Push(stack, new LessExpression(expression13, expression12));
				}
				else if (token.Type == TokenType.GreaterEqual)
				{
					Push(stack, new GreaterEqualExpression(expression13, expression12));
				}
				else if (token.Type == TokenType.LessEqual)
				{
					Push(stack, new LessEqualExpression(expression13, expression12));
				}
				expectingOperator = true;
				break;
			}
			case TokenType.Equal:
			case TokenType.NotEqual:
			{
				ParseExpression(stack, expectingOperator: false, 15, left: true, entityId, text, ref position);
				if (stack.Count < 2)
				{
					throw new ParseException(string.Concat("Missing argument for '", token.Type, "'."), num, position);
				}
				Expression expression3 = stack.Pop();
				Expression expression4 = stack.Pop();
				if (token.Type == TokenType.Equal)
				{
					Push(stack, new EqualExpression(expression4, expression3));
				}
				else if (token.Type == TokenType.NotEqual)
				{
					Push(stack, new NotEqualExpression(expression4, expression3));
				}
				expectingOperator = true;
				break;
			}
			case TokenType.StringConcatenation:
			{
				ParseExpression(stack, expectingOperator: false, 25, left: true, entityId, text, ref position);
				if (stack.Count < 2)
				{
					throw new ParseException(string.Concat("Missing argument for '", token.Type, "'."), num, position);
				}
				Expression expression = stack.Pop();
				Expression expression2 = stack.Pop();
				Push(stack, new StringConcatenationExpression(expression2, expression));
				expectingOperator = true;
				break;
			}
			case TokenType.FieldExpression:
				{
					HandleFieldExpression(stack, token, entityId);
					expectingOperator = true;
					break;
				}
				IL_03fa:
				expectingOperator = true;
				break;
			}
			if (!TokenIsTerminal(priority, left, token.Type, text, position))
			{
				num = position;
				token = GetToken(text, ref position);
				continue;
			}
			if (UndoToken(priority, left, token.Type))
			{
				position = num;
			}
			token.Type = TokenType.Undefined;
		}
		if (priority == 100)
		{
			parenthesisLevel--;
		}
	}

	private void HandleFieldExpression(Stack<Expression> stack, ParseToken token, int entityId)
	{
		int field = provider.GetField(entityId, token.Text);
		int propId = (int)((long)field & 0x1FFFFFFFL);
		int entityTypeFromPropId = provider.GetEntityTypeFromPropId(propId);
		if (entityTypeFromPropId != -1)
		{
			entityId = entityTypeFromPropId;
		}
		Push(stack, new FieldExpression(token.Text, entityId, field));
	}

	private object ParseGIToken(string text, ref int position)
	{
		if (GetToken(text, ref position).Type != TokenType.LeftParenthesis)
		{
			throw new ParseException("Missing '(' for GIConstant.", position);
		}
		if (position >= text.Length)
		{
			throw new ParseException("Missing arguments for GIConstant");
		}
		if (text[position] != '\t')
		{
			throw new ParseException("Bad formatted GIConstant");
		}
		position++;
		int num = text.IndexOf('\t', position);
		if (num == -1 || num + 1 >= text.Length)
		{
			throw new ParseException("Bad formatted GIConstant");
		}
		string expressionText = text.Substring(position, num - position);
		position = num;
		if (GetToken(text, ref position).Type != TokenType.RightParenthesis)
		{
			throw new ParseException("Missing ')' for GIConstant.");
		}
		return ParseGIConstant(expressionText);
	}

	internal void ParseFunction(Stack<Expression> stack, int priority, bool left, int entityId, ParseToken token, string text, ref int position)
	{
		string text2 = token.Text;
		PredefinedFunction function = parseInfo.GetFunction(text2);
		if (function == PredefinedFunction.None)
		{
			throw new ParseException(string.Format(CultureInfo.InvariantCulture, "Unrecognized function '{0}'", new object[1] { text2 }));
		}
		int num = (int)function;
		if (num < 0 || num > functionInfo.Length)
		{
			throw new ParseException(string.Format(CultureInfo.InvariantCulture, "Invalid function '{0}'", new object[1] { text2 }));
		}
		FunctionParseInfo info = functionInfo[num];
		if (info.MaximumArgumentCount == 0)
		{
			token = PeekToken(text, position);
			if (token.Type == TokenType.LeftParenthesis)
			{
				token = GetToken(text, ref position);
				token = GetToken(text, ref position);
				if (token.Type == TokenType.Undefined)
				{
					throw new ParseException(string.Format(CultureInfo.InvariantCulture, "Missing ')' for function ({0})", new object[1] { text2 }), position);
				}
				if (token.Type != TokenType.RightParenthesis)
				{
					throw new ParseException(string.Format(CultureInfo.InvariantCulture, "Arguments were supplied to {0}, a zero-argument function", new object[1] { text2 }), position);
				}
			}
		}
		else
		{
			token = GetToken(text, ref position);
			if (token.Type != TokenType.LeftParenthesis)
			{
				throw new ParseException(string.Format(CultureInfo.InvariantCulture, "Missing '(' for function ({0})", new object[1] { text2 }), position);
			}
		}
		int count = stack.Count;
		int i;
		for (i = 0; i < info.MinimumArgumentCount - 1; i++)
		{
			int position2 = 0;
			ParseExpression(stack, expectingOperator: false, 100, left: true, entityId, ReadUntilMatching(text, ref position, parseInfo.ListSeparator, trim: false), ref position2);
			CheckStackCount(stack, count + i + 1, position);
		}
		if (!info.VariableArgumentCount)
		{
			if (info.MinimumArgumentCount > 0)
			{
				int position3 = 0;
				ParseExpression(stack, expectingOperator: false, 100, left: true, entityId, ReadUntilMatching(text, ref position, ')', trim: false), ref position3);
				i++;
				CheckStackCount(stack, count + i, position);
			}
		}
		else
		{
			bool readPrimaryEndChar = false;
			while (!readPrimaryEndChar)
			{
				int position4 = 0;
				string text3 = ReadUntilMatching(text, ref position, ')', parseInfo.ListSeparator, trim: false, out readPrimaryEndChar);
				ParseExpression(stack, expectingOperator: false, 100, left: true, entityId, text3, ref position4);
				i++;
				if (readPrimaryEndChar && stack.Count + 1 == i)
				{
					i--;
				}
				CheckStackCount(stack, count + i, position);
				if (i > info.MaximumArgumentCount)
				{
					int maximumArgumentCount = info.MaximumArgumentCount;
					bool flag = maximumArgumentCount != 1;
					string message = string.Format(CultureInfo.InvariantCulture, "Function '{0}' expects a maximum of {1} argument{2}.  Argument {3} ({4}) unexpected.", text2, maximumArgumentCount, flag ? "s" : "", i, stack.Peek());
					throw new ParseException(message, position);
				}
			}
		}
		if (stack.Count >= i)
		{
			Expression[] array = new Expression[i];
			for (int num2 = i - 1; num2 >= 0; num2--)
			{
				array[num2] = stack.Pop();
			}
			PushFunction(stack, info, array);
			return;
		}
		throw new ParseException(string.Concat("Not enough arguments supplied to function '", info.Type, "'."));
	}

	private static void CheckStackCount(Stack<Expression> stack, int expectedCount, int position)
	{
		if (stack.Count != expectedCount)
		{
			throw new ParseException("Invalid expression", position);
		}
	}

	private static int GetPriority(TokenType type)
	{
		switch (type)
		{
		case TokenType.Not:
			return 90;
		case TokenType.And:
			return 10;
		case TokenType.Or:
			return 7;
		case TokenType.Add:
		case TokenType.Subtract:
			return 30;
		case TokenType.Multiply:
		case TokenType.Divide:
		case TokenType.Mod:
		case TokenType.IntegerDivide:
			return 40;
		case TokenType.Power:
			return 50;
		case TokenType.GreaterThan:
		case TokenType.LessThan:
		case TokenType.GreaterEqual:
		case TokenType.LessEqual:
			return 20;
		case TokenType.Equal:
		case TokenType.NotEqual:
			return 15;
		case TokenType.StringConcatenation:
			return 25;
		default:
			return 100;
		}
	}

	private static bool UndoToken(int priority, bool left, TokenType type)
	{
		if (type != TokenType.Undefined && left)
		{
			return priority == GetPriority(type);
		}
		return false;
	}

	private bool TokenIsTerminal(int priority, bool left, TokenType type, string text, int position)
	{
		if (type == TokenType.Undefined)
		{
			return true;
		}
		if (priority == 100)
		{
			return false;
		}
		if (left)
		{
			int priority2 = GetPriority(PeekToken(text, position).Type);
			return priority2 <= priority;
		}
		int priority3 = GetPriority(PeekToken(text, position).Type);
		return priority3 < priority;
	}

	private ParseToken PeekToken(string text, int position)
	{
		int position2 = position;
		return GetToken(text, ref position2);
	}

	private ParseToken GetToken(string text, ref int position)
	{
		SkipWhiteSpace(text, ref position);
		if (position >= text.Length)
		{
			return new ParseToken(null, TokenType.Undefined);
		}
		TokenType type;
		int tokenType = GetTokenType(text, position, allowIdentifier: true, out type);
		switch (type)
		{
		case TokenType.ConstantIdentifier:
		{
			position += tokenType;
			string text3 = text.Substring(position - tokenType, tokenType).ToLowerInvariant();
			return new ParseToken(text3, TokenType.ConstantIdentifier);
		}
		default:
			position += tokenType;
			return new ParseToken(text.Substring(position - tokenType, tokenType), type);
		case TokenType.Undefined:
		{
			if (text[position] == '[')
			{
				position++;
				return new ParseToken(ReadUntil(text, ref position, ']', trim: true), TokenType.FieldExpression);
			}
			for (int i = 0; i < QuoteChars.Length; i++)
			{
				if (text[position] != QuoteChars[i])
				{
					continue;
				}
				int num = position++;
				while (position < text.Length && (text[position] != QuoteChars[i] || (position < text.Length - 1 && text[position + 1] == QuoteChars[i])))
				{
					if (text[position] == QuoteChars[i] && position < text.Length - 1 && text[position + 1] == QuoteChars[i])
					{
						position += 2;
					}
					else
					{
						position++;
					}
				}
				if (position == text.Length)
				{
					throw new ParseException("Could not find end of string", num, position);
				}
				position++;
				return new ParseToken(text.Substring(num, position - num), TokenType.StringConstant);
			}
			if (text[position] == '#')
			{
				position++;
				return new ParseToken(ReadUntil(text, ref position, '#', trim: false), TokenType.DateConstant);
			}
			int num2 = position;
			position = FindEndOfToken(text, position);
			string text2 = text.Substring(num2, position - num2);
			type = ((PeekToken(text, position).Type == TokenType.LeftParenthesis) ? TokenType.Identifier : TokenType.Constant);
			return new ParseToken(text2, type);
		}
		}
	}

	private void Push(Stack<Expression> stack, Expression expression)
	{
		if (optimizeConstantExpressions && !(expression is FieldExpression))
		{
			FieldExpression[] dependentFields = expression.GetDependentFields();
			if (dependentFields == null || dependentFields.Length == 0)
			{
				object constant = expression.Evaluate(null, Guid.Empty);
				expression = new ConstantExpression(constant);
			}
		}
		stack.Push(expression);
	}

	private void PushFunction(Stack<Expression> stack, FunctionParseInfo info, Expression[] subexpr)
	{
		Expression expression = CreateFunction(info, subexpr);
		if (expression == null)
		{
			throw new ParseException(string.Concat("Invalid function '", info.Type, "'."));
		}
		Push(stack, expression);
	}

	private void SetupFunctionInfo()
	{
		int num = 78;
		functionInfo = new FunctionParseInfo[num];
		ref FunctionParseInfo reference = ref functionInfo[52];
		reference = new FunctionParseInfo(PredefinedFunction.Abs, 1);
		ref FunctionParseInfo reference2 = ref functionInfo[53];
		reference2 = new FunctionParseInfo(PredefinedFunction.ArcTan, 1);
		ref FunctionParseInfo reference3 = ref functionInfo[14];
		reference3 = new FunctionParseInfo(PredefinedFunction.Boolean, 1);
		ref FunctionParseInfo reference4 = ref functionInfo[15];
		reference4 = new FunctionParseInfo(PredefinedFunction.Byte, 1);
		ref FunctionParseInfo reference5 = ref functionInfo[7];
		reference5 = new FunctionParseInfo(PredefinedFunction.Choose, 1, 29);
		ref FunctionParseInfo reference6 = ref functionInfo[37];
		reference6 = new FunctionParseInfo(PredefinedFunction.Char, 1);
		ref FunctionParseInfo reference7 = ref functionInfo[36];
		reference7 = new FunctionParseInfo(PredefinedFunction.CharCode, 1);
		ref FunctionParseInfo reference8 = ref functionInfo[1];
		reference8 = new FunctionParseInfo(PredefinedFunction.Conditional, 3);
		ref FunctionParseInfo reference9 = ref functionInfo[54];
		reference9 = new FunctionParseInfo(PredefinedFunction.Cos, 1);
		ref FunctionParseInfo reference10 = ref functionInfo[16];
		reference10 = new FunctionParseInfo(PredefinedFunction.Currency, 1);
		ref FunctionParseInfo reference11 = ref functionInfo[32];
		reference11 = new FunctionParseInfo(PredefinedFunction.CurrentDate, 0);
		ref FunctionParseInfo reference12 = ref functionInfo[17];
		reference12 = new FunctionParseInfo(PredefinedFunction.Date, 1);
		ref FunctionParseInfo reference13 = ref functionInfo[11];
		reference13 = new FunctionParseInfo(PredefinedFunction.DateConvert, 1, 2);
		ref FunctionParseInfo reference14 = ref functionInfo[66];
		reference14 = new FunctionParseInfo(PredefinedFunction.DateDiff, 3, 5);
		ref FunctionParseInfo reference15 = ref functionInfo[67];
		reference15 = new FunctionParseInfo(PredefinedFunction.DatePart, 2, 4);
		ref FunctionParseInfo reference16 = ref functionInfo[68];
		reference16 = new FunctionParseInfo(PredefinedFunction.DateSerial, 3);
		ref FunctionParseInfo reference17 = ref functionInfo[69];
		reference17 = new FunctionParseInfo(PredefinedFunction.DateValue, 1);
		ref FunctionParseInfo reference18 = ref functionInfo[28];
		reference18 = new FunctionParseInfo(PredefinedFunction.Day, 1);
		ref FunctionParseInfo reference19 = ref functionInfo[18];
		reference19 = new FunctionParseInfo(PredefinedFunction.Decimal, 1);
		ref FunctionParseInfo reference20 = ref functionInfo[19];
		reference20 = new FunctionParseInfo(PredefinedFunction.Double, 1);
		ref FunctionParseInfo reference21 = ref functionInfo[10];
		reference21 = new FunctionParseInfo(PredefinedFunction.DurationConvert, 1, 2);
		ref FunctionParseInfo reference22 = ref functionInfo[55];
		reference22 = new FunctionParseInfo(PredefinedFunction.Exp, 1);
		ref FunctionParseInfo reference23 = ref functionInfo[39];
		reference23 = new FunctionParseInfo(PredefinedFunction.FindString, 2, 4);
		ref FunctionParseInfo reference24 = ref functionInfo[56];
		reference24 = new FunctionParseInfo(PredefinedFunction.Fix, 1);
		ref FunctionParseInfo reference25 = ref functionInfo[38];
		reference25 = new FunctionParseInfo(PredefinedFunction.Format, 1, 4);
		ref FunctionParseInfo reference26 = ref functionInfo[13];
		reference26 = new FunctionParseInfo(PredefinedFunction.Hex, 1);
		ref FunctionParseInfo reference27 = ref functionInfo[27];
		reference27 = new FunctionParseInfo(PredefinedFunction.Hour, 1);
		ref FunctionParseInfo reference28 = ref functionInfo[57];
		reference28 = new FunctionParseInfo(PredefinedFunction.Int, 1);
		ref FunctionParseInfo reference29 = ref functionInfo[20];
		reference29 = new FunctionParseInfo(PredefinedFunction.Integer, 1);
		ref FunctionParseInfo reference30 = ref functionInfo[75];
		reference30 = new FunctionParseInfo(PredefinedFunction.IsDate, 1);
		ref FunctionParseInfo reference31 = ref functionInfo[5];
		reference31 = new FunctionParseInfo(PredefinedFunction.IsNumeric, 1);
		ref FunctionParseInfo reference32 = ref functionInfo[6];
		reference32 = new FunctionParseInfo(PredefinedFunction.IsNull, 1);
		ref FunctionParseInfo reference33 = ref functionInfo[40];
		reference33 = new FunctionParseInfo(PredefinedFunction.LowerCase, 1);
		ref FunctionParseInfo reference34 = ref functionInfo[41];
		reference34 = new FunctionParseInfo(PredefinedFunction.Left, 2);
		ref FunctionParseInfo reference35 = ref functionInfo[42];
		reference35 = new FunctionParseInfo(PredefinedFunction.Length, 1);
		ref FunctionParseInfo reference36 = ref functionInfo[43];
		reference36 = new FunctionParseInfo(PredefinedFunction.LeftTrim, 1);
		ref FunctionParseInfo reference37 = ref functionInfo[58];
		reference37 = new FunctionParseInfo(PredefinedFunction.Log, 1);
		ref FunctionParseInfo reference38 = ref functionInfo[21];
		reference38 = new FunctionParseInfo(PredefinedFunction.Long, 1);
		ref FunctionParseInfo reference39 = ref functionInfo[26];
		reference39 = new FunctionParseInfo(PredefinedFunction.Minute, 1);
		ref FunctionParseInfo reference40 = ref functionInfo[29];
		reference40 = new FunctionParseInfo(PredefinedFunction.Month, 1);
		ref FunctionParseInfo reference41 = ref functionInfo[31];
		reference41 = new FunctionParseInfo(PredefinedFunction.Now, 0);
		ref FunctionParseInfo reference42 = ref functionInfo[73];
		reference42 = new FunctionParseInfo(PredefinedFunction.NumberToString, 1);
		ref FunctionParseInfo reference43 = ref functionInfo[12];
		reference43 = new FunctionParseInfo(PredefinedFunction.Oct, 1);
		ref FunctionParseInfo reference44 = ref functionInfo[2];
		reference44 = new FunctionParseInfo(PredefinedFunction.ProjectDateDiff, 2, 3);
		ref FunctionParseInfo reference45 = ref functionInfo[3];
		reference45 = new FunctionParseInfo(PredefinedFunction.ProjectDateAdd, 2, 3);
		ref FunctionParseInfo reference46 = ref functionInfo[4];
		reference46 = new FunctionParseInfo(PredefinedFunction.ProjectDateSubtract, 2, 3);
		ref FunctionParseInfo reference47 = ref functionInfo[64];
		reference47 = new FunctionParseInfo(PredefinedFunction.ProjectDateValue, 1);
		ref FunctionParseInfo reference48 = ref functionInfo[65];
		reference48 = new FunctionParseInfo(PredefinedFunction.ProjectDurationValue, 1);
		ref FunctionParseInfo reference49 = ref functionInfo[45];
		reference49 = new FunctionParseInfo(PredefinedFunction.RepeatChar, 2);
		ref FunctionParseInfo reference50 = ref functionInfo[46];
		reference50 = new FunctionParseInfo(PredefinedFunction.Right, 2);
		ref FunctionParseInfo reference51 = ref functionInfo[59];
		reference51 = new FunctionParseInfo(PredefinedFunction.Random, 0, 1);
		ref FunctionParseInfo reference52 = ref functionInfo[47];
		reference52 = new FunctionParseInfo(PredefinedFunction.RightTrim, 1);
		ref FunctionParseInfo reference53 = ref functionInfo[76];
		reference53 = new FunctionParseInfo(PredefinedFunction.Round, 1, 2);
		ref FunctionParseInfo reference54 = ref functionInfo[25];
		reference54 = new FunctionParseInfo(PredefinedFunction.Second, 1);
		ref FunctionParseInfo reference55 = ref functionInfo[60];
		reference55 = new FunctionParseInfo(PredefinedFunction.Sign, 1);
		ref FunctionParseInfo reference56 = ref functionInfo[61];
		reference56 = new FunctionParseInfo(PredefinedFunction.Sin, 1);
		ref FunctionParseInfo reference57 = ref functionInfo[48];
		reference57 = new FunctionParseInfo(PredefinedFunction.Space, 1);
		ref FunctionParseInfo reference58 = ref functionInfo[62];
		reference58 = new FunctionParseInfo(PredefinedFunction.SquareRoot, 1);
		ref FunctionParseInfo reference59 = ref functionInfo[22];
		reference59 = new FunctionParseInfo(PredefinedFunction.Single, 1);
		ref FunctionParseInfo reference60 = ref functionInfo[23];
		reference60 = new FunctionParseInfo(PredefinedFunction.String, 1);
		ref FunctionParseInfo reference61 = ref functionInfo[49];
		reference61 = new FunctionParseInfo(PredefinedFunction.StringCompare, 2, 3);
		ref FunctionParseInfo reference62 = ref functionInfo[8];
		reference62 = new FunctionParseInfo(PredefinedFunction.StringConvert, 2, 3);
		ref FunctionParseInfo reference63 = ref functionInfo[44];
		reference63 = new FunctionParseInfo(PredefinedFunction.Substring, 1, 3);
		ref FunctionParseInfo reference64 = ref functionInfo[9];
		reference64 = new FunctionParseInfo(PredefinedFunction.Switch, 0, 28);
		ref FunctionParseInfo reference65 = ref functionInfo[63];
		reference65 = new FunctionParseInfo(PredefinedFunction.Tan, 1);
		ref FunctionParseInfo reference66 = ref functionInfo[33];
		reference66 = new FunctionParseInfo(PredefinedFunction.Time, 0);
		ref FunctionParseInfo reference67 = ref functionInfo[34];
		reference67 = new FunctionParseInfo(PredefinedFunction.Timer, 0);
		ref FunctionParseInfo reference68 = ref functionInfo[70];
		reference68 = new FunctionParseInfo(PredefinedFunction.TimeSerial, 3);
		ref FunctionParseInfo reference69 = ref functionInfo[71];
		reference69 = new FunctionParseInfo(PredefinedFunction.TimeValue, 1);
		ref FunctionParseInfo reference70 = ref functionInfo[50];
		reference70 = new FunctionParseInfo(PredefinedFunction.Trim, 1);
		ref FunctionParseInfo reference71 = ref functionInfo[51];
		reference71 = new FunctionParseInfo(PredefinedFunction.UpperCase, 1);
		ref FunctionParseInfo reference72 = ref functionInfo[72];
		reference72 = new FunctionParseInfo(PredefinedFunction.Val, 1);
		ref FunctionParseInfo reference73 = ref functionInfo[24];
		reference73 = new FunctionParseInfo(PredefinedFunction.Variant, 1);
		ref FunctionParseInfo reference74 = ref functionInfo[35];
		reference74 = new FunctionParseInfo(PredefinedFunction.Weekday, 1, 2);
		ref FunctionParseInfo reference75 = ref functionInfo[30];
		reference75 = new FunctionParseInfo(PredefinedFunction.Year, 1);
		ref FunctionParseInfo reference76 = ref functionInfo[77];
		reference76 = new FunctionParseInfo(PredefinedFunction.DateAdd, 3);
	}

	private static Expression CreateFunction(FunctionParseInfo info, Expression[] arguments)
	{
		Expression result = null;
		switch (info.Type)
		{
		case PredefinedFunction.Abs:
			result = new AbsoluteValueExpression(arguments[0]);
			break;
		case PredefinedFunction.ArcTan:
			result = new ArcTangentExpression(arguments[0]);
			break;
		case PredefinedFunction.Boolean:
			result = new BooleanExpression(arguments[0]);
			break;
		case PredefinedFunction.Byte:
			result = new ByteExpression(arguments[0]);
			break;
		case PredefinedFunction.CharCode:
			result = new CharCodeExpression(arguments[0]);
			break;
		case PredefinedFunction.Choose:
			result = new ChooseExpression(arguments);
			break;
		case PredefinedFunction.Char:
			result = new CharExpression(arguments[0]);
			break;
		case PredefinedFunction.Conditional:
			result = new ConditionalExpression(arguments[0], arguments[1], arguments[2]);
			break;
		case PredefinedFunction.Cos:
			result = new CosExpression(arguments[0]);
			break;
		case PredefinedFunction.CurrentDate:
			result = new CurrentDateExpression();
			break;
		case PredefinedFunction.Currency:
			result = new CurrencyExpression(arguments[0]);
			break;
		case PredefinedFunction.Date:
			result = new DateExpression(arguments[0]);
			break;
		case PredefinedFunction.DateAdd:
			result = new DateAddExpression(arguments[0], arguments[1], arguments[2]);
			break;
		case PredefinedFunction.DateDiff:
			if (arguments.Length == 3)
			{
				result = new DateDiffExpression(arguments[0], arguments[1], arguments[2]);
				break;
			}
			if (arguments.Length == 4)
			{
				result = new DateDiffExpression(arguments[0], arguments[1], arguments[2], arguments[3]);
				break;
			}
			if (arguments.Length == 5)
			{
				result = new DateDiffExpression(arguments[0], arguments[1], arguments[2], arguments[3], arguments[4]);
				break;
			}
			throw new ParseException("Too many arguments for this function");
		case PredefinedFunction.DatePart:
			if (arguments.Length == 2)
			{
				result = new DatePartExpression(arguments[0], arguments[1]);
			}
			else if (arguments.Length == 3)
			{
				result = new DatePartExpression(arguments[0], arguments[1], arguments[2]);
			}
			else if (arguments.Length == 4)
			{
				result = new DatePartExpression(arguments[0], arguments[1], arguments[2], arguments[3]);
			}
			break;
		case PredefinedFunction.DateValue:
			result = new DateValueExpression(arguments[0]);
			break;
		case PredefinedFunction.Day:
			result = new DayExpression(arguments[0]);
			break;
		case PredefinedFunction.Decimal:
			result = new DecimalExpression(arguments[0]);
			break;
		case PredefinedFunction.Double:
			result = new DoubleExpression(arguments[0]);
			break;
		case PredefinedFunction.Exp:
			result = new ExpExpression(arguments[0]);
			break;
		case PredefinedFunction.FindString:
			if (arguments.Length == 2)
			{
				result = new FindStringExpression(arguments[0], arguments[1]);
			}
			else if (arguments.Length == 3)
			{
				result = new FindStringExpression(arguments[0], arguments[1], arguments[2]);
			}
			else if (arguments.Length == 4)
			{
				result = new FindStringExpression(arguments[0], arguments[1], arguments[2], arguments[3]);
			}
			break;
		case PredefinedFunction.Format:
			if (arguments.Length == 1)
			{
				result = new FormatExpression(arguments[0]);
			}
			else if (arguments.Length == 2)
			{
				result = new FormatExpression(arguments[0], arguments[1]);
			}
			else if (arguments.Length == 3)
			{
				result = new FormatExpression(arguments[0], arguments[1], arguments[2]);
			}
			else if (arguments.Length == 4)
			{
				result = new FormatExpression(arguments[0], arguments[1], arguments[2], arguments[3]);
			}
			break;
		case PredefinedFunction.Fix:
			result = new FixExpression(arguments[0]);
			break;
		case PredefinedFunction.Int:
			result = new IntExpression(arguments[0]);
			break;
		case PredefinedFunction.Log:
			result = new LogExpression(arguments[0]);
			break;
		case PredefinedFunction.Long:
			result = new Int32Expression(arguments[0]);
			break;
		case PredefinedFunction.LowerCase:
			result = new LowerCaseExpression(arguments[0]);
			break;
		case PredefinedFunction.ProjectDateDiff:
			if (arguments.Length == 2)
			{
				result = new ProjDateDiffExpression(arguments[0], arguments[1]);
			}
			else if (arguments.Length == 3)
			{
				result = new ProjDateDiffExpression(arguments[0], arguments[1], arguments[2]);
			}
			break;
		case PredefinedFunction.ProjectDateAdd:
			if (arguments.Length == 2)
			{
				result = new ProjDateAddExpression(arguments[0], arguments[1]);
			}
			else if (arguments.Length == 3)
			{
				result = new ProjDateAddExpression(arguments[0], arguments[1], arguments[2]);
			}
			break;
		case PredefinedFunction.ProjectDateSubtract:
			if (arguments.Length == 2)
			{
				result = new DateSubtractExpression(arguments[0], arguments[1]);
			}
			else if (arguments.Length == 3)
			{
				result = new DateSubtractExpression(arguments[0], arguments[1], arguments[2]);
			}
			break;
		case PredefinedFunction.Hex:
			result = new HexExpression(arguments[0]);
			break;
		case PredefinedFunction.Hour:
			result = new HourExpression(arguments[0]);
			break;
		case PredefinedFunction.Integer:
			result = new Int16Expression(arguments[0]);
			break;
		case PredefinedFunction.IsDate:
			result = new IsDateExpression(arguments[0]);
			break;
		case PredefinedFunction.IsNull:
			result = new IsNullExpression(arguments[0]);
			break;
		case PredefinedFunction.IsNumeric:
			result = new IsNumericExpression(arguments[0]);
			break;
		case PredefinedFunction.Left:
			result = new LeftExpression(arguments[0], arguments[1]);
			break;
		case PredefinedFunction.LeftTrim:
			result = new LeftTrimExpression(arguments[0]);
			break;
		case PredefinedFunction.Length:
			result = new LengthExpression(arguments[0]);
			break;
		case PredefinedFunction.Minute:
			result = new MinuteExpression(arguments[0]);
			break;
		case PredefinedFunction.Month:
			result = new MonthExpression(arguments[0]);
			break;
		case PredefinedFunction.Now:
			result = new NowExpression();
			break;
		case PredefinedFunction.NumberToString:
			result = new NumberToStringExpression(arguments[0]);
			break;
		case PredefinedFunction.Oct:
			result = new OctExpression(arguments[0]);
			break;
		case PredefinedFunction.ProjectDateValue:
			result = new ProjectDateValueExpression(arguments[0]);
			break;
		case PredefinedFunction.ProjectDurationValue:
			result = new ProjectDurationValueExpression(arguments[0]);
			break;
		case PredefinedFunction.DateConvert:
			if (arguments.Length == 1)
			{
				result = new DateConversionExpression(arguments[0]);
			}
			else if (arguments.Length == 2)
			{
				result = new DateConversionExpression(arguments[0], arguments[1]);
			}
			break;
		case PredefinedFunction.DateSerial:
			result = new DateSerialExpression(arguments[0], arguments[1], arguments[2]);
			break;
		case PredefinedFunction.DurationConvert:
			if (arguments.Length == 1)
			{
				result = new DurationConversionExpression(arguments[0]);
			}
			else if (arguments.Length == 2)
			{
				result = new DurationConversionExpression(arguments[0], arguments[1]);
			}
			break;
		case PredefinedFunction.Random:
			if (arguments.Length == 0)
			{
				result = new RandomExpression();
			}
			else if (arguments.Length == 1)
			{
				result = new RandomExpression(arguments[0]);
			}
			break;
		case PredefinedFunction.RepeatChar:
			result = new RepeatCharExpression(arguments[0], arguments[1]);
			break;
		case PredefinedFunction.Right:
			result = new RightExpression(arguments[0], arguments[1]);
			break;
		case PredefinedFunction.RightTrim:
			result = new RightTrimExpression(arguments[0]);
			break;
		case PredefinedFunction.Round:
			if (arguments.Length == 1)
			{
				result = new RoundExpression(arguments[0]);
			}
			else if (arguments.Length == 2)
			{
				result = new RoundExpression(arguments[0], arguments[1]);
			}
			break;
		case PredefinedFunction.Second:
			result = new SecondExpression(arguments[0]);
			break;
		case PredefinedFunction.Sign:
			result = new SignExpression(arguments[0]);
			break;
		case PredefinedFunction.Sin:
			result = new SinExpression(arguments[0]);
			break;
		case PredefinedFunction.Single:
			result = new SingleExpression(arguments[0]);
			break;
		case PredefinedFunction.Space:
			result = new SpaceExpression(arguments[0]);
			break;
		case PredefinedFunction.String:
			result = new StringExpression(arguments[0]);
			break;
		case PredefinedFunction.StringConvert:
			if (arguments.Length == 2)
			{
				result = new StringConversionExpression(arguments[0], arguments[1]);
			}
			else if (arguments.Length == 3)
			{
				result = new StringConversionExpression(arguments[0], arguments[1], arguments[2]);
			}
			break;
		case PredefinedFunction.StringCompare:
			if (arguments.Length == 2)
			{
				result = new StringComparisonExpression(arguments[0], arguments[1]);
			}
			else if (arguments.Length == 3)
			{
				result = new StringComparisonExpression(arguments[0], arguments[1], arguments[2]);
			}
			break;
		case PredefinedFunction.Substring:
			if (arguments.Length == 1)
			{
				result = new SubstringExpression(arguments[0]);
			}
			else if (arguments.Length == 2)
			{
				result = new SubstringExpression(arguments[0], arguments[1]);
			}
			else if (arguments.Length == 3)
			{
				result = new SubstringExpression(arguments[0], arguments[1], arguments[2]);
			}
			break;
		case PredefinedFunction.SquareRoot:
			result = new SquareRootExpression(arguments[0]);
			break;
		case PredefinedFunction.Switch:
			result = new SwitchExpression(arguments);
			break;
		case PredefinedFunction.Tan:
			result = new TanExpression(arguments[0]);
			break;
		case PredefinedFunction.Time:
			result = new TimeExpression();
			break;
		case PredefinedFunction.TimeValue:
			result = new TimeValueExpression(arguments[0]);
			break;
		case PredefinedFunction.Timer:
			result = new TimerExpression();
			break;
		case PredefinedFunction.TimeSerial:
			result = new TimeSerialExpression(arguments[0], arguments[1], arguments[2]);
			break;
		case PredefinedFunction.Trim:
			result = new TrimExpression(arguments[0]);
			break;
		case PredefinedFunction.UpperCase:
			result = new UpperCaseExpression(arguments[0]);
			break;
		case PredefinedFunction.Val:
			result = new NumberExpression(arguments[0]);
			break;
		case PredefinedFunction.Variant:
			result = new VariantExpression(arguments[0]);
			break;
		case PredefinedFunction.Weekday:
			if (arguments.Length == 1)
			{
				result = new DayOfWeekExpression(arguments[0]);
			}
			else if (arguments.Length == 2)
			{
				result = new DayOfWeekExpression(arguments[0], arguments[1]);
			}
			break;
		case PredefinedFunction.Year:
			result = new YearExpression(arguments[0]);
			break;
		default:
			throw new ParseException("Invalid function type.");
		}
		return result;
	}

	private static void SkipWhiteSpace(string text, ref int position)
	{
		while (position < text.Length && char.IsWhiteSpace(text[position]))
		{
			position++;
		}
	}

	private int FindEndOfToken(string text, int position)
	{
		TokenType type = TokenType.Undefined;
		int num = 0;
		while (position < text.Length && !char.IsWhiteSpace(text[position]) && type == TokenType.Undefined)
		{
			GetTokenType(text, position, allowIdentifier: true, out type, out var endPosition);
			if ((type == TokenType.Add || type == TokenType.Subtract) && position > 1 && char.ToLower(text[position - 1], CultureInfo.InvariantCulture) == 'e' && text.Substring(num, position - num - 1).ToCharArray().All((char t) => char.IsNumber(t) || t == parseInfo.ListSeparator))
			{
				position++;
				type = TokenType.Undefined;
			}
			else if (type == TokenType.Undefined)
			{
				position = endPosition;
			}
		}
		return position;
	}

	private static string ReadUntil(string text, ref int position, char endChar, bool trim)
	{
		return ReadUntil(text, ref position, endChar, trim, inclusive: false);
	}

	private static string ReadUntil(string text, ref int position, char endChar, bool trim, bool inclusive)
	{
		int num = text.IndexOf(endChar, position + (inclusive ? 1 : 0), text.Length - position - (inclusive ? 1 : 0));
		if (num >= position)
		{
			string text2 = text.Substring(position, num - position + (inclusive ? 1 : 0));
			position = num + 1;
			if (!trim)
			{
				return text2;
			}
			return text2.Trim();
		}
		throw new ParseException("Token '" + endChar + "' not found.", position, text.Length);
	}

	private static string ReadUntilMatching(string text, ref int position, char endChar, bool trim)
	{
		int num = 0;
		int i;
		for (i = position; i < text.Length; i++)
		{
			char c = text[i];
			switch (c)
			{
			case '"':
			case '\'':
			{
				int num2 = i + 1;
				while (num2 < text.Length)
				{
					if (text[num2] != c)
					{
						num2++;
						continue;
					}
					if (num2 + 1 >= text.Length || text[num2 + 1] != c)
					{
						break;
					}
					num2 += 2;
				}
				i = num2;
				continue;
			}
			case '[':
			{
				int num3 = text.IndexOf(']', i);
				i = ((num3 == -1) ? text.Length : num3);
				continue;
			}
			default:
				if (c != endChar || num != 0)
				{
					switch (c)
					{
					case '(':
						num++;
						break;
					case ')':
						num--;
						break;
					}
					continue;
				}
				break;
			}
			break;
		}
		if (i < text.Length)
		{
			string text2 = text.Substring(position, i - position);
			position = i + 1;
			if (!trim)
			{
				return text2;
			}
			return text2.Trim();
		}
		throw new ParseException("Token '" + endChar + "' not found.");
	}

	private static string ReadUntilMatching(string text, ref int position, char primaryEndChar, char secondaryEndChar, bool trim, out bool readPrimaryEndChar)
	{
		readPrimaryEndChar = false;
		int num = 0;
		int i;
		for (i = position; i < text.Length; i++)
		{
			char c = text[i];
			switch (c)
			{
			case '"':
			case '\'':
			{
				int num2 = i + 1;
				while (num2 < text.Length)
				{
					if (text[num2] != c)
					{
						num2++;
						continue;
					}
					if (num2 + 1 >= text.Length || text[num2 + 1] != c)
					{
						break;
					}
					num2 += 2;
				}
				i = num2;
				continue;
			}
			case '[':
			{
				int num3 = text.IndexOf(']', i);
				i = ((num3 == -1) ? text.Length : num3);
				continue;
			}
			default:
				if ((c != primaryEndChar && c != secondaryEndChar) || num != 0)
				{
					switch (c)
					{
					case '(':
						num++;
						break;
					case ')':
						num--;
						break;
					}
					continue;
				}
				break;
			}
			readPrimaryEndChar = c == primaryEndChar;
			break;
		}
		if (i < text.Length)
		{
			string text2 = text.Substring(position, i - position);
			position = i + 1;
			if (!trim)
			{
				return text2;
			}
			return text2.Trim();
		}
		throw new ParseException("Did not read '" + primaryEndChar + "' or '" + secondaryEndChar + "'.");
	}

	private int GetTokenType(string text, int position, bool allowIdentifier, out TokenType type)
	{
		int endPosition;
		return GetTokenType(text, position, allowIdentifier, out type, out endPosition);
	}

	private int GetTokenType(string text, int position, bool allowIdentifier, out TokenType type, out int endPosition)
	{
		char c = char.ToLowerInvariant(text[position]);
		endPosition = 0;
		switch (c)
		{
		case '+':
			type = TokenType.Add;
			return 1;
		case '-':
			type = TokenType.Subtract;
			return 1;
		case '*':
			type = TokenType.Multiply;
			return 1;
		case '/':
			type = TokenType.Divide;
			return 1;
		case '\\':
			type = TokenType.IntegerDivide;
			return 1;
		case '^':
			type = TokenType.Power;
			return 1;
		case '(':
			type = TokenType.LeftParenthesis;
			return 1;
		case ')':
			type = TokenType.RightParenthesis;
			return 1;
		case '&':
			type = TokenType.StringConcatenation;
			return 1;
		case '=':
			type = TokenType.Equal;
			return 1;
		case '>':
			if (position + 1 < text.Length && text[position + 1] == '=')
			{
				type = TokenType.GreaterEqual;
				return 2;
			}
			type = TokenType.GreaterThan;
			return 1;
		case '<':
			if (position + 1 < text.Length)
			{
				if (text[position + 1] == '>')
				{
					type = TokenType.NotEqual;
					return 2;
				}
				if (text[position + 1] == '=')
				{
					type = TokenType.LessEqual;
					return 2;
				}
			}
			type = TokenType.LessThan;
			return 1;
		default:
			if (c == parseInfo.ListSeparator)
			{
				type = TokenType.Comma;
				return 1;
			}
			if (allowIdentifier && position < text.Length)
			{
				type = TokenType.Undefined;
				int num = position;
				while (position < text.Length && !char.IsWhiteSpace(text[position]) && type == TokenType.Undefined)
				{
					GetTokenType(text, position, allowIdentifier: false, out type);
					if (type == TokenType.Undefined)
					{
						position++;
					}
				}
				type = TokenType.Undefined;
				string text2 = text.Substring(num, position - num).ToLowerInvariant();
				if (parseInfo.IsConstant(text2))
				{
					ConstantParseInfo constant = parseInfo.GetConstant(text2);
					switch (constant.Operation)
					{
					case Operation.And:
						type = TokenType.And;
						break;
					case Operation.Or:
						type = TokenType.Or;
						break;
					case Operation.Not:
						type = TokenType.Not;
						break;
					case Operation.Mod:
						type = TokenType.Mod;
						break;
					default:
						type = TokenType.ConstantIdentifier;
						if (constant.ConstantValue == null)
						{
							throw new ParseException("Unrecognized constant '" + text2 + "'.");
						}
						break;
					}
					return text2.Length;
				}
			}
			type = TokenType.Undefined;
			endPosition = position;
			return 0;
		}
	}

	internal string TranslateFormula(string formula, ExpressionParser parser, IPlatformContext context, int entityId)
	{
		try
		{
			FormulaWritingVisitor formulaWritingVisitor = new FormulaWritingVisitor();
			Expression expression = parser.Parse(entityId, formula);
			formulaWritingVisitor.VisitRegional(expression, context);
			return formulaWritingVisitor.Formula;
		}
		catch (ParseException ex)
		{
			context.Error.SendTraceTag(1668430183u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Formula is invalid: {0}", PIIUtility.FormatForPIIScrub(formula));
			context.Error.SendTraceTag(1668430184u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, ex.ToString());
		}
		StringBuilder stringBuilder = new StringBuilder(formula.Length);
		char value = context.LocaleCulture.TextInfo.ListSeparator[0];
		for (int i = 0; i < formula.Length; i++)
		{
			if (formula[i] == '\'' || formula[i] == '"')
			{
				char c = formula[i];
				stringBuilder.Append(formula[i]);
				for (i++; i < formula.Length && formula[i] != c; i++)
				{
					stringBuilder.Append(formula[i]);
				}
				stringBuilder.Append(formula[i]);
			}
			else if (formula[i] == ',')
			{
				stringBuilder.Append(value);
			}
			else if (formula[i] == '#')
			{
				int num = formula.IndexOf('#', i + 1);
				if (num == -1)
				{
					return string.Empty;
				}
				string expressionText = formula.Substring(i + 1, num - i - 1);
				if (!TryParseDateConstant(textConv, expressionText, out var result))
				{
					return string.Empty;
				}
				stringBuilder.Append(PrintDateConstant(context.LocaleCulture, result));
				i = num;
			}
			else
			{
				stringBuilder.Append(formula[i]);
			}
		}
		return stringBuilder.ToString();
	}

	internal static string PrintDateConstant(CultureInfo cultureInfo, DateTime dt)
	{
		string text = (dt.Date.Equals(FormulaConvert.WinProjBaseDate) ? dt.ToString(cultureInfo.DateTimeFormat.ShortTimePattern, cultureInfo) : ((!dt.TimeOfDay.Equals(TimeSpan.Zero)) ? dt.ToString(cultureInfo.DateTimeFormat) : dt.ToString(cultureInfo.DateTimeFormat.ShortDatePattern, cultureInfo)));
		return string.Format(cultureInfo, "#{0}#", new object[1] { text });
	}

	internal static bool IsInsideTextConstant(string customFieldFormula, int startPos, int endPos, ref char quoteChar)
	{
		if (startPos < 0 || endPos < startPos || endPos > customFieldFormula.Length)
		{
			return false;
		}
		for (int i = startPos; i < endPos; i++)
		{
			if (QuoteChars.Contains(customFieldFormula[i]))
			{
				if (!QuoteChars.Contains(quoteChar))
				{
					quoteChar = customFieldFormula[i];
				}
				else if (quoteChar == customFieldFormula[i])
				{
					quoteChar = ' ';
				}
			}
		}
		return quoteChar != ' ';
	}
}
