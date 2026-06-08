using System;
using System.Xml;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;

namespace Microsoft.Office.Access.Services.Design.Queries.Compiler;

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

	internal abstract void ExecuteCompilation(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, XmlReader xmlReader);
}
