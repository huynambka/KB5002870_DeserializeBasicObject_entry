using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using Microsoft.Ceres.Evaluation.DataModel.Types;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions;

internal class ExpressionParser
{
	private struct Token
	{
		internal TokenId Id;

		internal string Text;

		internal int Pos;
	}

	private enum TokenId
	{
		End,
		Identifier,
		StringLiteral,
		IntegerLiteral,
		RealLiteral,
		Exclamation,
		Percent,
		Amphersand,
		OpenParen,
		CloseParen,
		Asterisk,
		Plus,
		Comma,
		Minus,
		Dot,
		Slash,
		Colon,
		LessThan,
		Equal,
		GreaterThan,
		Question,
		Bar,
		ExclamationEqual,
		DoubleAmphersand,
		LessThanEqual,
		LessGreater,
		DoubleEqual,
		GreaterThanEqual,
		DoubleBar,
		OpenBracket,
		CloseBracket
	}

	private interface ILogicalSignatures
	{
		void F(bool x, bool y);

		void F(bool? x, bool? y);
	}

	private interface IArithmeticSignatures
	{
		void F(int x, int y);

		void F(uint x, uint y);

		void F(long x, long y);

		void F(ulong x, ulong y);

		void F(float x, float y);

		void F(double x, double y);

		void F(decimal x, decimal y);

		void F(int? x, int? y);

		void F(uint? x, uint? y);

		void F(long? x, long? y);

		void F(ulong? x, ulong? y);

		void F(float? x, float? y);

		void F(double? x, double? y);

		void F(decimal? x, decimal? y);
	}

	private interface IRelationalSignatures : IArithmeticSignatures
	{
		void F(string x, string y);

		void F(char x, char y);

		void F(DateTime x, DateTime y);

		void F(TimeSpan x, TimeSpan y);

		void F(char? x, char? y);

		void F(DateTime? x, DateTime? y);

		void F(TimeSpan? x, TimeSpan? y);
	}

	private interface IEqualitySignatures : IRelationalSignatures, IArithmeticSignatures
	{
		void F(bool x, bool y);

		void F(bool? x, bool? y);

		void F(Guid? x, Guid? y);
	}

	private interface IAddSignatures : IArithmeticSignatures
	{
		void F(DateTime x, TimeSpan y);

		void F(TimeSpan x, TimeSpan y);

		void F(DateTime? x, TimeSpan? y);

		void F(TimeSpan? x, TimeSpan? y);
	}

	private interface ISubtractSignatures : IAddSignatures, IArithmeticSignatures
	{
		void F(DateTime x, DateTime y);

		void F(DateTime? x, DateTime? y);
	}

	private interface INegationSignatures
	{
		void F(int x);

		void F(long x);

		void F(float x);

		void F(double x);

		void F(decimal x);

		void F(int? x);

		void F(long? x);

		void F(float? x);

		void F(double? x);

		void F(decimal? x);
	}

	private interface INotSignatures
	{
		void F(bool x);

		void F(bool? x);
	}

	private sealed class MethodData
	{
		internal MethodBase MethodBase { get; set; }

		internal ParameterInfo[] Parameters { get; set; }

		internal Expression[] Args { get; set; }
	}

	private static readonly NumberFormatInfo numberFormat = new NumberFormatInfo
	{
		NumberDecimalSeparator = "."
	};

	private static readonly Expression trueLiteral = Expression.Constant(true);

	private static readonly Expression falseLiteral = Expression.Constant(false);

	private static readonly Expression nullLiteral = Expression.Constant(null);

	private static Dictionary<string, object> keywords;

	private readonly HashSet<string> locatedIdentifiers;

	private readonly Dictionary<string, object> symbols;

	private IDictionary<string, object> externals;

	private readonly Dictionary<Expression, string> literals;

	private readonly string text;

	private int textPos;

	private readonly int textLen;

	private char ch;

	private Token token;

	private readonly FunctionRegistry functionRegistry;

	private static readonly MethodInfo BooleanAnd = typeof(NullableBooleanHelper).GetMethod("And", new Type[2]
	{
		typeof(bool?),
		typeof(bool?)
	});

	private static readonly MethodInfo BooleanOr = typeof(NullableBooleanHelper).GetMethod("Or", new Type[2]
	{
		typeof(bool?),
		typeof(bool?)
	});

	private static readonly MethodInfo BooleanNot = typeof(NullableBooleanHelper).GetMethod("Not", new Type[1] { typeof(bool?) });

	private static readonly MethodInfo stringConcatMethod = typeof(string).GetMethod("Concat", new Type[2]
	{
		typeof(object),
		typeof(object)
	});

	internal static bool IsNullLiteral(Expression expression)
	{
		return expression == nullLiteral;
	}

	internal List<string> GetLocatedIdentifiers()
	{
		return locatedIdentifiers.ToList();
	}

	public ExpressionParser(bool locateIdentifiers, ParameterExpression[] parameters, string expression, FunctionRegistry functionRegistry, object[] values)
		: this(parameters, expression, functionRegistry, values)
	{
		if (locateIdentifiers)
		{
			locatedIdentifiers = new HashSet<string>();
		}
	}

	public ExpressionParser(ParameterExpression[] parameters, string expression, FunctionRegistry functionRegistry, object[] values)
	{
		this.functionRegistry = functionRegistry;
		if (expression == null)
		{
			throw new ArgumentNullException("expression");
		}
		if (keywords == null)
		{
			keywords = CreateKeywords();
		}
		symbols = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
		literals = new Dictionary<Expression, string>();
		if (parameters != null)
		{
			ProcessParameters(parameters);
		}
		if (values != null)
		{
			ProcessValues(values);
		}
		text = expression;
		textLen = text.Length;
		SetTextPos(0);
		NextToken();
	}

	private void ProcessParameters(ParameterExpression[] parameters)
	{
		foreach (ParameterExpression parameterExpression in parameters)
		{
			if (!string.IsNullOrEmpty(parameterExpression.Name))
			{
				AddSymbol(parameterExpression.Name, parameterExpression);
			}
		}
	}

	private void ProcessValues(object[] values)
	{
		for (int i = 0; i < values.Length; i++)
		{
			object obj = values[i];
			IDictionary<string, object> dictionary = obj as IDictionary<string, object>;
			if (i == values.Length - 1 && dictionary != null)
			{
				externals = dictionary;
			}
			else
			{
				AddSymbol("@" + i.ToString(CultureInfo.InvariantCulture), obj);
			}
		}
	}

	private void AddSymbol(string name, object value)
	{
		if (symbols.ContainsKey(name))
		{
			throw ParseError("The identifier '{0}' was defined more than once", name);
		}
		symbols.Add(name, value);
	}

	internal Expression Parse(Type resultType)
	{
		int pos = token.Pos;
		Expression expression = ParseExpression();
		if (resultType != null && (expression = PromoteExpression(expression, resultType, exact: true)) == null)
		{
			throw ParseError(pos, "Expression of type '{0}' expected", GetTypeName(resultType));
		}
		ValidateToken(TokenId.End, "Syntax error");
		return expression;
	}

	private Expression ParseExpression()
	{
		int pos = token.Pos;
		Expression expression = ParseLogicalOr();
		if (token.Id == TokenId.Question)
		{
			NextToken();
			Expression expr = ParseExpression();
			ValidateToken(TokenId.Colon, "':' expected");
			NextToken();
			Expression expr2 = ParseExpression();
			expression = GenerateConditional(expression, expr, expr2, pos);
		}
		return expression;
	}

	private Expression ParseLogicalOr()
	{
		Expression left = ParseLogicalAnd();
		while (this.token.Id == TokenId.DoubleBar || TokenIdentifierIs("or"))
		{
			Token token = this.token;
			NextToken();
			Expression right = ParseLogicalAnd();
			CheckAndPromoteOperands(typeof(ILogicalSignatures), token.Text, ref left, ref right, token.Pos);
			left = ((!(left.Type == typeof(bool)) || !(right.Type == typeof(bool))) ? ((Expression)Expression.Call(BooleanOr, new Expression[2] { left, right })) : ((Expression)Expression.OrElse(left, right)));
		}
		return left;
	}

