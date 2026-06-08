using System;
using System.Xml;

namespace Microsoft.Office.Access.Server.Query.Compiler;

internal abstract class BaseCompiler
{
	private string m_nodeName;

	internal string NodeName => m_nodeName;

	internal BaseCompiler(string nodeName)
	{
		if (string.IsNullOrEmpty(nodeName))
		{
			throw new ArgumentNullException("nodeName");
		}
		m_nodeName = nodeName;
	}

	internal abstract void ExecuteCompilation(CompilerContext context, QueryObject queryObject, XmlReader xmlReader);
}
