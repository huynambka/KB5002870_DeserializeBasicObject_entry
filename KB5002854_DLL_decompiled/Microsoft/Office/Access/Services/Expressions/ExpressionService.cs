using System.Xml;
using System.Xml.Linq;

namespace Microsoft.Office.Access.Services.Expressions;

internal static class ExpressionService
{
	public static Expression ReadAxl(XElement expressionElement, ExpressionContexts contexts, IExpressionResolver resolver)
	{
		ExpressionAxlReader expressionAxlReader = new ExpressionAxlReader(contexts, resolver);
		return expressionAxlReader.Parse(expressionElement);
	}

	public static Expression ReadAxl(XmlReader reader, ExpressionContexts contexts, IExpressionResolver resolver)
	{
		Expression result;
		using (XmlReader reader2 = reader.ReadSubtree())
		{
			XElement expressionElement = XElement.Load(reader2);
			result = ReadAxl(expressionElement, contexts, resolver);
		}
		reader.ReadEndElement();
		return result;
	}

	public static string GetNameFromAxl(XElement expression)
	{
		return ExpressionAxlReader.GetName(expression);
	}

	public static string SerializeAxlToScript(XElement expression)
	{
		return ExpressionAxlReader.SerializeAxlToScript(expression);
	}
}
