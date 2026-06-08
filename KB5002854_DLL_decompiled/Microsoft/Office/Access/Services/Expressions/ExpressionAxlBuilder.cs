using System;
using System.Xml.Linq;

namespace Microsoft.Office.Access.Services.Expressions;

internal static class ExpressionAxlBuilder
{
	private const string EqualsOperatorName = "=";

	private const string NotEqualsOperatorName = "<>";

	private const string GreaterThanOperatorName = ">";

	private const string LessThanOperatorName = "<";

	private const string AndFunctionName = "And";

	private const string IsNullFunctionName = "IsNull";

	private const string OrFunctionName = "Or";

	private const string UpdateOperatorName = "Update";

	private const string ContainsOperatorName = "Like";

	private const string NotOperatorName = "Not";

	public static XElement NullLiteral()
	{
		return Literal(ExpressionAxlReader.AxlNames.NullLiteral, null, null);
	}

	public static XElement StringLiteral(string value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		return Literal(ExpressionAxlReader.AxlNames.StringLiteral, ExpressionAxlReader.AxlNames.Value, value);
	}

	public static XElement OperandXElement(string stringValue, bool isField)
	{
		if (!isField)
		{
			return StringLiteral(stringValue);
		}
		return Identifier(stringValue);
	}

	public static XElement IdentifierWithWildcard(string identifier)
	{
		return FunctionCall("Concat", OperandXElement("%", isField: false), OperandXElement(identifier, isField: true), OperandXElement("%", isField: false));
	}

	public static XElement BitLiteral(bool value)
	{
		return Literal(ExpressionAxlReader.AxlNames.BitLiteral, ExpressionAxlReader.AxlNames.Value, value ? 1 : 0);
	}

	public static XElement Identifier(string identifier)
	{
		return Literal(ExpressionAxlReader.AxlNames.Identifier, ExpressionAxlReader.AxlNames.Name, identifier);
	}

	public static XElement FunctionCall(string functionName, params XElement[] arguments)
	{
		XElement xElement = ExpressionElement(ExpressionAxlReader.AxlNames.FunctionCall);
		xElement.SetAttributeValue(ExpressionAxlReader.AxlNames.Name, functionName);
		int num = 0;
		foreach (XElement xElement2 in arguments)
		{
			xElement.Add(xElement2);
			xElement2.SetAttributeValue(ExpressionAxlReader.AxlNames.Index, num);
			num++;
		}
		return xElement;
	}

	public static XElement CreateTopLevelExpressionElement(XElement expression, string aceExpression = null)
	{
		return ExpressionElement(ExpressionAxlReader.AxlNames.Expression, ExpressionElement(ExpressionAxlReader.AxlNames.Original, aceExpression), expression);
	}

	public static XElement AndCondition(XElement expression1, XElement expression2)
	{
		return FunctionCall("And", expression1, expression2);
	}

	public static XElement NotCondition(XElement expression)
	{
		return FunctionCall("Not", expression);
	}

	public static XElement OrCondition(XElement expression1, XElement expression2)
	{
		return FunctionCall("Or", expression1, expression2);
	}

	public static XElement EqualityTest(string identifier, string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			return NonNullEqualityTest(Identifier(identifier), StringLiteral(value));
		}
		return IsNullOrEmptyTest(Identifier(identifier));
	}

	public static XElement EqualityTest(string identifier, bool value)
	{
		return FunctionCall("=", Identifier(identifier), BitLiteral(value));
	}

	public static XElement NonEqualityTest(string identifier, string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			return NonNullNonEqualityTest(Identifier(identifier), StringLiteral(value));
		}
		return IsNonNullNorEmptyTest(Identifier(identifier));
	}

	public static XElement GreaterThanTest(XElement left, XElement right)
	{
		return FunctionCall(">", left, right);
	}

	public static XElement LessThanTest(XElement left, XElement right)
	{
		return FunctionCall("<", left, right);
	}

	public static XElement IsBeforeTest(XElement left, XElement right)
	{
		return LessThanTest(left, right);
	}

	public static XElement IsAfterTest(XElement left, XElement right)
	{
		return GreaterThanTest(left, right);
	}

	public static XElement ContainsTest(XElement left, XElement right)
	{
		return FunctionCall("Like", left, right);
	}

	public static XElement NotContainsTest(XElement left, XElement right)
	{
		return NotCondition(ContainsTest(left, right));
	}

	public static XElement IsChangedTest(XElement left)
	{
		return FunctionCall("Update", left);
	}

	private static XElement ExpressionElement(XName expressionElementName, params object[] content)
	{
		return new XElement(expressionElementName, content);
	}

	private static XAttribute ExpressionAttribute(XName expressionAttributeName, object value)
	{
		return new XAttribute(expressionAttributeName, value);
	}

	private static XElement Literal(XName elementName, XName attributeName, object attributeValue)
	{
		return ExpressionElement(elementName, (attributeName != null) ? ExpressionAttribute(attributeName, attributeValue) : null);
	}

	public static XElement NonNullEqualityTest(XElement left, XElement right)
	{
		return FunctionCall("=", left, right);
	}

	public static XElement NonNullNonEqualityTest(XElement left, XElement right)
	{
		return FunctionCall("<>", left, right);
	}

	public static XElement IsNullOrEmptyTest(XElement left)
	{
		return OrCondition(FunctionCall("IsNull", left), NonNullEqualityTest(left, StringLiteral(string.Empty)));
	}

	public static XElement IsNonNullNorEmptyTest(XElement left)
	{
		return AndCondition(NotCondition(FunctionCall("IsNull", left)), NonNullNonEqualityTest(left, StringLiteral(string.Empty)));
	}
}