	private Expression ParseLogicalAnd()
	{
		Expression left = ParseComparison();
		while (this.token.Id == TokenId.DoubleAmphersand || TokenIdentifierIs("and"))
		{
			Token token = this.token;
			NextToken();
			Expression right = ParseComparison();
			CheckAndPromoteOperands(typeof(ILogicalSignatures), token.Text, ref left, ref right, token.Pos);
			left = ((!(left.Type == typeof(bool)) || !(right.Type == typeof(bool))) ? ((Expression)Expression.Call(BooleanAnd, new Expression[2] { left, right })) : ((Expression)Expression.AndAlso(left, right)));
		}
		return left;
	}

	private Expression ParseComparison()
	{
		Expression left = ParseAdditive();
		while (token.Id == TokenId.Equal || token.Id == TokenId.DoubleEqual || token.Id == TokenId.ExclamationEqual || token.Id == TokenId.LessGreater || token.Id == TokenId.GreaterThan || token.Id == TokenId.GreaterThanEqual || token.Id == TokenId.LessThan || token.Id == TokenId.LessThanEqual)
		{
			Token op = token;
			NextToken();
			Expression right = ParseAdditive();
			bool flag = op.Id == TokenId.Equal || op.Id == TokenId.DoubleEqual || op.Id == TokenId.ExclamationEqual || op.Id == TokenId.LessGreater;
			if (flag && !left.Type.IsValueType && !right.Type.IsValueType)
			{
				if (left.Type != right.Type)
				{
					if (left.Type.IsAssignableFrom(right.Type))
					{
						right = Expression.Convert(right, left.Type);
					}
					else
					{
						if (!right.Type.IsAssignableFrom(left.Type))
						{
							throw IncompatibleOperandsError(op.Text, left, right, op.Pos);
						}
						left = Expression.Convert(left, right.Type);
					}
				}
			}
			else if (IsEnumType(left.Type) || IsEnumType(right.Type))
			{
				if (left.Type != right.Type)
				{
					Expression expression;
					if ((expression = PromoteExpression(right, left.Type, exact: true)) != null)
					{
						right = expression;
					}
					else
					{
						if ((expression = PromoteExpression(left, right.Type, exact: true)) == null)
						{
							throw IncompatibleOperandsError(op.Text, left, right, op.Pos);
						}
						left = expression;
					}
				}
			}
			else
			{
				CheckAndPromoteOperands(flag ? typeof(IEqualitySignatures) : typeof(IRelationalSignatures), op.Text, ref left, ref right, op.Pos);
			}
			left = GenerateComparisonExpression(op, left, right);
		}
		return left;
	}

	private static Expression GenerateComparisonExpression(Token op, Expression left, Expression right)
	{
		switch (op.Id)
		{
		case TokenId.Equal:
		case TokenId.DoubleEqual:
			left = GenerateEqual(left, right);
			break;
		case TokenId.ExclamationEqual:
		case TokenId.LessGreater:
			left = GenerateNotEqual(left, right);
			break;
		case TokenId.GreaterThan:
			left = GenerateGreaterThan(left, right);
			break;
		case TokenId.GreaterThanEqual:
			left = GenerateGreaterThanEqual(left, right);
			break;
		case TokenId.LessThan:
			left = GenerateLessThan(left, right);
			break;
		case TokenId.LessThanEqual:
			left = GenerateLessThanEqual(left, right);
			break;
		}
		return left;
	}

	private Expression ParseAdditive()
	{
		Expression left = ParseMultiplicative();
		while (this.token.Id == TokenId.Plus || this.token.Id == TokenId.Minus || this.token.Id == TokenId.Amphersand)
		{
			Token token = this.token;
			NextToken();
			Expression right = ParseMultiplicative();
			switch (token.Id)
			{
			case TokenId.Plus:
				if (!(left.Type == typeof(string)) && !(right.Type == typeof(string)))
				{
					CheckAndPromoteOperands(typeof(IAddSignatures), token.Text, ref left, ref right, token.Pos);
					left = GenerateAdd(left, right);
					continue;
				}
				break;
			case TokenId.Minus:
				CheckAndPromoteOperands(typeof(ISubtractSignatures), token.Text, ref left, ref right, token.Pos);
				left = GenerateSubtract(left, right);
				continue;
			case TokenId.Amphersand:
				break;
			default:
				continue;
			}
			left = GenerateStringConcat(left, right);
		}
		return left;
	}

	private Expression ParseMultiplicative()
	{
		Expression left = ParseUnary();
		while (this.token.Id == TokenId.Asterisk || this.token.Id == TokenId.Slash || this.token.Id == TokenId.Percent || TokenIdentifierIs("mod"))
		{
			Token token = this.token;
			NextToken();
			Expression right = ParseUnary();
			CheckAndPromoteOperands(typeof(IArithmeticSignatures), token.Text, ref left, ref right, token.Pos);
			switch (token.Id)
			{
			case TokenId.Asterisk:
				left = Expression.Multiply(left, right);
				break;
			case TokenId.Slash:
				left = Expression.Divide(left, right);
				break;
			case TokenId.Identifier:
			case TokenId.Percent:
				left = Expression.Modulo(left, right);
				break;
			}
		}
		return left;
	}

	private Expression ParseUnary()
	{
		if (this.token.Id == TokenId.Minus || this.token.Id == TokenId.Exclamation || TokenIdentifierIs("not"))
		{
			Token token = this.token;
			NextToken();
			if (token.Id == TokenId.Minus && (this.token.Id == TokenId.IntegerLiteral || this.token.Id == TokenId.RealLiteral))
			{
				this.token.Text = "-" + this.token.Text;
				this.token.Pos = token.Pos;
				return ParsePrimary();
			}
			Expression expr = ParseUnary();
			if (token.Id == TokenId.Minus)
			{
				CheckAndPromoteOperand(typeof(INegationSignatures), token.Text, ref expr, token.Pos);
				return Expression.Negate(expr);
			}
			CheckAndPromoteOperand(typeof(INotSignatures), token.Text, ref expr, token.Pos);
			if (expr.Type == typeof(bool))
			{
				return Expression.Not(expr);
			}
			return Expression.Call(BooleanNot, new Expression[1] { expr });
		}
		return ParsePrimary();
	}

	internal static Expression GenerateNullTest(Expression expr)
	{
		if (typeof(IField).IsAssignableFrom(expr.Type))
		{
			return Expression.Call(typeof(Fields).GetMethod("IsNull"), expr);
		}
		return Expression.Equal(expr, nullLiteral);
	}

	private Expression ParsePrimary()
	{
		Expression expression = ParsePrimaryStart();
		while (token.Id == TokenId.OpenBracket)
		{
			expression = ParseElementAccess(expression);
		}
		return expression;
	}

	private Expression ParsePrimaryStart()
	{
		return token.Id switch
		{
			TokenId.Identifier => ParseIdentifier(), 
			TokenId.StringLiteral => ParseStringLiteral(), 
			TokenId.IntegerLiteral => ParseIntegerLiteral(), 
			TokenId.RealLiteral => ParseRealLiteral(), 
			TokenId.OpenParen => ParseParenExpression(), 
			_ => throw ParseError("Expression expected"), 
		};
	}

