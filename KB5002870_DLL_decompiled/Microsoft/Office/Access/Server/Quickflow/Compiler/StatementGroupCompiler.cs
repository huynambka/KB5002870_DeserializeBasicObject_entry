using System.CodeDom;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.Access.Server.Quickflow.Compiler;

internal class StatementGroupCompiler : QuickflowCompilerBase
{
	public override List<CodeStatement> CompileXmlChunk(XmlReader axlReader, QuickflowCompilationContext compilationContext)
	{
		List<CodeStatement> list = null;
		axlReader.ReadStartElement();
		StatementsCompiler statementsCompiler = (StatementsCompiler)QuickflowCompilerBase.QuickflowCompilers[axlReader.Name];
		list = statementsCompiler.CompileXmlChunk(axlReader, compilationContext);
		if (axlReader.NodeType == XmlNodeType.EndElement)
		{
			axlReader.ReadEndElement();
		}
		return list;
	}
}
