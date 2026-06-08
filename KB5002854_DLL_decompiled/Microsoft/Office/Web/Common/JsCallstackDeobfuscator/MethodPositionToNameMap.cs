using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal class MethodPositionToNameMap : IMethodPositionToNameMap, IXmlDocumentParser
{
	public const string RootName = "AjaxMinMap";

	private string _logPrefix;

	private readonly List<AjaxMinMapMethodEntry> _methods;

	public MethodPositionToNameMap()
	{
		_methods = new List<AjaxMinMapMethodEntry>();
	}

	public bool TryGetObfuscatedNamesFromPosition(int lineNumber, int column, out IReadOnlyList<string> obfuscatedNames)
	{
		foreach (AjaxMinMapMethodEntry method in _methods)
		{
			if (method.ContainsPosition(lineNumber, column))
			{
				obfuscatedNames = method.ObfuscatedNames;
				return true;
			}
		}
		obfuscatedNames = null;
		return false;
	}

	public bool Parse(IXmlDocumentLoader documentLoader)
	{
		_logPrefix = documentLoader.LogPrefix;
		if (documentLoader.TryLoad("AjaxMinMap", out var root))
		{
			foreach (XmlNode childNode in root.ChildNodes)
			{
				AjaxMinMapMethodEntry ajaxMinMapMethodEntry = new AjaxMinMapMethodEntry(_logPrefix);
				if (ajaxMinMapMethodEntry.TryParseFromXmlNode(childNode))
				{
					_methods.Add(ajaxMinMapMethodEntry);
				}
			}
		}
		return _methods.Count > 0;
	}
}
