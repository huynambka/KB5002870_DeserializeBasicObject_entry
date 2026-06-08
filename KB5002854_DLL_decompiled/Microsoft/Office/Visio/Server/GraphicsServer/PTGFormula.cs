using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.GraphicsServer.ShapeSheetLibrary;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class PTGFormula
{
	private const char ArgTypeBool = 'A';

	private const char ArgTypeNum = 'B';

	private const char ArgTypeUInt = 'H';

	private const char ArgTypeSInt = 'I';

	private const char ArgTypeLong = 'J';

	private const char ArgTypeDWord = 'K';

	private const char ArgTypeVST = 'S';

	private const char ArgTypeTokRef = 'T';

	private const char ArgTypeTokVal = 'V';

	private const char ArgTypeCYVal = 'Y';

	private const char ArgTypeVSTVal = 'Z';

	private const string ShapeInfoXPath = "//Page/ShapeInfo[@Name={0}]/ShapeDataItems/ShapeData[@Name={1}]";

	private const string ShapeDataValueAttribute = "Value";

	private readonly string DefaultNamespaceUri = string.Empty;

	private string rawFormula;

	private FormulaToken evaluatedFormula;

	private bool isFormulaRef;

	private string iconSetDefShapeID;

	private VGSPage vgsPage;

	internal string RawFormula
	{
		get
		{
			return rawFormula;
		}
		set
		{
			rawFormula = value;
		}
	}

	internal FormulaToken EvaluatedFormula
	{
		get
		{
			return evaluatedFormula;
		}
		set
		{
			evaluatedFormula = value;
		}
	}

	internal bool IsFormulaRef => isFormulaRef;

	internal string IconSetDefShapeID
	{
		get
		{
			return iconSetDefShapeID;
		}
		set
		{
			iconSetDefShapeID = value;
		}
	}

	internal PTGFormula(string formula, bool isRef)
	{
		isFormulaRef = isRef;
		rawFormula = formula;
	}

	internal static string[] Split(string sourceString, string delimiter)
	{
		if (sourceString == null || delimiter == null)
		{
			return null;
		}
		List<string> list = new List<string>();
		bool flag = false;
		int num = 0;
		string text = "\"";
		checked
		{
			for (int i = 0; i < sourceString.Length; i++)
			{
				if (string.Compare(sourceString.Substring(i, text.Length), text, StringComparison.OrdinalIgnoreCase) == 0)
				{
					flag = !flag;
				}
				else if (!flag && string.Compare(sourceString.Substring(i, delimiter.Length), delimiter, StringComparison.OrdinalIgnoreCase) == 0)
				{
					string text2 = sourceString.Substring(num, i - num);
					if (text2.Length > 0)
					{
						list.Add(text2);
					}
					num = i + 1;
				}
			}
			if (num < sourceString.Length)
			{
				string text3 = sourceString.Substring(num, sourceString.Length - num);
				if (text3.Length > 0 && string.Compare(text3, delimiter, StringComparison.OrdinalIgnoreCase) != 0)
				{
					list.Add(text3);
				}
			}
			string[] array = null;
			if (list.Count > 0)
			{
				array = new string[list.Count];
				list.CopyTo(array);
			}
			return array;
		}
	}

	internal static bool ValidateArgumentType(char argType, ref FormulaToken token)
	{
		if (token == null)
		{
			return false;
		}
		return token.ValidateArgumentType(argType);
	}

	internal void Reset()
	{
		evaluatedFormula = null;
	}

	internal bool Evaluate(XPathNavigator shapeInfoNavigator, FormulaReferences formulaRefs, ref VGSPage page, XAMLUpdater xamlUpdater, bool allowErrTokenResult)
	{
		bool flag = true;
		vgsPage = page;
		if (evaluatedFormula != null)
		{
			return true;
		}
		string delimiter = " ";
		string[] array = Split(rawFormula, delimiter);
		if (array == null)
		{
			return false;
		}
		flag = ProcessPTGElements(shapeInfoNavigator, array, formulaRefs, xamlUpdater);
		if (!allowErrTokenResult && EvaluatedFormula.IsError() && string.Compare(EvaluatedFormula.ToStringVal(), "NA", StringComparison.Ordinal) != 0)
		{
			flag = false;
		}
		return flag;
	}

	private static void ProcessMultiDim(Stack<FormulaToken> evaluationStack, string ptgValueStr, FormulaToken currentToken)
	{
		char[] separator = new char[1] { ',' };
		string[] array = ptgValueStr.Split(separator);
		if (array.Length == 3)
		{
			double value = Convert.ToDouble(array[0], CultureInfo.InvariantCulture);
			PTGType unitType = (PTGType)Convert.ToInt32(array[1], CultureInfo.InvariantCulture);
			int newDegree = Convert.ToInt32(array[2], CultureInfo.InvariantCulture);
			FormulaToken item = new FormulaToken(unitType, value, newDegree);
			evaluationStack.Push(item);
		}
		else
		{
			currentToken.TokenType = PTGType.TOKCONSTFIRST;
			evaluationStack.Push(currentToken);
		}
	}

	private static bool ProcessFlow(Stack<FormulaToken> evaluationStack, FormulaToken currentToken)
	{
		bool result = false;
		if (currentToken.TokenType == PTGType.TOKFLOWFIRST || currentToken.TokenType == PTGType.ptgJmpT)
		{
			FormulaToken formulaToken = evaluationStack.Peek();
			bool flag = false;
			bool flag2 = false;
			try
			{
				flag = formulaToken.ToBool();
			}
			catch (FormulaTokenException)
			{
				flag2 = true;
			}
			if ((currentToken.TokenType == PTGType.TOKFLOWFIRST && !flag) || (currentToken.TokenType == PTGType.ptgJmpT && flag) || flag2)
			{
				if (formulaToken.TokenType != PTGType.NOUNIT_CONST_FIRST)
				{
					evaluationStack.Pop();
					FormulaToken item = (flag2 ? new FormulaToken(PTGErrs.Value) : new FormulaToken(flag));
					evaluationStack.Push(item);
				}
				result = true;
			}
			else if (evaluationStack != null && evaluationStack.Count > 0)
			{
				evaluationStack.Pop();
			}
		}
		else if (currentToken.TokenType == PTGType.ptgJmp)
		{
			result = true;
		}
		return result;
	}

	private bool ProcessRecalcReference(XPathNavigator shapeInfoNavigator, FormulaReferences formulaRefs, XAMLUpdater xamlUpdater, Stack<FormulaToken> evaluationStack, string ptgValueStr)
	{
		if (formulaRefs != null)
		{
			string key = "Ref-" + ptgValueStr;
			if (formulaRefs.TryGetValue(key, out var value))
			{
				if (!value.Evaluate(shapeInfoNavigator, formulaRefs, ref vgsPage, xamlUpdater, allowErrTokenResult: true))
				{
					return false;
				}
				evaluationStack.Push(value.evaluatedFormula);
			}
		}
		return true;
	}

	private bool ProcessDataBinding(XPathNavigator shapeInfoNavigator, Stack<FormulaToken> evaluationStack, string ptgValueStr)
	{
		string delimiter = ",";
		string[] array = Split(ptgValueStr, delimiter);
		if (array.Length == 4)
		{
			string shapeWithInfoID = array[0];
			if (iconSetDefShapeID != null && iconSetDefShapeID.Length > 0)
			{
				shapeWithInfoID = iconSetDefShapeID;
			}
			string text = array[1];
			text = text.Trim('"');
			PTGType ptgType = (PTGType)Convert.ToInt32(array[2], CultureInfo.InvariantCulture);
			FormulaToken shapeInfo = GetShapeInfo(shapeInfoNavigator, shapeWithInfoID, text, ptgType);
			if (shapeInfo != null)
			{
				shapeInfo.Degree = Convert.ToInt32(array[3], CultureInfo.InvariantCulture);
				shapeInfo.ConvertToInternalUnits();
				evaluationStack.Push(shapeInfo);
			}
			return true;
		}
		return false;
	}

	private FormulaToken GetShapeInfo(XPathNavigator shapeInfoNavigator, string shapeWithInfoID, string shapeDataID, PTGType ptgType)
	{
		FormulaToken formulaToken = null;
		if (shapeInfoNavigator == null)
		{
			return null;
		}
		string xpath = string.Format(CultureInfo.InvariantCulture, "//Page/ShapeInfo[@Name={0}]/ShapeDataItems/ShapeData[@Name={1}]", new object[2]
		{
			VwaUtility.XPathEscapeSingleQuote(shapeWithInfoID),
			VwaUtility.XPathEscapeSingleQuote(shapeDataID)
		});
		XPathExpression expr = shapeInfoNavigator.Compile(xpath);
		XPathNodeIterator xPathNodeIterator = shapeInfoNavigator.Select(expr);
		xPathNodeIterator.MoveNext();
		if (xPathNodeIterator.Count == 0)
		{
			return null;
		}
		string text = xPathNodeIterator.Current.GetAttribute("Value", DefaultNamespaceUri);
		if (string.IsNullOrEmpty(text))
		{
			text = ((ptgType != PTGType.ptgStrVST && !FormulaToken.IsStr(ptgType) && !FormulaToken.IsDateTime(ptgType)) ? "0" : "");
		}
		return new FormulaToken(ptgType, text);
	}

	private FormulaToken CallFunction(string functionName, int numVarArgs, ref Stack<FormulaToken> evaluationStack, XAMLUpdater xamlUpdater)
	{
		FormulaToken token = null;
		FormulaToken[] array = null;
		if (!Microsoft.Office.Visio.Server.GraphicsServer.ShapeSheetLibrary.ShapeSheetLibrary.FindFunction(functionName, out var shapeSheetFunction) || shapeSheetFunction == null)
		{
			return null;
		}
		string argFormat = shapeSheetFunction.ArgFormat;
		int length = argFormat.Length;
		checked
		{
			char c = argFormat[length - 1];
			char c2 = argFormat[0];
			if (evaluationStack == null || evaluationStack.Count < shapeSheetFunction.MinimumNumArgs)
			{
				return null;
			}
			int num = shapeSheetFunction.MinimumNumArgs;
			if (numVarArgs >= 0)
			{
				num = numVarArgs;
			}
			PTGType tokenType = PTGType.TOKCONSTFIRST;
			array = (FormulaToken[])Array.CreateInstance(typeof(FormulaToken), num);
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				if (evaluationStack != null && evaluationStack.Count > 0)
				{
					FormulaToken token2 = evaluationStack.Pop();
					if (token2.TokenType == PTGType.ptgErr && !shapeSheetFunction.IsErrOK)
					{
						token = token2;
						break;
					}
					int num3 = num2 + 1;
					char argType = ((num3 < argFormat.Length) ? argFormat[num3] : c);
					if (token2.IsNum() && token2.TokenType != PTGType.TOKCONSTFIRST)
					{
						tokenType = token2.TokenType;
					}
					if (!ValidateArgumentType(argType, ref token2))
					{
						token = new FormulaToken(PTGErrs.Value);
						break;
					}
					array[num2] = token2;
				}
			}
			if (token == null || token.TokenType != PTGType.ptgErr)
			{
				try
				{
					token = shapeSheetFunction.Evaluate(vgsPage, xamlUpdater, array);
					if (!ValidateArgumentType(c2, ref token))
					{
						token = null;
					}
					if (c2 == 'B')
					{
						token.TokenType = tokenType;
					}
				}
				catch (FormulaTokenException)
				{
					ULS.SendTraceTag(1647407723u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "Failed to evaluate the shape sheet function: {0}.", functionName);
					token = null;
				}
			}
			return token;
		}
	}

	private bool ProcessToken(XPathNavigator shapeInfoNavigator, string[] tokenString, FormulaReferences formulaRefs, XAMLUpdater xamlUpdater, ref Stack<FormulaToken> evaluationStack, ref bool labelInJump, ref string currentJumpLabelStr, int tokenIndex, string ptgValueStr, string ptgTypeAsStr, FormulaToken currentToken)
	{
		if (currentToken.IsRecalcReference())
		{
			if (!ProcessRecalcReference(shapeInfoNavigator, formulaRefs, xamlUpdater, evaluationStack, ptgValueStr))
			{
				return false;
			}
		}
		else if (currentToken.IsMultiDim())
		{
			ProcessMultiDim(evaluationStack, ptgValueStr, currentToken);
		}
		else if (currentToken.IsDataBinding())
		{
			if (!ProcessDataBinding(shapeInfoNavigator, evaluationStack, ptgValueStr))
			{
				return false;
			}
		}
		else if (currentToken.IsFunction())
		{
			if (!ProcessFunctionCall(tokenString, xamlUpdater, ref evaluationStack, tokenIndex, ptgValueStr, ptgTypeAsStr, currentToken))
			{
				return false;
			}
		}
		else if (currentToken.IsFlow())
		{
			if (ProcessFlow(evaluationStack, currentToken))
			{
				labelInJump = true;
				currentJumpLabelStr = ptgValueStr;
			}
		}
		else if (currentToken.TokenType == PTGType.ptgPushTop)
		{
			FormulaToken formulaToken = evaluationStack.Peek();
			if (formulaToken != null)
			{
				evaluationStack.Push(formulaToken);
			}
		}
		else if (currentToken.IsPop())
		{
			if (evaluationStack != null && evaluationStack.Count > 0)
			{
				evaluationStack.Pop();
			}
		}
		else if (currentToken.IsError())
		{
			currentToken.UpdateTokenError();
			evaluationStack.Push(currentToken);
		}
		else if (!currentToken.IsPunctuation())
		{
			evaluationStack.Push(currentToken);
		}
		return true;
	}

	private bool ProcessPTGElements(XPathNavigator shapeInfoNavigator, string[] tokenString, FormulaReferences formulaRefs, XAMLUpdater xamlUpdater)
	{
		ULS.SendTraceTag(1647601781u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering PTGFormula.ProcessPTGElements");
		if (tokenString == null)
		{
			return false;
		}
		Stack<FormulaToken> evaluationStack = new Stack<FormulaToken>();
		string delimiter = ":";
		bool labelInJump = false;
		string currentJumpLabelStr = "";
		int num = tokenString.Length;
		int num2 = 0;
		checked
		{
			while (num2 < num)
			{
				string text = tokenString[num2];
				if (text.Length > 0)
				{
					string[] array = Split(text, delimiter);
					if (array.Length <= 0)
					{
						num2++;
						continue;
					}
					string text3;
					string text2;
					if (array.Length == 1)
					{
						text2 = "";
						text3 = array[0];
					}
					else
					{
						text2 = array[0];
						text3 = array[1];
					}
					PTGType ptgType = unchecked((PTGType)Convert.ToInt32(text3, CultureInfo.InvariantCulture));
					text2 = text2.Trim('\'');
					text2 = text2.Trim('"');
					FormulaToken formulaToken = new FormulaToken(ptgType, text2);
					if (formulaToken.IsMissingArg())
					{
						formulaToken.TokenValue = 0;
					}
					if (labelInJump)
					{
						if (formulaToken.TokenType == PTGType.ptgJmpLabel && string.Compare(text2, currentJumpLabelStr, StringComparison.Ordinal) == 0)
						{
							currentJumpLabelStr = "";
							labelInJump = false;
						}
						num2++;
						continue;
					}
					if (!ProcessToken(shapeInfoNavigator, tokenString, formulaRefs, xamlUpdater, ref evaluationStack, ref labelInJump, ref currentJumpLabelStr, num2, text2, text3, formulaToken))
					{
						return false;
					}
				}
				num2++;
			}
			if (evaluationStack != null && evaluationStack.Count > 0)
			{
				evaluatedFormula = evaluationStack.Pop();
			}
			return true;
		}
	}

	private bool ProcessFunctionCall(string[] tokenString, XAMLUpdater xamlUpdater, ref Stack<FormulaToken> evaluationStack, int tokenIndex, string ptgValueStr, string ptgTypeAsStr, FormulaToken currentToken)
	{
		int numVarArgs = -1;
		string text = ptgTypeAsStr;
		if (!currentToken.IsOp())
		{
			text = ptgValueStr;
			char[] separator = new char[1] { ';' };
			string[] array = ptgValueStr.Split(separator);
			if (array.Length > 1)
			{
				numVarArgs = Convert.ToInt32(array[0], CultureInfo.InvariantCulture);
				text = array[1];
			}
			char[] trimChars = new char[2] { '(', ')' };
			text = text.TrimEnd(trimChars);
		}
		if (text.Equals("_DIV") && tokenIndex >= 2)
		{
			FormulaToken item = evaluationStack.Pop();
			FormulaToken numer = evaluationStack.Peek();
			evaluationStack.Push(item);
			FormulaToken.SetAdjustDivisionUnits(tokenString[checked(tokenIndex - 1)], numer);
		}
		else
		{
			FormulaToken.AdjustDivisionUnits = false;
		}
		FormulaToken formulaToken = CallFunction(text, numVarArgs, ref evaluationStack, xamlUpdater);
		if (formulaToken == null)
		{
			return false;
		}
		if (!formulaToken.IsNoOp())
		{
			evaluationStack.Push(formulaToken);
		}
		return true;
	}
}
