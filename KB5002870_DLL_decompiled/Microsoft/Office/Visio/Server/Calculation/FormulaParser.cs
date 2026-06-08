using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Calculation;

internal sealed class FormulaParser : IDisposable
{
	private FormulaScanner scanner;

	private List<FormulaToken> postfixTokens;

	private EntryContext context;

	private FormulaType formulaType;

	internal FormulaParser(StringReader reader, EntryContext context)
	{
		scanner = new FormulaScanner(reader, context);
		postfixTokens = new List<FormulaToken>();
		this.context = context;
	}

	internal FormulaParser(string text, EntryContext context)
	{
		scanner = new FormulaScanner(text, context);
		postfixTokens = new List<FormulaToken>();
		this.context = context;
	}

	public void Dispose()
	{
		scanner.Dispose();
	}

	internal FormulaBuffer Parse()
	{
		formulaType = FormulaType.Generic;
		if (scanner.MoveNext())
		{
			ParseExpression();
			TokenType tokenType = scanner.Current.TokenType;
			if (tokenType != TokenType.Done)
			{
				string message = "Unexpected Token " + tokenType;
				throw new FormulaParseException(message);
			}
		}
		SetFormulaType();
		return GetFormulaBuffer(postfixTokens.GetEnumerator());
	}

	internal FormulaToken ParseToUnitNumber()
	{
		if (scanner.MoveNext() && scanner.Current.IsNumber())
		{
			ParseNumberAndUnit();
			if (scanner.Current.TokenType == TokenType.Done)
			{
				return postfixTokens[0];
			}
		}
		return null;
	}

	private static bool IsSetAdjustDivisionUnits(FormulaToken denom, FormulaToken numer, EntryContext context)
	{
		if (denom.IsUnitType() && !numer.IsUnitType())
		{
			Result<double> result = TDouble.ValueFromToken(numer, context);
			if (result.ErrorCode == ErrorCode.NoError && result.Value >= 0.0)
			{
				return true;
			}
		}
		return false;
	}

	private FormulaBuffer GetFormulaBuffer(IEnumerator<FormulaToken> tokens)
	{
		FormulaBuffer result = default(FormulaBuffer);
		while (tokens.MoveNext())
		{
			result.AppendToken((ISerializableToken)tokens.Current);
		}
		if (!result.IsEmpty)
		{
			result.FormulaType = formulaType;
			result.TrimExcess();
		}
		return result;
	}

	private void SetFormulaType()
	{
		if (postfixTokens.Count <= 0)
		{
			return;
		}
		FormulaToken formulaToken = postfixTokens[checked(postfixTokens.Count - 1)];
		if (formulaToken.TokenType == TokenType.Function)
		{
			FunctionToken functionToken = (FunctionToken)formulaToken;
			switch (functionToken.FunctionID)
			{
			case 22:
				formulaType = (FormulaType)checked((short)(formulaType | FormulaType.Guard));
				break;
			case 23:
				formulaType = (FormulaType)checked((short)(formulaType | FormulaType.OuterBound));
				break;
			}
		}
	}

	private static void GetOwnerForSheetRefWithName(ref VObject owner, string sheetName)
	{
		Shape shape = null;
		string empty = string.Empty;
		switch (owner.GetTypeCode())
		{
		case VObject.TypeCode.Master:
			if (((Master)owner).TryGetShapeByName(sheetName, out shape))
			{
				owner = shape;
				break;
			}
			empty = "Attempting to resolve cell reference: Unknown Master name " + sheetName;
			throw new FormulaParseException(empty);
		case VObject.TypeCode.Page:
			if (((Page)owner).TryGetShapeByName(sheetName, out shape))
			{
				owner = shape;
				break;
			}
			empty = "Attempting to resolve cell reference: Unknown Page name " + sheetName;
			throw new FormulaParseException(empty);
		default:
			empty = "Attempting to resolve cell reference: Unknown sheet name " + sheetName;
			throw new FormulaParseException(empty);
		}
	}

