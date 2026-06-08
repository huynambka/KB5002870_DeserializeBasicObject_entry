using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;

namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal class ObfuscatedMethodNamesMap : IObfuscatedMethodNamesMap, IXmlDocumentParser
{
	private sealed class Type : ObfuscatedElement
	{
		protected override string NodeName => "Type";

		public string Namespace { get; private set; }

		public Type(string logPrefix)
			: base(logPrefix)
		{
		}

		protected override IEnumerable<string> RequiredAttributeNames()
		{
			return base.RequiredAttributeNames().Concat(new string[1] { "ParentTypeOrNamespace" });
		}

		protected override void SetValues(XmlAttributeCollection attributes)
		{
			base.SetValues(attributes);
			Namespace = attributes["ParentTypeOrNamespace"].Value;
		}
	}

	private sealed class Method : ObfuscatedElement
	{
		protected override string NodeName => "Method";

		public bool IsStatic { get; private set; }

		public Method(string logPrefix)
			: base(logPrefix)
		{
		}

		public override bool TryParseFromXmlNode(XmlNode node)
		{
			if (base.TryParseFromXmlNode(node))
			{
				return node.Attributes["SourceFile"] != null;
			}
			return false;
		}

		protected override void SetValues(XmlAttributeCollection attributes)
		{
			base.SetValues(attributes);
			if (attributes["Static"] != null)
			{
				IsStatic = Convert.ToBoolean(attributes["Static"].Value);
			}
		}
	}

	private abstract class ObfuscatedElement
	{
		private readonly string _logPrefix;

		protected abstract string NodeName { get; }

		public string CSharpName { get; private set; }

		public string JavascriptName { get; private set; }

		protected ObfuscatedElement(string logPrefix)
		{
			_logPrefix = logPrefix;
		}

		public virtual bool TryParseFromXmlNode(XmlNode node)
		{
			if (!node.ValidateElementNode(_logPrefix, NodeName, RequiredAttributeNames()))
			{
				return false;
			}
			SetValues(node.Attributes);
			return true;
		}

		protected virtual IEnumerable<string> RequiredAttributeNames()
		{
			return new string[2] { "Name", "GeneratedName" };
		}

		protected virtual void SetValues(XmlAttributeCollection attributes)
		{
			CSharpName = attributes["Name"].Value;
			JavascriptName = attributes["GeneratedName"].Value;
		}
	}

	public const string RootName = "Map";

	public const string NamespaceXmlAttributeName = "ParentTypeOrNamespace";

	public const string CSharpNameXmlAttributeName = "Name";

	public const string JavascriptNameXmlAttributeName = "GeneratedName";

	public const string SourceFileXmlAttributeName = "SourceFile";

	public const string IsStaticXmlAttributeName = "Static";

	private string _logPrefix;

	private readonly Dictionary<string, string> _methodNameMap;

	public ObfuscatedMethodNamesMap()
	{
		_methodNameMap = new Dictionary<string, string>(StringComparer.Ordinal);
	}

	public bool TryGetDeobfuscatedName(string obfuscatedName, out string deobfuscatedName)
	{
		return _methodNameMap.TryGetValue(obfuscatedName, out deobfuscatedName);
	}

	public bool Parse(IXmlDocumentLoader documentLoader)
	{
		_logPrefix = documentLoader.LogPrefix;
		if (documentLoader.TryLoad("Map", out var root))
		{
			foreach (XmlNode childNode in root.ChildNodes)
			{
				ProcessTypeElement(childNode);
			}
		}
		return _methodNameMap.Count > 0;
	}

	private void ProcessTypeElement(XmlNode node)
	{
		Type type = new Type(_logPrefix);
		if (!type.TryParseFromXmlNode(node))
		{
			return;
		}
		foreach (XmlNode childNode in node.ChildNodes)
		{
			Method method = new Method(_logPrefix + " - " + type.JavascriptName);
			if (method.TryParseFromXmlNode(childNode))
			{
				AddMethod(type, method);
			}
		}
	}

	private void AddMethod(Type type, Method method)
	{
		string fullJavascriptName = GetFullJavascriptName(type, method);
		string fullCSharpName = GetFullCSharpName(type, method);
		if (_methodNameMap.ContainsKey(fullJavascriptName) && _methodNameMap[fullJavascriptName] != fullCSharpName)
		{
			Log.ShipAssertTag(6099715u, (LogCategory)385, false, "{0} Javascript full name appears multiple times [JavascriptName: {1}]", _logPrefix, fullJavascriptName);
		}
		else
		{
			_methodNameMap[fullJavascriptName] = fullCSharpName;
		}
	}

	private string GetFullJavascriptName(Type type, Method method)
	{
		if (method.CSharpName == ".ctor")
		{
			return type.JavascriptName;
		}
		if (method.IsStatic)
		{
			return type.JavascriptName + "." + method.JavascriptName;
		}
		return type.JavascriptName + ".prototype." + method.JavascriptName;
	}

	private string GetFullCSharpName(Type type, Method method)
	{
		string text = (method.CSharpName.StartsWith(".", StringComparison.Ordinal) ? "" : ".");
		return type.Namespace + "." + type.CSharpName + text + method.CSharpName;
	}
}
