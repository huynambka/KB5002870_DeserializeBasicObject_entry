using System.Workflow.ComponentModel;
using System.Xml;

namespace Microsoft.Office.Access.Server.Macro.Compiler;

internal class CommentCompiler : AxlFragmentCompiler
{
	public override Activity CompileXmlChunk(AxlMacroCompilationContext context, XmlReader axlReader)
	{
		axlReader.ReadOuterXml();
		return null;
	}
}
