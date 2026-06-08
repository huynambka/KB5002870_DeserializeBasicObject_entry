using System.Xml;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;
using Microsoft.Office.Access.Services.Expressions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Queries.Compiler;

internal sealed class GroupExpressionCompiler : BaseCompiler
{
	private const string CompilerNodeName = "GroupExpression";

	internal GroupExpressionCompiler()
		: base("GroupExpression")
	{
	}

	internal override void ExecuteCompilation(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, XmlReader xmlReader)
	{
		Expression expression = null;
		if (xmlReader.ReadToDescendant("Expression", "http://schemas.microsoft.com/office/accessservices/2010/12/application"))
		{
			expression = QueryUtilities.ParseExpression(xmlReader, queryObject.ReferenceResolver);
		}
		if (expression == null)
		{
			ULS.SendTraceTag(562056u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.High, "GroupExpressionCompiler.ExecuteCompilation: Expression in the group shouldn't be null.");
			throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
		}
		AddCalculatedGroup(queryObject, expression);
	}

	private static void AddCalculatedGroup(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, Expression expression)
	{
		QueryObjectGroupCalculated queryObjectGroupCalculated = null;
		queryObjectGroupCalculated = new QueryObjectGroupCalculated(expression);
		queryObject.Groups.Add(queryObjectGroupCalculated);
	}
}
