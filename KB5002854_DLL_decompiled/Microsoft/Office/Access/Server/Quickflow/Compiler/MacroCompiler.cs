using System.CodeDom;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.Access.Server.Quickflow.Compiler;

internal class MacroCompiler : QuickflowCompilerBase
{
	public override List<CodeStatement> CompileXmlChunk(XmlReader axlReader, QuickflowCompilationContext compilationContext)
	{
		List<CodeStatement> result = null;
		XmlReader xmlReader = null;
		try
		{
			xmlReader = axlReader.ReadSubtree();
			xmlReader.ReadStartElement();
			while (xmlReader.NodeType == XmlNodeType.Element)
			{
				result = QuickflowCompilerBase.QuickflowCompilers[xmlReader.Name].CompileXmlChunk(xmlReader, compilationContext);
			}
		}
		finally
		{
			xmlReader?.Close();
		}
		axlReader.ReadEndElement();
		return result;
	}
}