	private Expression ParseElementAccess(Expression expr)
	{
		int pos = token.Pos;
		ValidateToken(TokenId.OpenBracket, "'(' expected");
		NextToken();
		Expression[] array = ParseArguments();
		ValidateToken(TokenId.CloseBracket, "']' or ',' expected");
		NextToken();
		if (expr.Type.IsArray)
		{
			if (expr.Type.GetArrayRank() != 1 || array.Length != 1)
			{
				throw ParseError(pos, "Indexing of multi-dimensional arrays is not supported");
			}
			Expression expression = PromoteExpression(array[0], typeof(int), exact: true);
			if (expression == null)
			{
				throw ParseError(pos, "Array index must be an integer expression");
			}
			return Expression.ArrayIndex(expr, expression);
		}
		MethodBase method;
		return FindIndexer(expr.Type, array, out method) switch
		{
			0 => throw ParseError(pos, "No applicable indexer exists in type '{0}'", GetTypeName(expr.Type)), 
			1 => GenerateIndexerAccess(expr, (MethodInfo)method, array), 
			_ => throw ParseError(pos, "Ambiguous invocation of indexer in type '{0}'", GetTypeName(expr.Type)), 
		};
	}

	private static Expression GenerateIndexerAccess(Expression instance, MethodInfo indexer, Expression[] args)
	{
		Expression expression = Expression.Call(instance, indexer, args);
		Expression expression4;
		if (typeof(IField).IsAssignableFrom(indexer.ReturnType))
		{
			MethodInfo propertyGetterForFieldType = FunctionBinder.GetPropertyGetterForFieldType(indexer.ReturnType);
			Expression expression2 = Expression.Call(expression, propertyGetterForFieldType);
			Expression expression3 = Expression.Condition(Expression.Equal(expression, nullLiteral), Expression.Convert(nullLiteral, expression2.Type), expression2);
			expression4 = expression3;
		}
		else
		{
			expression4 = expression;
		}
		return Expression.Condition(GenerateNullTest(instance), Expression.Convert(nullLiteral, expression4.Type), expression4);
	}

	private int FindIndexer(Type type, Expression[] args, out MethodBase method)
	{
		foreach (Type item in SelfAndBaseTypes(type))
		{
			MemberInfo[] defaultMembers = item.GetDefaultMembers();
			if (defaultMembers.Length != 0)
			{
				IEnumerable<MethodBase> methods = from m in defaultMembers.OfType<PropertyInfo>().Select((Func<PropertyInfo, MethodBase>)((PropertyInfo p) => p.GetGetMethod()))
					where m != null
					select m;
				int num = FindBestMethod(methods, args, out method);
				if (num != 0)
				{
					return num;
				}
			}
		}
		method = null;
		return 0;
	}

	private Expression ParseStringLiteral()
	{
		ValidateToken(TokenId.StringLiteral);
		char c = token.Text[0];
		string text = token.Text.Substring(1, token.Text.Length - 2);
		int startIndex = 0;
		while (true)
		{
			int num = text.IndexOf('\\', startIndex);
			if (num < 0)
			{
				break;
			}
			text = text.Remove(num, 1);
			startIndex = num + 1;
		}
		if (c == '\'')
		{
			if (text.Length != 1)
			{
				throw ParseError("Character literal must contain exactly one character");
			}
			NextToken();
			return CreateLiteral(text[0], text);
		}
		NextToken();
		return CreateLiteral(text, text);
	}

	private Expression ParseIntegerLiteral()
	{
		ValidateToken(TokenId.IntegerLiteral);
		string text = token.Text;
		if (text[0] != '-')
		{
			if (!ulong.TryParse(text, NumberStyles.Number, numberFormat, out var result))
			{
				throw ParseError("Invalid integer literal '{0}'", text);
			}
			NextToken();
			if (result <= int.MaxValue)
			{
				return CreateLiteral((int)result, text);
			}
			if (result <= uint.MaxValue)
			{
				return CreateLiteral((uint)result, text);
			}
			if (result <= long.MaxValue)
			{
				return CreateLiteral((long)result, text);
			}
			return CreateLiteral(result, text);
		}
		if (!long.TryParse(text, NumberStyles.Number, numberFormat, out var result2))
		{
			throw ParseError("Invalid integer literal '{0}'", text);
		}
		NextToken();
		if (result2 >= int.MinValue && result2 <= int.MaxValue)
		{
			return CreateLiteral((int)result2, text);
		}
		return CreateLiteral(result2, text);
	}

	private Expression ParseRealLiteral()
	{
		ValidateToken(TokenId.RealLiteral);
		string text = token.Text;
		object obj = null;
		char c = text[text.Length - 1];
		double result2;
		if (c == 'F' || c == 'f')
		{
			if (float.TryParse(text.Substring(0, text.Length - 1), NumberStyles.Number, numberFormat, out var result))
			{
				obj = result;
			}
		}
		else if (double.TryParse(text, NumberStyles.Number, numberFormat, out result2))
		{
			obj = result2;
		}
		if (obj == null)
		{
			throw ParseError("Invalid real literal '{0}'", text);
		}
		NextToken();
		return CreateLiteral(obj, text);
	}

	private Expression CreateLiteral(object value, string literalText)
	{
		ConstantExpression constantExpression = Expression.Constant(value);
		literals.Add(constantExpression, literalText);
		return constantExpression;
	}

	private Expression ParseParenExpression()
	{
		ValidateToken(TokenId.OpenParen, "'(' expected");
		NextToken();
		Expression result = ParseExpression();
		ValidateToken(TokenId.CloseParen, "')' or operator expected");
		NextToken();
		return result;
	}

	private static bool TokenIdIsIdentifierPart(TokenId id)
	{
		switch (id)
		{
		case TokenId.Identifier:
		case TokenId.StringLiteral:
		case TokenId.Dot:
		case TokenId.Colon:
			return true;
		default:
			return false;
		}
	}