	private static void GetOwnerForSheetRefWithID(ref VObject owner, long id)
	{
		Shape item = null;
		string empty = string.Empty;
		switch (owner.GetTypeCode())
		{
		case VObject.TypeCode.Master:
			if (((Master)owner).Shapes.IdTable.TryGetItem(id, out item))
			{
				owner = item;
				break;
			}
			empty = "Attempting to resolve cell reference: Unknown Master ID " + id;
			throw new FormulaParseException(empty);
		case VObject.TypeCode.Page:
			if (((Page)owner).Shapes.IdTable.TryGetItem(id, out item))
			{
				owner = item;
				break;
			}
			empty = "Attempting to resolve cell reference: Unknown Page ID " + id;
			throw new FormulaParseException(empty);
		default:
			empty = "Attempting to resolve cell reference: Unknown Sheet ID " + id;
			throw new FormulaParseException(empty);
		}
	}

	private void ParseExpression()
	{
		ParseEqualRelationalOperation();
	}

	private void ParseEqualRelationalOperation()
	{
		ParseRelationalOperation();
		ParseEqualRelationalOperationCore();
	}

	private void ParseRelationalOperation()
	{
		ParseConcatOperation();
		ParseRelationalOperationCore();
	}

	private void ParseConcatOperation()
	{
		ParseAdditiveOperation();
		ParseConcatOperationCore();
	}

	private void ParseAdditiveOperation()
	{
		ParseMultiplicativeOperation();
		ParseAdditiveOperationCore();
	}

	private void ParseMultiplicativeOperation()
	{
		ParseExponentOperation();
		ParseMultiplicativeOperationCore();
	}

	private void ParseExponentOperation()
	{
		ParseUnaryOperation();
		ParseExponentOperationCore();
	}

	private void ParseUnaryOperation()
	{
		if (scanner.Current.TokenType == TokenType.UMinus || scanner.Current.TokenType == TokenType.OperatorFirst)
		{
			ParseUnaryOperationCore();
			return;
		}
		ParsePrimaryToken();
		ParseUnaryOperationCore();
	}

	private void ParseEqualRelationalOperationCore()
	{
		FormulaToken current = scanner.Current;
		switch (current.TokenType)
		{
		case TokenType.EQfuzzy:
		case TokenType.NEfuzzy:
		case TokenType.EQexact:
		case TokenType.NEexact:
			scanner.MoveNext();
			ParseRelationalOperation();
			postfixTokens.Add(ResolveOperatorFunction(current));
			ParseEqualRelationalOperationCore();
			break;
		}
	}

	private void ParseRelationalOperationCore()
	{
		FormulaToken current = scanner.Current;
		switch (current.TokenType)
		{
		case TokenType.LTfuzzy:
		case TokenType.LEfuzzy:
		case TokenType.GEfuzzy:
		case TokenType.GTfuzzy:
		case TokenType.LTexact:
		case TokenType.LEexact:
		case TokenType.GTexact:
		case TokenType.GEexact:
			scanner.MoveNext();
			ParseConcatOperation();
			postfixTokens.Add(ResolveOperatorFunction(current));
			ParseRelationalOperationCore();
			break;
		}
	}

	private void ParseConcatOperationCore()
	{
		FormulaToken current = scanner.Current;
		TokenType tokenType = current.TokenType;
		if (tokenType == TokenType.Concat)
		{
			scanner.MoveNext();
			ParseAdditiveOperation();
			postfixTokens.Add(ResolveOperatorFunction(current));
			ParseConcatOperationCore();
		}
	}

	private void ParseAdditiveOperationCore()
	{
		FormulaToken current = scanner.Current;
		switch (current.TokenType)
		{
		case TokenType.Add:
		case TokenType.Sub:
			scanner.MoveNext();
			ParseMultiplicativeOperation();
			postfixTokens.Add(ResolveOperatorFunction(current));
			ParseAdditiveOperationCore();
			break;
		}
	}

	private void ParseMultiplicativeOperationCore()
	{
		FormulaToken current = scanner.Current;
		switch (current.TokenType)
		{
		case TokenType.Mul:
		case TokenType.Div:
			scanner.MoveNext();
			ParseExponentOperation();
			postfixTokens.Add(ResolveOperatorFunction(current));
			ParseMultiplicativeOperationCore();
			break;
		}
	}

	private void ParseExponentOperationCore()
	{
		FormulaToken current = scanner.Current;
		TokenType tokenType = current.TokenType;
		if (tokenType == TokenType.Power)
		{
			scanner.MoveNext();
			ParseUnaryOperation();
			postfixTokens.Add(ResolveOperatorFunction(current));
			ParseExponentOperationCore();
		}
	}

