using System;
using System.Globalization;
using System.Text;
using Microsoft.Office.Project.Server.BusinessLayer.Formula;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ConvertToFormula
{
	private class ParseTree
	{
		public string Expression;

		public string TruePart;

		public ParseTree FalsePart;

		private static string ToStringExpression(ParseTree parseTree, int propID, int fieldType)
		{
			string expression = parseTree.Expression;
			if (!CustomFields.IsDateField(fieldType))
			{
				expression = ((fieldType != 21) ? expression.Replace("{0}", "[MSPJ" + propID + "]") : expression.Replace("{0}", "UCase( [MSPJ" + propID + "] )"));
			}
			else
			{
				expression = expression.Replace("{0}", "[MSPJ" + propID + "]");
				expression = expression.Replace("{1}", "Int( [MSPJ" + propID + "] )");
			}
			return "IIf(" + expression + "," + parseTree.TruePart + ",";
		}

		public string ToString(int propID, int fieldType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			ParseTree parseTree = this;
			stringBuilder.Append(ToStringExpression(parseTree, propID, fieldType));
			while (parseTree.FalsePart != null)
			{
				parseTree = parseTree.FalsePart;
				stringBuilder.Append(ToStringExpression(parseTree, propID, fieldType));
			}
			stringBuilder.Append(0);
			parseTree = this;
			stringBuilder.Append(")");
			while (parseTree.FalsePart != null)
			{
				parseTree = parseTree.FalsePart;
				stringBuilder.Append(")");
			}
			return stringBuilder.ToString();
		}
	}

	private int _propID;

	private int _index;

	private string _formula;

	private bool _hasError;

	private static string AddGIConstant(string token)
	{
		return "GIConstant(\t" + token + "\t)";
	}

	private string ConvertExpression(string expression, int fieldType)
	{
		string[] array = expression.Split('\t');
		int num = 0;
		bool flag = true;
		if (array == null || array.Length < 1)
		{
			_hasError = true;
			return "";
		}
		bool flag2 = false;
		if (array[0] == "ANY")
		{
			flag2 = true;
		}
		else if (array.Length < 2)
		{
			array = new string[2]
			{
				array[0],
				string.Empty
			};
		}
		object tokenValue = num;
		object tokenValue2 = num;
		int replaceMode = 0;
		if (!flag2)
		{
			if (array[0] != "Between" && array[0] != "NotBetween")
			{
				flag = ReadGraphicalIndicatorConstant(array[1], fieldType, out tokenValue, ref replaceMode);
			}
			else
			{
				string[] array2 = array[1].Split(',');
				flag = ReadGraphicalIndicatorConstant(array2[0], fieldType, out tokenValue, ref replaceMode);
				if (flag != ReadGraphicalIndicatorConstant(array2[1], fieldType, out tokenValue2, ref replaceMode))
				{
					throw new FormulaException("Invalid Graphical Indicator constant!");
				}
			}
		}
		switch (array[0])
		{
		case "==":
			expression = ((!flag) ? ("StrComp({" + replaceMode + "}," + tokenValue.ToString() + ") = 0") : ("{" + replaceMode + "} = " + tokenValue.ToString()));
			break;
		case "!=":
			expression = ((!flag) ? ("StrComp({" + replaceMode + "}," + tokenValue.ToString() + ") <> 0") : ("{" + replaceMode + "} <> " + tokenValue.ToString()));
			break;
		case ">":
			expression = ((!flag) ? ("StrComp({" + replaceMode + "}," + tokenValue.ToString() + ") = 1") : ("{" + replaceMode + "} > " + tokenValue.ToString()));
			break;
		case ">=":
			expression = ((!flag) ? ("(StrComp({" + replaceMode + "}," + tokenValue.ToString() + ") = 1) OR (StrComp({" + replaceMode + "}," + tokenValue.ToString() + ") = 0)") : ("({" + replaceMode + "} > " + tokenValue.ToString() + " OR {" + replaceMode + "} = " + tokenValue.ToString() + ")"));
			break;
		case "<":
			expression = ((!flag) ? ("StrComp({" + replaceMode + "}," + tokenValue.ToString() + ",1) = -1") : ("{" + replaceMode + "} < " + tokenValue.ToString()));
			break;
		case "<=":
			expression = ((!flag) ? ("(StrComp({" + replaceMode + "}," + tokenValue.ToString() + ") = -1) OR (StrComp({" + replaceMode + "}," + tokenValue.ToString() + ") = 0)") : ("({" + replaceMode + "} < " + tokenValue.ToString() + " OR {" + replaceMode + "} = " + tokenValue.ToString() + ")"));
			break;
		case "Between":
			expression = ((!flag) ? ("((StrComp({" + replaceMode + "}," + tokenValue.ToString() + ") = 1) OR (StrComp({" + replaceMode + "}," + tokenValue.ToString() + ") = 0)) AND ((StrComp({" + replaceMode + "}," + tokenValue2.ToString() + ") = -1) OR (StrComp({" + replaceMode + "}," + tokenValue2.ToString() + ") = 0))") : ("(({" + replaceMode + "} > " + tokenValue.ToString() + " OR {" + replaceMode + "} = " + tokenValue.ToString() + ") AND ({" + replaceMode + "} < " + tokenValue2.ToString() + " OR {" + replaceMode + "} = " + tokenValue2.ToString() + "))"));
			break;
		case "NotBetween":
			expression = ((!flag) ? ("(StrComp({" + replaceMode + "}," + tokenValue.ToString() + ") = -1) OR (StrComp({" + replaceMode + "}," + tokenValue2.ToString() + ") = 1) ") : ("({" + replaceMode + "} < " + tokenValue.ToString() + " OR {" + replaceMode + "} > " + tokenValue2.ToString() + ")"));
			break;
		case "Contains":
			expression = "(InStr(1, {" + replaceMode + "}, " + tokenValue.ToString() + ", 1) <> 0)";
			break;
		case "DoesntContain":
			expression = "(InStr(1, {" + replaceMode + "}, " + tokenValue.ToString() + ", 1) = 0)";
			break;
		case "ContainsExactly":
			expression = "{" + replaceMode + "} = " + tokenValue.ToString();
			break;
		case "ANY":
			expression = "1";
			break;
		default:
			_hasError = true;
			return "";
		}
		return expression;
	}

	private static bool ReadGraphicalIndicatorConstant(string giConstant, int fieldType, out object tokenValue, ref int replaceMode)
	{
		if (!string.IsNullOrEmpty(giConstant) && giConstant[0] == '[')
		{
			if (CustomFields.IsDateField(fieldType))
			{
				tokenValue = "Int(" + giConstant + ")";
				replaceMode = 1;
			}
			else if (fieldType == 21)
			{
				tokenValue = "UCase(" + giConstant + ")";
			}
			else
			{
				tokenValue = giConstant;
			}
			return fieldType != 21;
		}
		bool flag = false;
		tokenValue = null;
		int result;
		switch (fieldType)
		{
		case 15:
		{
			flag = double.TryParse(giConstant, out var result2);
			if (!flag)
			{
				throw new FormulaException(string.Format(CultureInfo.InvariantCulture, "Invalid Graphical Indicator constant for Number Type! {0}", new object[1] { giConstant }));
			}
			tokenValue = result2;
			break;
		}
		case 9:
			flag = int.TryParse(giConstant, NumberStyles.Integer, null, out result);
			if (!flag)
			{
				throw new FormulaException(string.Format(CultureInfo.InvariantCulture, "Invalid Graphical Indicator constant for Cost Type! {0}", new object[1] { giConstant }));
			}
			tokenValue = (decimal)result / 100m;
			break;
		case 4:
		case 27:
		case 57:
		{
			DateTime value = DateTime.Parse(giConstant, CultureInfo.InvariantCulture);
			if (value.Equals(value.Date))
			{
				replaceMode = 1;
			}
			tokenValue = FormulaConvert.ToNumber(value);
			flag = true;
			break;
		}
		case 6:
		{
			if (!giConstant.StartsWith("PT", StringComparison.Ordinal))
			{
				throw new FormulaException(string.Format(CultureInfo.InvariantCulture, "Invalid Graphical Indicator constant for Duration Type! {0}", new object[1] { giConstant }));
			}
			string[] array = giConstant.Substring(2).Split("HMS".ToCharArray());
			tokenValue = int.Parse(array[0], CultureInfo.InvariantCulture) * 60 + int.Parse(array[1], CultureInfo.InvariantCulture);
			flag = true;
			break;
		}
		case 17:
			flag = int.TryParse(giConstant, NumberStyles.Integer, null, out result);
			if (!flag || result < 0 || result > 1)
			{
				throw new FormulaException(string.Format(CultureInfo.InvariantCulture, "Invalid Graphical Indicator constant for Flag Type! {0}", new object[1] { giConstant }));
			}
			tokenValue = -result;
			break;
		case 21:
			tokenValue = AddGIConstant(giConstant.ToUpperInvariant());
			break;
		}
		return flag;
	}

	private string MatchExpression(bool matchConstant, int fieldType)
	{
		string text = "";
		Match('[');
		if (!_hasError)
		{
			int i = _index;
			int num = 0;
			for (; i < _formula.Length; i++)
			{
				if (num < 0)
				{
					break;
				}
				if (_formula[i] == '[')
				{
					num++;
				}
				else if (_formula[i] == ']')
				{
					num--;
				}
			}
			i--;
			if (num >= 0)
			{
				_hasError = true;
			}
			else
			{
				text = _formula.Substring(_index, i - _index);
				text = text.Trim();
				if (!matchConstant)
				{
					text = ConvertExpression(text, fieldType);
				}
				_index = i;
			}
		}
		Match(']');
		return text;
	}

	private void Match(char match)
	{
		if (_index >= _formula.Length)
		{
			_hasError = true;
		}
		if (!_hasError)
		{
			if (_formula[_index] == match)
			{
				_index++;
			}
			else
			{
				_hasError = true;
			}
		}
	}

	public string ToFormula(int propID, string formula, int fieldType)
	{
		ParseTree parseTree = new ParseTree();
		ParseTree parseTree2 = parseTree;
		_formula = formula;
		_propID = propID;
		_index = 0;
		_hasError = false;
		Match('[');
		parseTree2.Expression = MatchExpression(matchConstant: false, fieldType);
		parseTree2.TruePart = MatchExpression(matchConstant: true, fieldType);
		Match(']');
		while (!_hasError && _index < formula.Length)
		{
			parseTree2.FalsePart = new ParseTree();
			parseTree2 = parseTree2.FalsePart;
			Match('[');
			parseTree2.Expression = MatchExpression(matchConstant: false, fieldType);
			parseTree2.TruePart = MatchExpression(matchConstant: true, fieldType);
			Match(']');
		}
		if (_hasError)
		{
			throw new FormulaException(string.Format(CultureInfo.InvariantCulture, "Error in graphical indicator formula. PropID: {0} - Graphical Indicator: {1}", new object[2] { propID, formula }));
		}
		return parseTree.ToString(_propID, fieldType);
	}
}
