using System.CodeDom;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.Access.Server.Quickflow.Compiler;

internal class CommentCompiler : QuickflowCompilerBase
{
	public override List<CodeStatement> CompileXmlChunk(XmlReader axlReader, QuickflowCompilationContext compilationContext)
	{
		axlReader.ReadOuterXml();
		return null;
	}
}