	private void ParseUnaryOperationCore()
	{
		FormulaToken current = scanner.Current;
		switch (current.TokenType)
		{
		case TokenType.Percent:
			postfixTokens.Add(ResolveOperatorFunction(current));
			scanner.MoveNext();
			break;
		case TokenType.OperatorFirst:
		case TokenType.UMinus:
			scanner.MoveNext();
			ParsePrimaryToken();
			postfixTokens.Add(ResolveOperatorFunction(current));
			break;
		}
	}

	private void ParsePrimaryToken()
	{
		FormulaToken current = scanner.Current;
		switch (current.TokenType)
		{
		case TokenType.Byte:
		case TokenType.Int16:
		case TokenType.UInt16:
		case TokenType.Int32:
		case TokenType.UInt32:
		case TokenType.Double:
		case TokenType.Numeric:
			ParseNumberAndUnit();
			break;
		case TokenType.Boolean:
		case TokenType.String:
		case TokenType.Guid:
			postfixTokens.Add(current);
			scanner.MoveNext();
			break;
		case TokenType.LParen:
			ParseGroup();
			break;
		case TokenType.Function:
			ParseFunction();
			break;
		case TokenType.SingleQuote:
		case TokenType.Identifier:
			ParseProperty();
			break;
		default:
		{
			string message = "Unexpected token " + current.TokenType;
			throw new FormulaParseException(message);
		}
		}
	}

	private void ParseGroup()
	{
		scanner.MoveNext();
		ParseExpression();
		if (scanner.Current.TokenType != TokenType.RParen)
		{
			string message = "')' Character expected after the '('";
			throw new FormulaParseException(message);
		}
		scanner.MoveNext();
	}

	private FunctionToken ResolveOperatorFunction(FormulaToken token)
	{
		checked
		{
			int functionID = (byte)(unchecked((int)token.TokenType) - 24);
			ShapeSheetFunction shapeSheetFunction = ShapeSheetLibrary.FindFunction(functionID);
			if (shapeSheetFunction == null)
			{
				string message = "ResolveOperatorFunction(): Unknown operator";
				throw new FormulaParseException(message);
			}
			uint num = 2u;
			if (token.IsUnaryOperator())
			{
				num = 1u;
			}
			if (postfixTokens.Count < num)
			{
				string message2 = "ResolveOperatorFunction(): Minimum number of argument " + shapeSheetFunction.MinimumNumArgs + " is expected";
				throw new FormulaParseException(message2);
			}
			if (token.TokenType == TokenType.Div)
			{
				FormulaToken denom = postfixTokens[postfixTokens.Count - 1];
				FormulaToken numer = postfixTokens[postfixTokens.Count - 2];
				return new FunctionToken(functionID, num, IsSetAdjustDivisionUnits(denom, numer, context));
			}
			return new FunctionToken(functionID, num);
		}
	}

	private void ParseNumberAndUnit()
	{
		double num = 0.0;
		double value = 0.0;
		double value2 = 0.0;
		Unit unit = new Unit(UnitCode.Inval);
		Unit minor = new Unit(UnitCode.Inval);
		Unit minor2 = new Unit(UnitCode.Inval);
		ValueToken valueToken = scanner.Current as ValueToken;
		scanner.MoveNext();
		num = (double)valueToken.GetTokenValue(context);
		unit = ParseUnit();
		if (valueToken.IsNumFrac())
		{
			UnitUtility.AdjustFractionalUnit(ref unit);
		}
		if (scanner.Current.IsNumber())
		{
			valueToken = scanner.Current as ValueToken;
			scanner.MoveNext();
			value = (double)valueToken.GetTokenValue(context);
			minor = ParseUnit();
			UnitUtility.AdjustMinorUnit(unit, ref minor);
			if (valueToken.IsNumFrac())
			{
				UnitUtility.AdjustFractionalUnit(ref minor);
			}
		}
		if (scanner.Current.IsNumber())
		{
			valueToken = scanner.Current as ValueToken;
			scanner.MoveNext();
			value2 = (double)valueToken.GetTokenValue(context);
			minor2 = ParseUnit();
			UnitUtility.AdjustMinorUnit(minor, ref minor2);
			if (valueToken.IsNumFrac())
			{
				UnitUtility.AdjustFractionalUnit(ref minor2);
			}
		}
		double num2 = UnitUtility.ConvertToInternalUnits(num, unit);
		Unit unit2 = unit;
		if (minor.UnitCode != UnitCode.None)
		{
			num2 += UnitUtility.ConvertToInternalUnits(value, minor);
			unit2 = UnitUtility.MakeCompoundUnit(unit, minor);
		}
		if (minor2.UnitCode != UnitCode.None)
		{
			num2 += UnitUtility.ConvertToInternalUnits(value2, minor2);
		}
		postfixTokens.Add(Numeric.Create(num2, unit2));
	}

