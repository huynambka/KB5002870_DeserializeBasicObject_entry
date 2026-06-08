using System.Xml;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Query.Compiler;

internal sealed class RestrictionCompiler : BaseCompiler
{
	private const string CompilerNodeName = "Restriction";

	internal RestrictionCompiler()
		: base("Restriction")
	{
	}

	internal override void ExecuteCompilation(CompilerContext context, QueryObject queryObject, XmlReader xmlReader)
	{
		string text = xmlReader.ReadString();
		if (!string.IsNullOrEmpty(text))
		{
			text = text.Trim();
			object result = null;
			if (!AbstractSyntaxTreeNode.CreateTree(CompilerContext.AstFunctions, 0, text, context.AstIndexer, out result))
			{
				ULS.SendTraceTag(1953592169u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "RestrictionCompiler.ExecuteCompilation: Failed to parse restriction into an AST.");
				throw new QueryException(AccessServerMessageId.QueryException_InvalidRestrictionExpression, text);
			}
			if (!(result is AbstractSyntaxTreeNode astNode))
			{
				ULS.SendTraceTag(1953592170u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "RestrictionCompiler.Compile: ExecuteCompilation to cast restriction into an AST.");
				throw new QueryException(AccessServerMessageId.QueryException_InvalidRestrictionExpression, text);
			}
			queryObject.Restriction.Add(astNode);
		}
	}
}