	private Expression ParseIdentifier()
	{
		int num = 1;
		bool flag = false;
		ValidateToken(TokenId.Identifier);
		if (token.Text[0] == '[')
		{
			token.Text = token.Text.Substring(1, token.Text.Length - 2);
			flag = true;
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag2 = true;
		while (flag2)
		{
			stringBuilder.Append(token.Text);
			if (token.Id == TokenId.Dot)
			{
				num++;
				NextToken();
				continue;
			}
			string text = stringBuilder.ToString();
			if (keywords.TryGetValue(text, out var value))
			{
				NextToken();
				return (Expression)value;
			}
			Type type = functionRegistry.GetType(text);
			if (type != null)
			{
				return ParseTypeAccess(type);
			}
			if (symbols.TryGetValue(text, out value) || (externals != null && externals.TryGetValue(text, out value)))
			{
				if (locatedIdentifiers != null && !string.IsNullOrEmpty(text))
				{
					locatedIdentifiers.Add(text);
				}
				Expression expression = value as Expression;
				if (expression == null)
				{
					expression = Expression.Constant(value);
				}
				else if (expression is LambdaExpression lambda)
				{
					return ParseLambdaInvocation(lambda);
				}
				NextToken();
				return expression;
			}
			NextToken();
			if (token.Id == TokenId.OpenParen)
			{
				Expression expression2 = ParseFunctionCall(text);
				if (expression2 != null)
				{
					return expression2;
				}
				throw ParseError("Unknown identifier '{0}'", text);
			}
			if (!flag)
			{
				if (num == 1 && token.Id != TokenId.Dot)
				{
					ConstantInfo constant = functionRegistry.GetConstant(text);
					if (constant != null)
					{
						return constant.Value;
					}
				}
				if (num == 2 && token.Id != TokenId.Dot)
				{
					string[] array = text.Split('.');
					ConstantInfo constant2 = functionRegistry.GetConstant(array[0], array[1]);
					if (constant2 != null)
					{
						return constant2.Value;
					}
				}
				if (TokenIdIsIdentifierPart(token.Id))
				{
					continue;
				}
			}
			flag2 = false;
		}
		throw ParseError("Unknown identifier '{0}'", stringBuilder.ToString());
	}

	private static string CreateFuncNameWithArgs(string funcName, Expression[] args)
	{
		StringBuilder stringBuilder = new StringBuilder(funcName);
		stringBuilder.Append('(');
		int num = 0;
		foreach (Expression expression in args)
		{
			if (num > 0)
			{
				stringBuilder.Append(',').Append(' ');
			}
			num++;
			stringBuilder.Append(GetNonNullableType(expression.Type).Name);
		}
		stringBuilder.Append(')');
		return stringBuilder.ToString();
	}

	private Expression ParseFunctionCall(string funcName)
	{
		int pos = token.Pos;
		Expression[] args = ParseArgumentList();
		List<FunctionInfo> list = functionRegistry.GetFunctionsByName(funcName).ToList();
		FunctionInfo functionInfo;
		switch (FindBestMethod(list, args, out functionInfo))
		{
		case 0:
			if (list.Count == 0)
			{
				throw ParseError(pos, "Method '{0}' is unknown", funcName, null);
			}
			throw ParseError(pos, "No applicable method '{0}' exists", CreateFuncNameWithArgs(funcName, args), null);
		case 1:
		{
			MethodInfo methodInfo = functionInfo.MethodInfo;
			if (methodInfo == null)
			{
				throw ParseError(pos, "Method '{0}' in type '{1}' does not return a value", funcName);
			}
			if (methodInfo.ReturnType == typeof(void))
			{
				throw ParseError(pos, "Method '{0}' in type '{1}' does not return a value", funcName, GetTypeName(methodInfo.DeclaringType));
			}
			if (functionInfo.HasStateVariable || functionInfo.HasEvaluatorContextVariable)
			{
				args = DoContextualCall(functionInfo, args);
			}
			return functionInfo.CreateCallExpression(args, externals);
		}
		default:
			throw ParseError(pos, "Ambiguous invocation of method '{0}' in type '{1}'", funcName, null);
		}
	}

	private Expression GetGetContextExpression(Expression guid, Expression type)
	{
		MethodInfo method = typeof(ExpressionContext).GetMethod("GetFunctionContext", new Type[2]
		{
			typeof(Guid),
			typeof(Type)
		});
		return Expression.Call((Expression)externals["Closure/Context"], method, guid, type);
	}

	private Expression GetGetEvaluatorExpressionContextExpression()
	{
		PropertyInfo property = typeof(ExpressionContext).GetProperty("EvaluatorExpressionContext");
		return Expression.Property((Expression)externals["Closure/Context"], property.GetGetMethod());
	}

	private Expression[] DoContextualCall(FunctionInfo functionInfo, Expression[] args)
	{
		UnaryExpression unaryExpression = null;
		Expression expression = null;
		if (functionInfo.HasStateVariable)
		{
			ConstantExpression guid = Expression.Constant(default(Guid));
			ConstantExpression type = Expression.Constant(functionInfo.StateVariable.ParameterInfo.ParameterType);
			Expression getContextExpression = GetGetContextExpression(guid, type);
			unaryExpression = Expression.Convert(getContextExpression, functionInfo.StateVariable.ParameterInfo.ParameterType);
		}
		if (functionInfo.HasEvaluatorContextVariable)
		{
			expression = GetGetEvaluatorExpressionContextExpression();
		}
		Expression[] array = new Expression[args.Length + (functionInfo.HasStateVariable ? 1 : 0) + (functionInfo.HasEvaluatorContextVariable ? 1 : 0)];
		ExtendedParameterInfo[] array2 = functionInfo.ExtendedParameterInfo.ToArray();
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			if (array2[i].IsStateVariable)
			{
				array[i] = unaryExpression;
				continue;
			}
			if (array2[i].IsEvaluatorContextVariable)
			{
				array[i] = expression;
				continue;
			}
			array[i] = args[num];
			num++;
		}
		return array;
	}

	private Expression GenerateConditional(Expression test, Expression expr1, Expression expr2, int errorPos)
	{
		if (test.Type != typeof(bool) && test.Type != typeof(bool?))
		{
			throw ParseError(errorPos, "The first expression must be of type 'Boolean'");
		}
		if (expr1.Type != expr2.Type)
		{
			Expression expression = ((expr2 != nullLiteral) ? PromoteExpression(expr1, expr2.Type, exact: true) : null);
			Expression expression2 = ((expr1 != nullLiteral) ? PromoteExpression(expr2, expr1.Type, exact: true) : null);
			if (expression != null && expression2 == null)
			{
				expr1 = expression;
			}
			else
			{
				if (expression2 == null || expression != null)
				{
					string text = ((expr1 != nullLiteral) ? expr1.Type.Name : "null");
					string text2 = ((expr2 != nullLiteral) ? expr2.Type.Name : "null");
					if (expression != null)
					{
						throw ParseError(errorPos, "Both of the types '{0}' and '{1}' convert to the other", text, text2);
					}
					throw ParseError(errorPos, "Neither of the types '{0}' and '{1}' converts to the other", text, text2);
				}
				expr2 = expression2;
			}
		}
		IEnumerable<FunctionInfo> functionsByName = functionRegistry.GetFunctionsByName("IfThenElse");
		Expression[] args = new Expression[3] { test, expr1, expr2 };
		FunctionInfo functionInfo;
		if (functionsByName.Count() > 1)
		{
			FindBestMethod(functionsByName, args, out functionInfo);
		}
		else
		{
			functionInfo = functionsByName.First();
		}
		return functionInfo.CreateCallExpression(args, externals);
	}

	private Expression ParseLambdaInvocation(LambdaExpression lambda)
	{
		int pos = token.Pos;
		NextToken();
		Expression[] array = ParseArgumentList();
		if (FindMethodInType(lambda.Type, "Invoke", staticAccess: false, array, out var _) != 1)
		{
			throw ParseError(pos, "Argument list incompatible with lambda expression");
		}
		return Expression.Invoke(lambda, array);
	}

	private Expression ParseTypeAccess(Type type)
	{
		int pos = token.Pos;
		NextToken();
		if (token.Id == TokenId.Question)
		{
			if (!type.IsValueType || IsNullableType(type))
			{
				throw ParseError(pos, "Type '{0}' has no nullable form", GetTypeName(type));
			}
			type = typeof(Nullable<>).MakeGenericType(type);
			NextToken();
		}
		ValidateToken(TokenId.Dot, "'.' or '(' expected");
		NextToken();
		return ParseMemberAccess(type);
	}

	private Expression ParseMemberAccess(Type type)
	{
		int pos = token.Pos;
		string identifier = GetIdentifier();
		NextToken();
		if (token.Id == TokenId.OpenParen)
		{
			Expression[] args = ParseArgumentList();
			FunctionInfo functionInfo;
			switch (FindMethod(type, identifier, args, out functionInfo))
			{
			case 0:
				if (functionRegistry.GetFunctionsByName(type, identifier).Any())
				{
					throw ParseError(pos, "No applicable method '{0}' exists", CreateFuncNameWithArgs(identifier, args), GetTypeName(type));
				}
				throw ParseError(pos, "Method '{0}' is unknown", identifier, GetTypeName(type));
			case 1:
			{
				MethodInfo methodInfo = functionInfo.MethodInfo;
				if (methodInfo.ReturnType == typeof(void))
				{
					throw ParseError(pos, "Method '{0}' in type '{1}' does not return a value", identifier, GetTypeName(methodInfo.DeclaringType));
				}
				if (functionInfo.HasStateVariable || functionInfo.HasEvaluatorContextVariable)
				{
					args = DoContextualCall(functionInfo, args);
				}
				return functionInfo.CreateCallExpression(args, externals);
			}
			default:
				throw ParseError(pos, "Ambiguous invocation of method '{0}' in type '{1}'", identifier, GetTypeName(type));
			}
		}
		MemberInfo memberInfo = FindPropertyOrField(type, identifier, staticAccess: true);
		if (memberInfo == null)
		{
			throw ParseError(pos, "No property or field '{0}' exists in type '{1}'", identifier, GetTypeName(type));
		}
		PropertyInfo propertyInfo = memberInfo as PropertyInfo;
		if (!(propertyInfo != null))
		{
			return Expression.Field(null, (FieldInfo)memberInfo);
		}
		return Expression.Property(null, propertyInfo);
	}