	private Unit ParseUnit()
	{
		Unit result = Unit.None;
		checked
		{
			if (scanner.Current.TokenType == TokenType.Unit)
			{
				result = scanner.Current.Unit;
				scanner.MoveNext();
				if (result.UnitCode != UnitCode.Percent)
				{
					result.Dimension *= ParseDimension();
				}
			}
			return result;
		}
	}

	private sbyte ParseDimension()
	{
		sbyte result = 1;
		if (scanner.Current.TokenType == TokenType.Power)
		{
			scanner.MoveNext();
			int num = 1;
			if (scanner.Current.TokenType == TokenType.UMinus)
			{
				num = -1;
				scanner.MoveNext();
			}
			else if (scanner.Current.TokenType == TokenType.OperatorFirst)
			{
				scanner.MoveNext();
			}
			if (scanner.Current.IsNumber())
			{
				double num2 = ((INumericToken)scanner.Current).NumericValue * (double)num;
				if (num2 < -128.0 || num2 > 127.0)
				{
					string message = "ParseDimension(): Dimension should be greater than -128 and less than 127.";
					throw new FormulaParseException(message);
				}
				result = checked((sbyte)num2);
				scanner.MoveNext();
			}
		}
		return result;
	}

	private void ParseFunction()
	{
		FunctionToken functionToken = scanner.Current as FunctionToken;
		scanner.MoveNext();
		if (scanner.Current.TokenType != TokenType.LParen)
		{
			string message = "ParseFunction(): The character '(' is expected";
			throw new FormulaParseException(message);
		}
		scanner.MoveNext();
		int num = ParseFunctionArguments(functionToken.FunctionID);
		ShapeSheetFunction shapeSheetFunction = ShapeSheetLibrary.FindFunction(functionToken.FunctionID);
		if ((shapeSheetFunction.IsFixedNumArg && num != shapeSheetFunction.MinimumNumArgs) || num < shapeSheetFunction.MinimumNumArgs)
		{
			string message2 = "ParseFunction(): Minimum number of argument " + shapeSheetFunction.MinimumNumArgs + " is expected";
			throw new FormulaParseException(message2);
		}
		functionToken.ParameterCount = checked((uint)num);
		scanner.MoveNext();
		if (scanner.Current.TokenType == TokenType.FuncScope)
		{
			ParseFunctionCellRef(functionToken);
			return;
		}
		postfixTokens.Add(functionToken);
		if (functionToken.FunctionID == 21 && formulaType != FormulaType.SetAtRefMultiArgs)
		{
			if (num > 1)
			{
				formulaType = (FormulaType)checked((short)(formulaType | FormulaType.SetAtRefMultiArgs));
			}
			else
			{
				formulaType = (FormulaType)checked((short)(formulaType | FormulaType.SetAtRef));
			}
		}
		else if (functionToken.FunctionID == 23)
		{
			formulaType = (FormulaType)checked((short)(formulaType | FormulaType.InnerBound));
		}
		else if (shapeSheetFunction.FunctionID == 24 || shapeSheetFunction.FunctionID == 25 || shapeSheetFunction.FunctionID == 26)
		{
			formulaType = (FormulaType)checked((short)(formulaType | FormulaType.SheetRef));
		}
		else if (shapeSheetFunction.FunctionID == 27 || shapeSheetFunction.FunctionID == 28)
		{
			formulaType = (FormulaType)checked((short)(formulaType | FormulaType.ForegroundPage));
		}
	}

