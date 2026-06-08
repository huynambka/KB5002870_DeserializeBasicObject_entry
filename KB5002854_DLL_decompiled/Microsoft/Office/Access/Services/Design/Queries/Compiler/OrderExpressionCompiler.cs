using System;
using System.Xml;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;
using Microsoft.Office.Access.Services.Expressions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Queries.Compiler;

internal sealed class OrderExpressionCompiler : BaseCompiler
{
	private const string CompilerNodeName = "OrderExpression";

	internal OrderExpressionCompiler()
		: base("OrderExpression")
	{
	}

	internal override void ExecuteCompilation(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, XmlReader xmlReader)
	{
		string axlAttribute = QueryUtilities.GetAxlAttribute(xmlReader, "Direction");
		Expression expression = null;
		bool flag = true;
		string text = null;
		XmlReader xmlReader2 = null;
		try
		{
			if (xmlReader.ReadToDescendant("Expression", "http://schemas.microsoft.com/office/accessservices/2010/12/application"))
			{
				text = xmlReader.ReadOuterXml();
				xmlReader2 = Axl.CreateAxlReader(text, validate: false);
				xmlReader2.Read();
				expression = QueryUtilities.ParseExpression(xmlReader2, queryObject.ReferenceResolver);
			}
			if (expression == null)
			{
				ULS.SendTraceTag(562058u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.High, "OrderExpressionCompiler.ExecuteCompilation: Expression in the order shouldn't be null.");
				throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
			}
			if (!string.IsNullOrEmpty(axlAttribute) && string.Equals(axlAttribute, "Descending", StringComparison.OrdinalIgnoreCase))
			{
				flag = false;
			}
			AddCalculatedOrder(queryObject, expression, text, flag);
		}
		catch
		{
			throw;
		}
		finally
		{
			xmlReader2?.Close();
		}
	}

	private static void AddCalculatedOrder(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, Expression expression, string expressionAxl, bool ascending)
	{
		QueryObjectOutputCalculated queryObjectOutputCalculated = queryObject.Outputs.FindCalculatedOutput(expression);
		if (queryObjectOutputCalculated == null)
		{
			queryObjectOutputCalculated = new QueryObjectOutputCalculated(expression);
		}
		queryObject.Ordering.Add(new QueryObjectOrder(queryObjectOutputCalculated, expressionAxl, ascending));
	}
}
