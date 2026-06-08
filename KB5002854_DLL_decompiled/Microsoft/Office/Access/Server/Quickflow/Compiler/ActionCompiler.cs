using System.CodeDom;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Access.Server.Macro.Compiler;

namespace Microsoft.Office.Access.Server.Quickflow.Compiler;

internal class ActionCompiler : QuickflowCompilerBase
{
	public override List<CodeStatement> CompileXmlChunk(XmlReader axlReader, QuickflowCompilationContext compilationContext)
	{
		string attribute = axlReader.GetAttribute("Name");
		Dictionary<string, string> arguments = ActionFragmentCompiler.ReadActionArguments(axlReader);
		if (axlReader.NodeType == XmlNodeType.EndElement)
		{
			axlReader.ReadEndElement();
		}
		ActionCompilerBase.ActionCompilers[attribute].EnsureArgumentsAreValid(arguments);
		CodeStatement item = ActionCompilerBase.ActionCompilers[attribute].CompileAction(compilationContext, arguments);
		List<CodeStatement> list = new List<CodeStatement>(1);
		list.Add(item);
		return list;
	}
}