	private void ParseFunctionCellRef(FunctionToken functionToken)
	{
		VObject owner = null;
		scanner.MoveNext();
		if (scanner.Peek().TokenType == TokenType.Dot)
		{
			string currentIdentifier = GetCurrentIdentifier();
			scanner.MoveNext();
			ParseCellRefWithSection(owner, currentIdentifier, skipResolvingPath: true);
		}
		else
		{
			ParseSingletonCellRef(owner, skipResolvingPath: true);
		}
		postfixTokens.Add(functionToken);
	}

	private int ParseFunctionArguments(int functionID)
	{
		bool flag = true;
		int num = 0;
		checked
		{
			while (flag)
			{
				switch (scanner.Current.TokenType)
				{
				case TokenType.RParen:
					flag = false;
					break;
				case TokenType.Comma:
					if (num == 0)
					{
						postfixTokens.Add(EmptyValue.Instance);
						num++;
					}
					if (num == 1 && functionID == 23)
					{
						postfixTokens.Add(new Token(TokenType.Label));
					}
					scanner.MoveNext();
					if (scanner.Current.TokenType == TokenType.Comma || scanner.Current.TokenType == TokenType.RParen)
					{
						postfixTokens.Add(EmptyValue.Instance);
					}
					else
					{
						ParseExpression();
					}
					num++;
					break;
				default:
					if (num > 0)
					{
						string message = "ParseFunctionArguments: The character ',' or ')' is expected";
						throw new FormulaParseException(message);
					}
					ParseExpression();
					num++;
					break;
				}
			}
			return num;
		}
	}

	private void ParseProperty()
	{
		if (context.VObject == null)
		{
			string message = "Cannot have a cell reference formula without a context object";
			throw new FormulaParseException(message);
		}
		VObject owner = null;
		if (scanner.Peek().TokenType == TokenType.LSBracket)
		{
			ParseContainerRef();
		}
		else if (scanner.Current.TokenType == TokenType.Identifier && Helper.GetSpecialStringId(((Identifier)scanner.Current).Name.ToUpperInvariant()) == SpecialStringId.StylesUppercase)
		{
			ParseStyleContainerRef();
		}
		else if (scanner.Current.TokenType == TokenType.SingleQuote || scanner.Peek().TokenType == TokenType.FuncScope)
		{
			ParseLocalSheetRef();
		}
		else if (scanner.Peek().TokenType == TokenType.Dot)
		{
			string name = ((Identifier)scanner.Current).Name;
			scanner.MoveNext();
			if (scanner.Peek().IsNumber())
			{
				int nextNumberID = GetNextNumberID();
				if (!ParseLocalSheetRefWithID(nextNumberID))
				{
					ParseCellRefWithSectionAndNumberedRowName(name, nextNumberID);
				}
			}
			else
			{
				postfixTokens.Add(new CellRefToken(ParseCellRefWithSection(owner, name)));
			}
		}
		else
		{
			postfixTokens.Add(new CellRefToken(ParseSingletonCellRef(owner)));
		}
	}

	private void ParseContainerRef()
	{
		VObject ownerDocument = context.VObject.OwnerDocument;
		string name = ((Identifier)scanner.Current).Name;
		scanner.MoveNext();
		string nextIdentifier = GetNextIdentifier();
		ScanRSBracket();
		ScanFuncScope();
		name = name.ToUpperInvariant();
		switch (Helper.GetSpecialStringId(name))
		{
		case SpecialStringId.MastersUppercase:
		{
			Master item2 = null;
			if (((Document)ownerDocument).Masters.NameTable.TryGetItem(nextIdentifier, out item2))
			{
				ownerDocument = item2;
				break;
			}
			string message = "Unknown Master name:" + nextIdentifier;
			throw new FormulaParseException(message);
		}
		case SpecialStringId.PagesUppercase:
		{
			Page item = null;
			if (((Document)ownerDocument).Pages.NameTable.TryGetItem(nextIdentifier, out item))
			{
				ownerDocument = item;
				break;
			}
			string message = "Unknown Page name:" + nextIdentifier;
			throw new FormulaParseException(message);
		}
		default:
		{
			string message = "Invalid container type:" + name;
			throw new FormulaParseException(message);
		}
		}
		scanner.MoveNext();
		ParseSheetRef(ownerDocument);
	}

