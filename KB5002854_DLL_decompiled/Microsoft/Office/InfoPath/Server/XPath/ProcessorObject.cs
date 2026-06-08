using System.IO;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal class ProcessorObject : XsltContext
{
	internal enum ExecutionMode
	{
		Xsl,
		Calculations
	}

	private XPathNavigator _current;

	private ExecutionMode _mode;

	internal XPathNavigator Current
	{
		get
		{
			return _current;
		}
		set
		{
			_current = value.Clone();
		}
	}

	internal ExecutionMode Mode
	{
		get
		{
			return _mode;
		}
		set
		{
			_mode = value;
		}
	}

	public override bool Whitespace => true;

	internal ProcessorObject(NameTable table)
		: base(table)
	{
	}

	internal ProcessorObject Clone()
	{
		ProcessorObject processorObject = null;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			XmlNamespaceManagerSerializer xmlNamespaceManagerSerializer = new XmlNamespaceManagerSerializer(this);
			EnhancedBinaryWriter enhancedBinaryWriter = new EnhancedBinaryWriter(memoryStream);
			((IBinarySerializable)xmlNamespaceManagerSerializer).Serialize(enhancedBinaryWriter);
			enhancedBinaryWriter.Flush();
			memoryStream.Seek(0L, SeekOrigin.Begin);
			EnhancedBinaryReader reader = new EnhancedBinaryReader(memoryStream);
			xmlNamespaceManagerSerializer = new XmlNamespaceManagerSerializer(reader, isProcessorObject: true);
			processorObject = (ProcessorObject)xmlNamespaceManagerSerializer.NamespaceManager;
		}
		processorObject.Mode = Mode;
		if (Current != null)
		{
			processorObject.Current = Current.Clone();
		}
		return processorObject;
	}

	public override IXsltContextFunction ResolveFunction(string prefix, string name, XPathResultType[] ArgTypes)
	{
		string namespaceUri = LookupNamespace(prefix);
		return ExtensionObjects.FindExtentionFunction(namespaceUri, name);
	}

	public override IXsltContextVariable ResolveVariable(string prefix, string name)
	{
		return new ProcessorVariable();
	}

	public override bool PreserveWhitespace(XPathNavigator node)
	{
		return true;
	}

	public override int CompareDocument(string baseUri, string nextbaseUri)
	{
		return -1;
	}
}