	private Expression[] ParseArgumentList()
	{
		ValidateToken(TokenId.OpenParen, "'(' expected");
		NextToken();
		Expression[] result = ((token.Id != TokenId.CloseParen) ? ParseArguments() : new Expression[0]);
		ValidateToken(TokenId.CloseParen, "')' or ',' expected");
		NextToken();
		return result;
	}

	private Expression[] ParseArguments()
	{
		List<Expression> list = new List<Expression>();
		while (true)
		{
			list.Add(ParseExpression());
			if (token.Id != TokenId.Comma)
			{
				break;
			}
			NextToken();
		}
		return list.ToArray();
	}

	internal static bool IsNullableType(Type type)
	{
		if (type.IsGenericType)
		{
			return type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}
		return false;
	}

	internal static Type GetNonNullableType(Type type)
	{
		if (!IsNullableType(type))
		{
			return type;
		}
		return type.GetGenericArguments()[0];
	}

	internal static string GetTypeName(Type type)
	{
		Type nonNullableType = GetNonNullableType(type);
		string text = nonNullableType.Name;
		if (type != nonNullableType)
		{
			text += '?';
		}
		return text;
	}

	private static bool IsSignedIntegralType(Type type)
	{
		return GetNumericTypeKind(type) == 2;
	}

	private static bool IsUnsignedIntegralType(Type type)
	{
		return GetNumericTypeKind(type) == 3;
	}

	private static int GetNumericTypeKind(Type type)
	{
		type = GetNonNullableType(type);
		if (type.IsEnum)
		{
			return 0;
		}
		switch (Type.GetTypeCode(type))
		{
		case TypeCode.Char:
		case TypeCode.Single:
		case TypeCode.Double:
		case TypeCode.Decimal:
			return 1;
		case TypeCode.SByte:
		case TypeCode.Int16:
		case TypeCode.Int32:
		case TypeCode.Int64:
			return 2;
		case TypeCode.Byte:
		case TypeCode.UInt16:
		case TypeCode.UInt32:
		case TypeCode.UInt64:
			return 3;
		default:
			return 0;
		}
	}

	private static bool IsEnumType(Type type)
	{
		return GetNonNullableType(type).IsEnum;
	}

	private void CheckAndPromoteOperand(Type signatures, string operandName, ref Expression expr, int errorPos)
	{
		Expression[] array = new Expression[1] { expr };
		if (FindMethodInType(signatures, "F", staticAccess: false, array, out var _) != 1)
		{
			throw ParseError(errorPos, "Operator '{0}' incompatible with operand type '{1}'", operandName, GetTypeName(array[0].Type));
		}
		expr = array[0];
	}

	private void CheckAndPromoteOperands(Type signatures, string operandName, ref Expression left, ref Expression right, int errorPos)
	{
		Expression[] array = new Expression[2] { left, right };
		if (FindMethodInType(signatures, "F", staticAccess: false, array, out var _) != 1)
		{
			throw IncompatibleOperandsError(operandName, left, right, errorPos);
		}
		left = array[0];
		right = array[1];
	}

	private static Exception IncompatibleOperandsError(string operandName, Expression left, Expression right, int pos)
	{
		return ParseError(pos, "Operator '{0}' incompatible with operand types '{1}' and '{2}'", operandName, GetTypeName(left.Type), GetTypeName(right.Type));
	}

	private static MemberInfo FindPropertyOrField(Type type, string memberName, bool staticAccess)
	{
		BindingFlags bindingAttr = (BindingFlags)(0x12 | (staticAccess ? 8 : 4));
		foreach (Type item in SelfAndBaseTypes(type))
		{
			MemberInfo[] array = item.FindMembers(MemberTypes.Field | MemberTypes.Property, bindingAttr, Type.FilterNameIgnoreCase, memberName);
			if (array.Length != 0)
			{
				return array[0];
			}
		}
		return null;
	}

	private int FindMethod(Type type, string methodName, Expression[] args, out FunctionInfo functionInfo)
	{
		int num = FindBestMethod(functionRegistry.GetFunctionsByName(type, methodName), args, out functionInfo);
		if (num != 0)
		{
			return num;
		}
		functionInfo = null;
		return 0;
	}

	private int FindMethodInType(Type type, string methodName, bool staticAccess, Expression[] args, out MethodBase method)
	{
		BindingFlags bindingAttr = (BindingFlags)(0x12 | (staticAccess ? 8 : 4));
		foreach (Type item in SelfAndBaseTypes(type))
		{
			MemberInfo[] source = item.FindMembers(MemberTypes.Method, bindingAttr, Type.FilterNameIgnoreCase, methodName);
			int num = FindBestMethod(source.Cast<MethodBase>(), args, out method);
			if (num != 0)
			{
				return num;
			}
		}
		method = null;
		return 0;
	}

	private static IEnumerable<Type> SelfAndBaseTypes(Type type)
	{
		if (type.IsInterface)
		{
			List<Type> list = new List<Type>();
			AddInterface(list, type);
			return list;
		}
		return SelfAndBaseClasses(type);
	}

	private static IEnumerable<Type> SelfAndBaseClasses(Type type)
	{
		while (type != null)
		{
			yield return type;
			type = type.BaseType;
		}
	}

	private static void AddInterface(List<Type> types, Type type)
	{
		if (!types.Contains(type))
		{
			types.Add(type);
			Type[] interfaces = type.GetInterfaces();
			foreach (Type type2 in interfaces)
			{
				AddInterface(types, type2);
			}
		}
	}

	private int FindBestMethod(IEnumerable<FunctionInfo> methods, Expression[] args, out FunctionInfo functionInfo)
	{
		FunctionInfo[] array = methods.Where((FunctionInfo f) => f.IsApplicable(args, PromoteExpression)).ToArray();
		if (array.Length > 1)
		{
			FunctionInfo[] applicable1 = array;
			array = array.Where((FunctionInfo m) => applicable1.All((FunctionInfo n) => m == n || IsBetterThan(args, m, n))).ToArray();
		}
		if (array.Length == 1)
		{
			FunctionInfo functionInfo2 = array[0];
			Type[] array2 = null;
			if (functionInfo2.MethodInfo.IsGenericMethod)
			{
				array2 = functionInfo2.GetTypeParameters(args.Select((Expression a) => a.Type).ToArray());
			}
			for (int num = 0; num < args.Length; num++)
			{
				Type type = functionInfo2.ParametersWithoutStateVariable[num].ParameterType;
				if (functionInfo2.MethodInfo.IsGenericMethod && type.IsGenericType)
				{
					Type[] array3 = new Type[type.GetGenericArguments().Length];
					for (int num2 = 0; num2 < array3.Length; num2++)
					{
						array3[num2] = type.GetGenericArguments()[num2];
						if (functionInfo2.ParametersWithoutStateVariable[num].ParameterType.GetGenericArguments()[num2].IsGenericParameter)
						{
							array3[num2] = array2[functionInfo2.ParametersWithoutStateVariable[num].ParameterType.GetGenericArguments()[num2].GenericParameterPosition];
						}
					}
					type = type.GetGenericTypeDefinition().MakeGenericType(array3);
				}
				else if (functionInfo2.MethodInfo.IsGenericMethod && type.IsGenericParameter)
				{
					type = array2[functionInfo2.ParametersWithoutStateVariable[num].ParameterType.GenericParameterPosition];
				}
				Expression expression = PromoteExpression(args[num], type, exact: false);
				args[num] = expression;
			}
			functionInfo = functionInfo2;
		}
		else
		{
			functionInfo = null;
		}
		return array.Length;
	}