	private void ParseStyleContainerRef()
	{
		VObject ownerDocument = context.VObject.OwnerDocument;
		ScanFuncScope();
		string nextIdentifier = GetNextIdentifier();
		ScanFuncScope();
		Style item = null;
		if (((Document)ownerDocument).Styles.NameTable.TryGetItem(nextIdentifier, out item))
		{
			ownerDocument = item;
			scanner.MoveNext();
			ParseCellRef(ownerDocument);
			return;
		}
		string message = "Unkonwn Style name:" + nextIdentifier;
		throw new FormulaParseException(message);
	}

	private void ParseSheetRef(VObject owner)
	{
		string sheetName = null;
		sheetName = ((scanner.Current.TokenType != TokenType.SingleQuote) ? GetCurrentIdentifier() : GetSingleQuotedSheetName(sheetName));
		scanner.MoveNext();
		if (scanner.Current.TokenType == TokenType.Dot)
		{
			int nextNumberID = GetNextNumberID();
			ScanFuncScope();
			if (Helper.GetSpecialStringId(sheetName.ToUpperInvariant()) == SpecialStringId.SheetUppercase)
			{
				GetOwnerForSheetRefWithID(ref owner, nextNumberID);
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(sheetName);
				stringBuilder.Append('.');
				stringBuilder.Append(nextNumberID);
				GetOwnerForSheetRefWithName(ref owner, stringBuilder.ToString());
			}
		}
		else
		{
			if (scanner.Current.TokenType != TokenType.FuncScope)
			{
				string message = "Sheet reference syntax must be 'SheetName!' or 'Sheet.ID!'. Formula: " + sheetName;
				throw new FormulaParseException(message);
			}
			GetOwnerForSheetRefWithName(ref owner, sheetName);
		}
		scanner.MoveNext();
		ParseCellRef(owner);
	}

	private bool ParseLocalSheetRefWithID(int id)
	{
		VObject owner = null;
		if (scanner.Peek().TokenType != TokenType.FuncScope)
		{
			return false;
		}
		scanner.MoveNext();
		if (id == 0)
		{
			PageBase pageBase = Helper.GetPageBase(context.VObject);
			if (pageBase == null)
			{
				string message = "Sheet.0! syntax should be in the shape, page, or master level";
				throw new FormulaParseException(message);
			}
			switch (pageBase.GetTypeCode())
			{
			case VObject.TypeCode.Master:
				owner = pageBase as Master;
				break;
			case VObject.TypeCode.Page:
				owner = pageBase as Page;
				break;
			}
		}
		else
		{
			if (context.VObject.GetTypeCode() != VObject.TypeCode.Shape)
			{
				string message2 = "Sheet.ID! syntax should be in the shape level";
				throw new FormulaParseException(message2);
			}
			if (!((ShapeContainer)context.VObject.IdContext).IdTable.TryGetItem(id, out var item))
			{
				string message3 = "Invalid Sheet ID" + id;
				throw new FormulaParseException(message3);
			}
			owner = item;
		}
		scanner.MoveNext();
		ParseCellRef(owner);
		return true;
	}

	private void ParseLocalSheetRef()
	{
		VObject owner = null;
		string sheetName = null;
		if (scanner.Current.TokenType == TokenType.SingleQuote)
		{
			sheetName = GetSingleQuotedSheetName(sheetName);
		}
		else
		{
			if (scanner.Current.TokenType != TokenType.Identifier)
			{
				string message = "Cell reference token is expected. Current token type: " + scanner.Current.TokenType;
				throw new FormulaParseException(message);
			}
			sheetName = ((Identifier)scanner.Current).Name;
		}
		ScanFuncScope();
		GetOwnerForLocalSheetRef(ref owner, sheetName);
		scanner.MoveNext();
		ParseCellRef(owner);
	}

	private void ParseCellRef(VObject owner)
	{
		if (scanner.Current.TokenType == TokenType.Function)
		{
			ParseFunctionRef(owner);
		}
		else if (scanner.Peek().TokenType == TokenType.Dot)
		{
			string currentIdentifier = GetCurrentIdentifier();
			scanner.MoveNext();
			postfixTokens.Add(new CellRefToken(ParseCellRefWithSection(owner, currentIdentifier)));
		}
		else
		{
			postfixTokens.Add(new CellRefToken(ParseSingletonCellRef(owner)));
		}
	}

