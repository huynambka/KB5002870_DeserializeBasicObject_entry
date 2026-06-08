using System.Workflow.ComponentModel;
using System.Xml;

namespace Microsoft.Office.Access.Server.Macro.Compiler;

internal class StatementGroupCompiler : AxlFragmentCompiler
{
	public override Activity CompileXmlChunk(AxlMacroCompilationContext context, XmlReader axlReader)
	{
		Activity activity = null;
		axlReader.ReadStartElement();
		StatementsFragmentCompiler statementsFragmentCompiler = (StatementsFragmentCompiler)AxlFragmentCompiler.GetFragmentCompiler(axlReader.Name);
		activity = statementsFragmentCompiler.CompileXmlChunk(context, axlReader);
		if (axlReader.NodeType == XmlNodeType.EndElement)
		{
			axlReader.ReadEndElement();
		}
		return activity;
	}
}