	private int FindBestMethod(IEnumerable<MethodBase> methods, Expression[] args, out MethodBase method)
	{
		MethodData[] array = (from m in methods
			select new MethodData
			{
				MethodBase = m,
				Parameters = m.GetParameters()
			} into m
			where IsApplicable(m, args)
			select m).ToArray();
		if (array.Length > 1)
		{
			MethodData[] applicable1 = array;
			array = array.Where((MethodData m) => applicable1.All((MethodData n) => m == n || IsBetterThan(args, m, n))).ToArray();
		}
		if (array.Length == 1)
		{
			MethodData methodData = array[0];
			for (int num = 0; num < args.Length; num++)
			{
				args[num] = methodData.Args[num];
			}
			method = methodData.MethodBase;
		}
		else
		{
			method = null;
		}
		return array.Length;
	}

	private bool IsApplicable(MethodData method, Expression[] args)
	{
		if (method.Parameters.Length != args.Length)
		{
			return false;
		}
		Expression[] array = new Expression[args.Length];
		for (int i = 0; i < args.Length; i++)
		{
			ParameterInfo parameterInfo = method.Parameters[i];
			if (parameterInfo.IsOut)
			{
				return false;
			}
			Expression expression = PromoteExpression(args[i], parameterInfo.ParameterType, exact: false);
			if (expression == null)
			{
				return false;
			}
			array[i] = expression;
		}
		method.Args = array;
		return true;
	}

	private Expression PromoteExpression(Expression expr, Type type, bool exact)
	{
		if (expr.Type == type)
		{
			return expr;
		}
		if (expr is ConstantExpression constantExpression)
		{
			string value;
			if (constantExpression == nullLiteral)
			{
				if (!type.IsValueType || IsNullableType(type))
				{
					return Expression.Constant(null, type);
				}
			}
			else if (literals.TryGetValue(constantExpression, out value))
			{
				Type nonNullableType = GetNonNullableType(type);
				object obj = null;
				switch (Type.GetTypeCode(constantExpression.Type))
				{
				case TypeCode.Int32:
				case TypeCode.UInt32:
				case TypeCode.Int64:
				case TypeCode.UInt64:
					obj = ParseNumber(value, nonNullableType);
					break;
				case TypeCode.Double:
					if (nonNullableType == typeof(decimal))
					{
						obj = ParseNumber(value, nonNullableType);
					}
					break;
				case TypeCode.String:
					obj = ParseEnum(value, nonNullableType);
					break;
				}
				if (obj != null)
				{
					return Expression.Constant(obj, type);
				}
			}
		}
		if (IsCompatibleWith(expr.Type, type))
		{
			if (type.IsValueType || exact)
			{
				return Expression.Convert(expr, type);
			}
			return expr;
		}
		return null;
	}

	private static object ParseNumber(string text, Type type)
	{
		switch (Type.GetTypeCode(GetNonNullableType(type)))
		{
		case TypeCode.SByte:
		{
			if (sbyte.TryParse(text, NumberStyles.Number, numberFormat, out var result6))
			{
				return result6;
			}
			break;
		}
		case TypeCode.Byte:
		{
			if (byte.TryParse(text, NumberStyles.Number, numberFormat, out var result10))
			{
				return result10;
			}
			break;
		}
		case TypeCode.Int16:
		{
			if (short.TryParse(text, NumberStyles.Number, numberFormat, out var result2))
			{
				return result2;
			}
			break;
		}
		case TypeCode.UInt16:
		{
			if (ushort.TryParse(text, NumberStyles.Number, numberFormat, out var result8))
			{
				return result8;
			}
			break;
		}
		case TypeCode.Int32:
		{
			if (int.TryParse(text, NumberStyles.Number, numberFormat, out var result4))
			{
				return result4;
			}
			break;
		}
		case TypeCode.UInt32:
		{
			if (uint.TryParse(text, NumberStyles.Number, numberFormat, out var result11))
			{
				return result11;
			}
			break;
		}
		case TypeCode.Int64:
		{
			if (long.TryParse(text, NumberStyles.Number, numberFormat, out var result9))
			{
				return result9;
			}
			break;
		}
		case TypeCode.UInt64:
		{
			if (ulong.TryParse(text, NumberStyles.Number, numberFormat, out var result7))
			{
				return result7;
			}
			break;
		}
		case TypeCode.Single:
		{
			if (float.TryParse(text, NumberStyles.Number, numberFormat, out var result5))
			{
				return result5;
			}
			break;
		}
		case TypeCode.Double:
		{
			if (double.TryParse(text, NumberStyles.Number, numberFormat, out var result3))
			{
				return result3;
			}
			break;
		}
		case TypeCode.Decimal:
		{
			if (decimal.TryParse(text, NumberStyles.Number, numberFormat, out var result))
			{
				return result;
			}
			break;
		}
		}
		return null;
	}

	private static object ParseEnum(string name, Type type)
	{
		if (type.IsEnum)
		{
			MemberInfo[] array = type.FindMembers(MemberTypes.Field, BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public, Type.FilterNameIgnoreCase, name);
			if (array.Length != 0)
			{
				return ((FieldInfo)array[0]).GetValue(null);
			}
		}
		return null;
	}

	internal static bool IsCompatibleWith(Type source, Type target)
	{
		if (source == target)
		{
			return true;
		}
		if (!target.IsValueType)
		{
			return target.IsAssignableFrom(source);
		}
		Type nonNullableType = GetNonNullableType(source);
		Type nonNullableType2 = GetNonNullableType(target);
		if (nonNullableType != source && nonNullableType2 == target)
		{
			return false;
		}
		TypeCode typeCode = GetTypeCode(nonNullableType);
		TypeCode typeCode2 = GetTypeCode(nonNullableType2);
		switch (typeCode)
		{
		case TypeCode.SByte:
			if (IsSByteCompatible(typeCode2))
			{
				return true;
			}
			break;
		case TypeCode.Byte:
			if (IsByteCompatible(typeCode2))
			{
				return true;
			}
			break;
		case TypeCode.Int16:
			if (IsInt16Compatible(typeCode2))
			{
				return true;
			}
			break;
		case TypeCode.UInt16:
			if (IsUInt16Compatible(typeCode2))
			{
				return true;
			}
			break;
		case TypeCode.Int32:
			if (IsInt32Compatible(typeCode2))
			{
				return true;
			}
			break;
		case TypeCode.UInt32:
			if (IsUInt32Compatible(typeCode2))
			{
				return true;
			}
			break;
		case TypeCode.Int64:
			if (IsInt64Compatible(typeCode2))
			{
				return true;
			}
			break;
		case TypeCode.UInt64:
			if (IsUInt64Compatible(typeCode2))
			{
				return true;
			}
			break;
		case TypeCode.Single:
			if (IsSingleCompatible(typeCode2))
			{
				return true;
			}
			break;
		case TypeCode.Double:
			if (IsDoubleCompatible(typeCode2))
			{
				return true;
			}
			break;
		default:
			if (nonNullableType == nonNullableType2)
			{
				return true;
			}
			break;
		}
		return false;
	}

	private static TypeCode GetTypeCode(Type t)
	{
		if (!t.IsEnum)
		{
			return Type.GetTypeCode(t);
		}
		return TypeCode.Object;
	}

	private static bool IsSingleCompatible(TypeCode tc)
	{
		switch (tc)
		{
		case TypeCode.Single:
		case TypeCode.Double:
		case TypeCode.Decimal:
			return true;
		default:
			return false;
		}
	}

	private static bool IsDoubleCompatible(TypeCode tc)
	{
		switch (tc)
		{
		case TypeCode.Double:
		case TypeCode.Decimal:
			return true;
		default:
			return false;
		}
	}

	private static bool IsUInt64Compatible(TypeCode tc)
	{
		switch (tc)
		{
		case TypeCode.UInt64:
		case TypeCode.Single:
		case TypeCode.Double:
		case TypeCode.Decimal:
			return true;
		default:
			return false;
		}
	}

	private static bool IsInt64Compatible(TypeCode tc)
	{
		switch (tc)
		{
		case TypeCode.Int64:
		case TypeCode.Single:
		case TypeCode.Double:
		case TypeCode.Decimal:
			return true;
		default:
			return false;
		}
	}