	private void ParseFunctionRef(VObject owner)
	{
		FunctionToken functionToken = scanner.Current as FunctionToken;
		scanner.MoveNext();
		if (scanner.Current.TokenType != TokenType.LParen)
		{
			string message = "ParseFunctionRef : The character '(' is expected";
			throw new FormulaParseException(message);
		}
		scanner.MoveNext();
		int num = ParseFunctionArguments(functionToken.FunctionID);
		ShapeSheetFunction shapeSheetFunction = ShapeSheetLibrary.FindFunction(functionToken.FunctionID);
		if ((shapeSheetFunction.IsFixedNumArg && num != shapeSheetFunction.MinimumNumArgs) || num < shapeSheetFunction.MinimumNumArgs)
		{
			string message2 = "ParseFunctionRef : Invalid number of arguments";
			throw new FormulaParseException(message2);
		}
		if (!shapeSheetFunction.IsFunctionRefAllowed)
		{
			string message3 = "ParseFunctionRef : function is not allowed to be used as a function reference.";
			throw new FormulaParseException(message3);
		}
		functionToken.ParameterCount = checked((uint)num);
		scanner.MoveNext();
		postfixTokens.Add(new FunctionRefToken(owner, functionToken.FunctionID, functionToken.ParameterCount));
	}

	private PropertyRef ParseCellRefWithSection(VObject owner, string sectionName, bool skipResolvingPath = false)
	{
		string nextIdentifier = GetNextIdentifier();
		TreePath treepath;
		if (scanner.Peek().TokenType == TokenType.Dot)
		{
			string text = nextIdentifier;
			scanner.MoveNext();
			string nextIdentifier2 = GetNextIdentifier();
			treepath = new TreePath(sectionName, text, nextIdentifier2);
		}
		else if (scanner.Peek().TokenType == TokenType.LSBracket)
		{
			scanner.MoveNext();
			int nextNumberID = GetNextNumberID();
			ScanRSBracket();
			treepath = new TreePath(sectionName, checked(nextNumberID - 1), nextIdentifier);
		}
		else if (!ParserUtility.TryGetTreepath(sectionName, nextIdentifier, out treepath))
		{
			string message = string.Format(CultureInfo.InvariantCulture, "Cannot recognize the cell or row name: {0}.{1}", new object[2] { sectionName, nextIdentifier });
			throw new FormulaParseException(message);
		}
		if (skipResolvingPath)
		{
			scanner.MoveNext();
			return PropertyRef.Empty;
		}
		SetVObjectAndTreeRef(owner, out var vobj, out var treeRef);
		return GetPropertyRefFromTreepath(treepath, vobj, treeRef);
	}

	private void ParseCellRefWithSectionAndNumberedRowName(string sectionName, int id)
	{
		VObject owner = null;
		string text = id.ToString(CultureInfo.InvariantCulture);
		TreePath treepath;
		if (scanner.Peek().TokenType == TokenType.Identifier)
		{
			scanner.MoveNext();
			string currentIdentifier = GetCurrentIdentifier();
			treepath = new TreePath(sectionName, text, currentIdentifier);
		}
		else if (!ParserUtility.TryGetTreepath(sectionName, text, out treepath))
		{
			string message = string.Format(CultureInfo.InvariantCulture, "Cannot recognize the cell or row name: {0}.{1}", new object[2] { sectionName, text });
			throw new FormulaParseException(message);
		}
		SetVObjectAndTreeRef(owner, out var vobj, out var treeRef);
		postfixTokens.Add(new CellRefToken(GetPropertyRefFromTreepath(treepath, vobj, treeRef)));
	}

	private PropertyRef ParseSingletonCellRef(VObject owner, bool skipResolvingPath = false)
	{
		SetVObjectAndTreeRef(owner, out var vobj, out var treeRef);
		string currentIdentifier = GetCurrentIdentifier();
		if (!PropertySheet.TryResolveName(vobj, currentIdentifier, out TreePath path))
		{
			string message = string.Format(CultureInfo.InvariantCulture, "Cannot recognize the cell name: {0}", new object[1] { currentIdentifier });
			throw new FormulaParseException(message);
		}
		if (skipResolvingPath)
		{
			scanner.MoveNext();
			return PropertyRef.Empty;
		}
		return GetPropertyRefFromTreepath(path, vobj, treeRef);
	}

