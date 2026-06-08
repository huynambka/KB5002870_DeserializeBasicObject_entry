using System.CodeDom;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.Access.Server.Quickflow.Compiler;

internal class StatementsCompiler : QuickflowCompilerBase
{
	public override List<CodeStatement> CompileXmlChunk(XmlReader axlReader, QuickflowCompilationContext compilationContext)
	{
		List<CodeStatement> list = new List<CodeStatement>();
		XmlReader xmlReader = null;
		try
		{
			if (axlReader.NodeType == XmlNodeType.Element)
			{
				xmlReader = axlReader.ReadSubtree();
				xmlReader.ReadStartElement();
				while (xmlReader.NodeType == XmlNodeType.Element)
				{
					string name = xmlReader.Name;
					List<CodeStatement> list2 = QuickflowCompilerBase.QuickflowCompilers[name].CompileXmlChunk(xmlReader, compilationContext);
					if (list2 == null)
					{
						continue;
					}
					foreach (CodeStatement item in list2)
					{
						list.Add(item);
					}
				}
			}
		}
		finally
		{
			xmlReader?.Close();
		}
		axlReader.Read();
		return list;
	}
}