	private static bool IsUInt32Compatible(TypeCode tc)
	{
		switch (tc)
		{
		case TypeCode.UInt32:
		case TypeCode.Int64:
		case TypeCode.UInt64:
		case TypeCode.Single:
		case TypeCode.Double:
		case TypeCode.Decimal:
			return true;
		default:
			return false;
		}
	}

	private static bool IsInt32Compatible(TypeCode tc)
	{
		switch (tc)
		{
		case TypeCode.Int32:
		case TypeCode.Int64:
		case TypeCode.Single:
		case TypeCode.Double:
		case TypeCode.Decimal:
			return true;
		default:
			return false;
		}
	}

	private static bool IsUInt16Compatible(TypeCode tc)
	{
		switch (tc)
		{
		case TypeCode.UInt16:
		case TypeCode.Int32:
		case TypeCode.UInt32:
		case TypeCode.Int64:
		case TypeCode.UInt64:
		case TypeCode.Single:
		case TypeCode.Double:
		case TypeCode.Decimal:
			return true;
		default:
			return false;
		}
	}

	private static bool IsInt16Compatible(TypeCode tc)
	{
		switch (tc)
		{
		case TypeCode.Int16:
		case TypeCode.Int32:
		case TypeCode.Int64:
		case TypeCode.Single:
		case TypeCode.Double:
		case TypeCode.Decimal:
			return true;
		default:
			return false;
		}
	}

	private static bool IsByteCompatible(TypeCode tc)
	{
		switch (tc)
		{
		case TypeCode.Byte:
		case TypeCode.Int16:
		case TypeCode.UInt16:
		case TypeCode.Int32:
		case TypeCode.UInt32:
		case TypeCode.Int64:
		case TypeCode.UInt64:
		case TypeCode.Single:
		case TypeCode.Double:
		case TypeCode.Decimal:
			return true;
		default:
			return false;
		}
	}

	private static bool IsSByteCompatible(TypeCode tc)
	{
		switch (tc)
		{
		case TypeCode.SByte:
		case TypeCode.Int16:
		case TypeCode.Int32:
		case TypeCode.Int64:
		case TypeCode.Single:
		case TypeCode.Double:
		case TypeCode.Decimal:
			return true;
		default:
			return false;
		}
	}

	private static bool IsBetterThan(Expression[] args, FunctionInfo f1, FunctionInfo f2)
	{
		bool result = false;
		for (int i = 0; i < args.Length; i++)
		{
			int num = CompareConversions(args[i].Type, f1.ParametersWithoutStateVariable[i].ParameterType, f2.ParametersWithoutStateVariable[i].ParameterType);
			if (num < 0)
			{
				return false;
			}
			if (num > 0)
			{
				result = true;
			}
		}
		return result;
	}

	private static bool IsBetterThan(Expression[] args, MethodData m1, MethodData m2)
	{
		bool result = false;
		for (int i = 0; i < args.Length; i++)
		{
			int num = CompareConversions(args[i].Type, m1.Parameters[i].ParameterType, m2.Parameters[i].ParameterType);
			if (num < 0)
			{
				return false;
			}
			if (num > 0)
			{
				result = true;
			}
		}
		return result;
	}

	private static int CompareConversions(Type s, Type t1, Type t2)
	{
		if (t1 == t2)
		{
			return 0;
		}
		if (s == t1)
		{
			return 1;
		}
		if (s == t2)
		{
			return -1;
		}
		bool flag = IsCompatibleWith(t1, t2);
		bool flag2 = IsCompatibleWith(t2, t1);
		if (flag && !flag2)
		{
			return 1;
		}
		if (flag2 && !flag)
		{
			return -1;
		}
		if (IsSignedIntegralType(t1) && IsUnsignedIntegralType(t2))
		{
			return 1;
		}
		if (IsSignedIntegralType(t2) && IsUnsignedIntegralType(t1))
		{
			return -1;
		}
		return 0;
	}

	private static Expression GetMethodFromNullableBooleanHelper(string methodName, Expression left, Expression right)
	{
		Type[] array = new Type[2] { left.Type, right.Type };
		MethodInfo method = typeof(NullableBooleanHelper).GetMethod(methodName, array);
		if (method == null)
		{
			if (typeof(IComparable).IsAssignableFrom(array[0]))
			{
				method = typeof(NullableBooleanHelper).GetMethod(methodName, new Type[2]
				{
					typeof(IComparable),
					typeof(IComparable)
				});
			}
			else
			{
				if (!typeof(IComparable).IsAssignableFrom(array[0].GetGenericArguments()[0]))
				{
					throw new ParseException($"Cannot generate comparision expression for type {array[0].Name}");
				}
				method = typeof(NullableBooleanHelper).GetMethod(methodName, new Type[2]
				{
					typeof(IComparable),
					typeof(IComparable)
				});
			}
			return Expression.Call(null, method, new Expression[2]
			{
				Expression.Convert(left, typeof(IComparable)),
				Expression.Convert(right, typeof(IComparable))
			});
		}
		return Expression.Call(null, method, new Expression[2] { left, right });
	}

	private static Expression GenerateEqual(Expression left, Expression right)
	{
		if (left.Type.IsGenericType && left.Type.GetGenericTypeDefinition() == typeof(Nullable<>))
		{
			return GetMethodFromNullableBooleanHelper("EQ", left, right);
		}
		return Expression.Equal(left, right);
	}

	private static Expression GenerateNotEqual(Expression left, Expression right)
	{
		if (left.Type.IsGenericType && left.Type.GetGenericTypeDefinition() == typeof(Nullable<>))
		{
			return GetMethodFromNullableBooleanHelper("NEQ", left, right);
		}
		return Expression.NotEqual(left, right);
	}

	private static Expression GenerateGreaterThan(Expression left, Expression right)
	{
		if (left.Type == typeof(string))
		{
			return Expression.GreaterThan(GenerateStaticMethodCall("Compare", left, right), Expression.Constant(0));
		}
		if (left.Type.IsGenericType && left.Type.GetGenericTypeDefinition() == typeof(Nullable<>))
		{
			return GetMethodFromNullableBooleanHelper("GT", left, right);
		}
		return Expression.GreaterThan(left, right);
	}

	private static Expression GenerateGreaterThanEqual(Expression left, Expression right)
	{
		if (left.Type == typeof(string))
		{
			return Expression.GreaterThanOrEqual(GenerateStaticMethodCall("Compare", left, right), Expression.Constant(0));
		}
		if (left.Type.IsGenericType && left.Type.GetGenericTypeDefinition() == typeof(Nullable<>))
		{
			return GetMethodFromNullableBooleanHelper("GTE", left, right);
		}
		return Expression.GreaterThanOrEqual(left, right);
	}

	private static Expression GenerateLessThan(Expression left, Expression right)
	{
		if (left.Type == typeof(string))
		{
			return Expression.LessThan(GenerateStaticMethodCall("Compare", left, right), Expression.Constant(0));
		}
		if (left.Type.IsGenericType && left.Type.GetGenericTypeDefinition() == typeof(Nullable<>))
		{
			return GetMethodFromNullableBooleanHelper("LT", left, right);
		}
		return Expression.LessThan(left, right);
	}

	private static Expression GenerateLessThanEqual(Expression left, Expression right)
	{
		if (left.Type == typeof(string))
		{
			return Expression.LessThanOrEqual(GenerateStaticMethodCall("Compare", left, right), Expression.Constant(0));
		}
		if (left.Type.IsGenericType && left.Type.GetGenericTypeDefinition() == typeof(Nullable<>))
		{
			return GetMethodFromNullableBooleanHelper("LTE", left, right);
		}
		return Expression.LessThanOrEqual(left, right);
	}

	private static Expression GenerateAdd(Expression left, Expression right)
	{
		if (left.Type == typeof(string) && right.Type == typeof(string))
		{
			return GenerateStaticMethodCall("Concat", left, right);
		}
		return Expression.Add(left, right);
	}