	private PropertyRef GetPropertyRefFromTreepath(TreePath treepath, VObject vobj, TreeRef treeRef)
	{
		if (!vobj.TryResolvePath(treepath, out var resolvedTreePath))
		{
			string message = "Invalid cell reference";
			throw new FormulaParseException(message);
		}
		scanner.MoveNext();
		return new PropertyRef(treeRef, resolvedTreePath);
	}

	private void SetVObjectAndTreeRef(VObject owner, out VObject vobj, out TreeRef treeRef)
	{
		if (owner != null)
		{
			vobj = owner;
			treeRef = owner.TreeRef;
		}
		else
		{
			vobj = context.VObject;
			treeRef = TreeRef.Empty;
		}
	}

	private void GetOwnerForLocalSheetRef(ref VObject owner, string sheetName)
	{
		string theString = sheetName.ToUpperInvariant();
		switch (Helper.GetSpecialStringId(theString))
		{
		case SpecialStringId.ThePageUppercase:
			switch (context.VObject.GetTypeCode())
			{
			case VObject.TypeCode.Document:
			case VObject.TypeCode.Style:
			{
				string message = "Formulas in document or style cannot have 'ThePage!' reference syntax. Formula: " + sheetName;
				throw new FormulaParseException(message);
			}
			case VObject.TypeCode.Shape:
				owner = ((Shape)context.VObject).Page;
				break;
			case VObject.TypeCode.Master:
			case VObject.TypeCode.Page:
				owner = context.VObject;
				break;
			}
			return;
		case SpecialStringId.TheDocUppercase:
			owner = context.VObject.OwnerDocument;
			return;
		}
		if (context.VObject.GetTypeCode() == VObject.TypeCode.Shape)
		{
			INameContext nameContext = context.VObject.NameContext;
			if (nameContext != null)
			{
				if (nameContext.LookupTable != null && nameContext.LookupTable.TryGetItem(sheetName, out var item))
				{
					owner = (Shape)item;
					return;
				}
				string message2 = "Cannot find the sheet name:" + sheetName;
				throw new FormulaParseException(message2);
			}
			string message3 = "NameContext is not ShapeContainer or InnerShapeContainer. Formula: " + sheetName;
			throw new FormulaParseException(message3);
		}
		string message4 = "Sheetname! syntax should be in the shape level. Formula: " + sheetName;
		throw new FormulaParseException(message4);
	}

	private string GetNextIdentifier()
	{
		scanner.MoveNext();
		return GetCurrentIdentifier();
	}

	private string GetCurrentIdentifier()
	{
		if (scanner.Current.TokenType != TokenType.Identifier)
		{
			string message = "Identifier token is expected. Current token type: " + scanner.Current.TokenType;
			throw new FormulaParseException(message);
		}
		return ((Identifier)scanner.Current).Name;
	}

	private void ScanRSBracket()
	{
		scanner.MoveNext();
		if (scanner.Current.TokenType != TokenType.RSBracket)
		{
			string message = "RSBracket '[' token is expected. Current token type: " + scanner.Current.TokenType;
			throw new FormulaParseException(message);
		}
	}

	private void ScanFuncScope()
	{
		scanner.MoveNext();
		if (scanner.Current.TokenType != TokenType.FuncScope)
		{
			string message = "FuncScope '!' token is expected. Current token type: " + scanner.Current.TokenType;
			throw new FormulaParseException(message);
		}
	}

	private string GetSingleQuotedSheetName(string sheetName)
	{
		scanner.MoveNext();
		sheetName = ((Identifier)scanner.Current).Name;
		scanner.MoveNext();
		if (scanner.Current.TokenType != TokenType.SingleQuote)
		{
			string message = "SingleQuote ''' token is expected. Current token type: " + scanner.Current.TokenType;
			throw new FormulaParseException(message);
		}
		return sheetName;
	}

	private int GetNextNumberID()
	{
		scanner.MoveNext();
		if (scanner.Current.IsNumber())
		{
			return checked((int)((INumericToken)scanner.Current).NumericValue);
		}
		if (!int.TryParse(((Identifier)scanner.Current).Name, out var result))
		{
			string message = "Cannot parse the sheet ID : " + ((Identifier)scanner.Current).Name;
			throw new FormulaParseException(message);
		}
		return result;
	}
}