	private static Expression GenerateSubtract(Expression left, Expression right)
	{
		return Expression.Subtract(left, right);
	}

	private static Expression GenerateStringConcat(Expression left, Expression right)
	{
		return Expression.Call(null, stringConcatMethod, new UnaryExpression[2]
		{
			Expression.Convert(left, typeof(object)),
			Expression.Convert(right, typeof(object))
		});
	}

	private static MethodInfo GetStaticMethod(string methodName, Expression left, Expression right)
	{
		return left.Type.GetMethod(methodName, new Type[2] { left.Type, right.Type });
	}

	private static Expression GenerateStaticMethodCall(string methodName, Expression left, Expression right)
	{
		return Expression.Call(null, GetStaticMethod(methodName, left, right), new Expression[2] { left, right });
	}

	private void SetTextPos(int pos)
	{
		textPos = pos;
		ch = ((textPos < textLen) ? text[textPos] : '\0');
	}

	private void NextChar()
	{
		if (textPos < textLen)
		{
			textPos++;
		}
		ch = ((textPos < textLen) ? text[textPos] : '\0');
	}

	private bool NextCharEscaped()
	{
		return NextCharEscaped(previousWasEscape: false);
	}

	private bool NextCharEscaped(bool previousWasEscape)
	{
		if (textPos < textLen)
		{
			textPos++;
		}
		if (textPos >= textLen)
		{
			if (previousWasEscape)
			{
				ch = '\\';
				return false;
			}
			ch = '\0';
			return false;
		}
		if (text[textPos] == '\\')
		{
			if (!previousWasEscape)
			{
				return NextCharEscaped(previousWasEscape: true);
			}
			ch = text[textPos];
			return true;
		}
		ch = text[textPos];
		return previousWasEscape;
	}

	private void NextToken()
	{
		while (char.IsWhiteSpace(ch))
		{
			NextChar();
		}
		int num = textPos;
		TokenId id;
		switch (ch)
		{
		case '!':
			id = NextNot();
			break;
		case '%':
			id = GetNextToken(TokenId.Percent);
			break;
		case '&':
			id = NextAmpersAnd();
			break;
		case '(':
			id = GetNextToken(TokenId.OpenParen);
			break;
		case ')':
			id = GetNextToken(TokenId.CloseParen);
			break;
		case '*':
			id = GetNextToken(TokenId.Asterisk);
			break;
		case '+':
			id = GetNextToken(TokenId.Plus);
			break;
		case ',':
			id = GetNextToken(TokenId.Comma);
			break;
		case '-':
			id = GetNextToken(TokenId.Minus);
			break;
		case '.':
			id = GetNextToken(TokenId.Dot);
			break;
		case '/':
			id = GetNextToken(TokenId.Slash);
			break;
		case ':':
			id = GetNextToken(TokenId.Colon);
			break;
		case '<':
			id = NextLessThan();
			break;
		case '=':
			id = NextEqual();
			break;
		case '>':
			id = NextGreaterThan();
			break;
		case '?':
			id = GetNextToken(TokenId.Question);
			break;
		case '[':
			id = GetNextToken(TokenId.OpenBracket);
			break;
		case ']':
			id = GetNextToken(TokenId.CloseBracket);
			break;
		case '|':
			id = NextBar();
			break;
		case '"':
		case '\'':
			id = NextStringLiteral();
			break;
		default:
			if (char.IsLetter(ch) || ch == '@' || ch == '_')
			{
				id = NextIdentifier();
				break;
			}
			if (char.IsDigit(ch))
			{
				id = NextNumber();
				break;
			}
			if (textPos == textLen)
			{
				id = TokenId.End;
				break;
			}
			throw ParseError(textPos, "Syntax error '{0}'", ch);
		}
		token.Id = id;
		token.Text = text.Substring(num, textPos - num);
		token.Pos = num;
	}

	private TokenId NextNumber()
	{
		TokenId result = TokenId.IntegerLiteral;
		do
		{
			NextChar();
		}
		while (char.IsDigit(ch));
		if (ch == '.')
		{
			result = TokenId.RealLiteral;
			NextChar();
			ValidateDigit();
			do
			{
				NextChar();
			}
			while (char.IsDigit(ch));
		}
		if (ch == 'E' || ch == 'e')
		{
			result = TokenId.RealLiteral;
			NextChar();
			if (ch == '+' || ch == '-')
			{
				NextChar();
			}
			ValidateDigit();
			do
			{
				NextChar();
			}
			while (char.IsDigit(ch));
		}
		if (ch == 'F' || ch == 'f')
		{
			NextChar();
		}
		return result;
	}

	private TokenId NextIdentifier()
	{
		do
		{
			NextChar();
		}
		while (char.IsLetterOrDigit(ch) || ch == '_');
		return TokenId.Identifier;
	}

	private TokenId NextStringLiteral()
	{
		char c = ch;
		do
		{
			bool flag = NextCharEscaped();
			while (textPos < textLen && (ch != c || flag))
			{
				flag = NextCharEscaped();
			}
			if (textPos == textLen)
			{
				throw ParseError(textPos, "Unterminated string literal");
			}
			NextChar();
		}
		while (ch == c);
		return TokenId.StringLiteral;
	}

	private TokenId NextBar()
	{
		NextChar();
		if (ch == '|')
		{
			NextChar();
			return TokenId.DoubleBar;
		}
		return TokenId.Bar;
	}

	private TokenId NextGreaterThan()
	{
		NextChar();
		if (ch == '=')
		{
			NextChar();
			return TokenId.GreaterThanEqual;
		}
		return TokenId.GreaterThan;
	}

	private TokenId NextEqual()
	{
		NextChar();
		if (ch == '=')
		{
			NextChar();
			return TokenId.DoubleEqual;
		}
		return TokenId.Equal;
	}

	private TokenId NextLessThan()
	{
		NextChar();
		if (ch == '=')
		{
			NextChar();
			return TokenId.LessThanEqual;
		}
		if (ch == '>')
		{
			NextChar();
			return TokenId.LessGreater;
		}
		return TokenId.LessThan;
	}

	private TokenId GetNextToken(TokenId id)
	{
		NextChar();
		return id;
	}

	private TokenId NextAmpersAnd()
	{
		NextChar();
		if (ch == '&')
		{
			NextChar();
			return TokenId.DoubleAmphersand;
		}
		return TokenId.Amphersand;
	}

	private TokenId NextNot()
	{
		NextChar();
		if (ch == '=')
		{
			NextChar();
			return TokenId.ExclamationEqual;
		}
		return TokenId.Exclamation;
	}

	private bool TokenIdentifierIs(string id)
	{
		if (token.Id == TokenId.Identifier)
		{
			return string.Equals(id, token.Text, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private string GetIdentifier()
	{
		ValidateToken(TokenId.Identifier, "Identifier expected");
		string text = token.Text;
		if (text.Length > 1 && text[0] == '@')
		{
			text = text.Substring(1);
		}
		return text;
	}

	private void ValidateDigit()
	{
		if (!char.IsDigit(ch))
		{
			throw ParseError(textPos, "Digit expected");
		}
	}

	private void ValidateToken(TokenId t, string errorMessage)
	{
		if (token.Id != t)
		{
			throw ParseError(errorMessage);
		}
	}

	private void ValidateToken(TokenId t)
	{
		if (token.Id != t)
		{
			throw ParseError("Syntax error");
		}
	}

	private Exception ParseError(string format, params object[] args)
	{
		return ParseError(token.Pos, format, args);
	}

	private static Exception ParseError(int pos, string format, params object[] args)
	{
		return new ParseException(string.Format(CultureInfo.CurrentCulture, format, args), pos);
	}

	private static Dictionary<string, object> CreateKeywords()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
		dictionary.Add("true", trueLiteral);
		dictionary.Add("false", falseLiteral);
		dictionary.Add("null", nullLiteral);
		return dictionary;
	}
}
