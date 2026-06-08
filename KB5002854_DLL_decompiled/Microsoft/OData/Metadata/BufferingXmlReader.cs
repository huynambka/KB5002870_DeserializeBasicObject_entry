using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Xml;

namespace Microsoft.OData.Metadata;

internal sealed class BufferingXmlReader : XmlReader, IXmlLineInfo
{
	private sealed class BufferedNode
	{
		private LinkedList<BufferedNode> attributeNodes;

		internal XmlNodeType NodeType { get; private set; }

		internal string NamespaceUri { get; private set; }

		internal string LocalName { get; private set; }

		internal string Prefix { get; private set; }

		internal string Value { get; private set; }

		internal int Depth { get; private set; }

		internal bool IsEmptyElement { get; private set; }

		internal LinkedList<BufferedNode> AttributeNodes
		{
			get
			{
				if (NodeType == XmlNodeType.Element && attributeNodes == null)
				{
					attributeNodes = new LinkedList<BufferedNode>();
				}
				return attributeNodes;
			}
		}

		internal BufferedNode(XmlReader reader)
		{
			NodeType = reader.NodeType;
			NamespaceUri = reader.NamespaceURI;
			LocalName = reader.LocalName;
			Prefix = reader.Prefix;
			Value = reader.Value;
			Depth = reader.Depth;
			IsEmptyElement = reader.IsEmptyElement;
		}

		internal BufferedNode(string value, int depth, XmlNameTable nametable)
		{
			string text = nametable.Add(string.Empty);
			NodeType = XmlNodeType.Text;
			NamespaceUri = text;
			LocalName = text;
			Prefix = text;
			Value = value;
			Depth = depth + 1;
			IsEmptyElement = false;
		}

		private BufferedNode(string emptyString)
		{
			NodeType = XmlNodeType.None;
			NamespaceUri = emptyString;
			LocalName = emptyString;
			Prefix = emptyString;
			Value = emptyString;
		}

		internal static BufferedNode CreateEndOfInput(XmlNameTable nametable)
		{
			string emptyString = nametable.Add(string.Empty);
			return new BufferedNode(emptyString);
		}
	}

	private sealed class XmlBaseDefinition
	{
		internal Uri BaseUri { get; private set; }

		internal int Depth { get; private set; }

		internal XmlBaseDefinition(Uri baseUri, int depth)
		{
			BaseUri = baseUri;
			Depth = depth;
		}
	}

	internal readonly string XmlNamespace;

	internal readonly string XmlBaseAttributeName;

	internal readonly string ODataMetadataNamespace;

	internal readonly string ODataNamespace;

	internal readonly string ODataErrorElementName;

	private readonly IXmlLineInfo lineInfo;

	private readonly XmlReader reader;

	private readonly LinkedList<BufferedNode> bufferedNodes;

	private readonly BufferedNode endOfInputBufferedNode;

	private readonly bool disableXmlBase;

	private readonly int maxInnerErrorDepth;

	private readonly Uri documentBaseUri;

	private LinkedListNode<BufferedNode> currentBufferedNode;

	private LinkedListNode<BufferedNode> currentAttributeNode;

	private LinkedListNode<BufferedNode> currentBufferedNodeToReport;

	private bool isBuffering;

	private bool removeOnNextRead;

	private bool disableInStreamErrorDetection;

	private Stack<XmlBaseDefinition> xmlBaseStack;

	private Stack<XmlBaseDefinition> bufferStartXmlBaseStack;

	public override XmlNodeType NodeType
	{
		get
		{
			if (currentBufferedNodeToReport == null)
			{
				return reader.NodeType;
			}
			return currentBufferedNodeToReport.Value.NodeType;
		}
	}

	public override bool IsEmptyElement
	{
		get
		{
			if (currentBufferedNodeToReport == null)
			{
				return reader.IsEmptyElement;
			}
			return currentBufferedNodeToReport.Value.IsEmptyElement;
		}
	}

	public override string LocalName
	{
		get
		{
			if (currentBufferedNodeToReport == null)
			{
				return reader.LocalName;
			}
			return currentBufferedNodeToReport.Value.LocalName;
		}
	}

	public override string Prefix
	{
		get
		{
			if (currentBufferedNodeToReport == null)
			{
				return reader.Prefix;
			}
			return currentBufferedNodeToReport.Value.Prefix;
		}
	}

	public override string NamespaceURI
	{
		get
		{
			if (currentBufferedNodeToReport == null)
			{
				return reader.NamespaceURI;
			}
			return currentBufferedNodeToReport.Value.NamespaceUri;
		}
	}

	public override string Value
	{
		get
		{
			if (currentBufferedNodeToReport == null)
			{
				return reader.Value;
			}
			return currentBufferedNodeToReport.Value.Value;
		}
	}

	public override int Depth
	{
		get
		{
			if (currentBufferedNodeToReport == null)
			{
				return reader.Depth;
			}
			return currentBufferedNodeToReport.Value.Depth;
		}
	}

	public override bool EOF
	{
		get
		{
			if (currentBufferedNodeToReport == null)
			{
				return reader.EOF;
			}
			return IsEndOfInputNode(currentBufferedNodeToReport.Value);
		}
	}

	public override ReadState ReadState
	{
		get
		{
			if (currentBufferedNodeToReport != null)
			{
				if (IsEndOfInputNode(currentBufferedNodeToReport.Value))
				{
					return ReadState.EndOfFile;
				}
				if (currentBufferedNodeToReport.Value.NodeType != XmlNodeType.None)
				{
					return ReadState.Interactive;
				}
				return ReadState.Initial;
			}
			return reader.ReadState;
		}
	}

	public override XmlNameTable NameTable => reader.NameTable;

	public override int AttributeCount
	{
		get
		{
			if (currentBufferedNodeToReport != null)
			{
				if (currentBufferedNodeToReport.Value.AttributeNodes == null)
				{
					return 0;
				}
				return currentBufferedNodeToReport.Value.AttributeNodes.Count;
			}
			return reader.AttributeCount;
		}
	}

	public override string BaseURI => null;

	public override bool HasValue
	{
		get
		{
			if (currentBufferedNodeToReport != null)
			{
				switch (NodeType)
				{
				case XmlNodeType.Attribute:
				case XmlNodeType.Text:
				case XmlNodeType.CDATA:
				case XmlNodeType.ProcessingInstruction:
				case XmlNodeType.Comment:
				case XmlNodeType.DocumentType:
				case XmlNodeType.Whitespace:
				case XmlNodeType.SignificantWhitespace:
				case XmlNodeType.XmlDeclaration:
					return true;
				default:
					return false;
				}
			}
			return reader.HasValue;
		}
	}

	int IXmlLineInfo.LineNumber
	{
		get
		{
			if (!HasLineInfo())
			{
				return 0;
			}
			return lineInfo.LineNumber;
		}
	}

	int IXmlLineInfo.LinePosition
	{
		get
		{
			if (!HasLineInfo())
			{
				return 0;
			}
			return lineInfo.LinePosition;
		}
	}

	internal Uri XmlBaseUri
	{
		get
		{
			if (xmlBaseStack.Count <= 0)
			{
				return null;
			}
			return xmlBaseStack.Peek().BaseUri;
		}
	}

	internal Uri ParentXmlBaseUri
	{
		get
		{
			if (xmlBaseStack.Count == 0)
			{
				return null;
			}
			XmlBaseDefinition xmlBaseDefinition = xmlBaseStack.Peek();
			if (xmlBaseDefinition.Depth == Depth)
			{
				if (xmlBaseStack.Count == 1)
				{
					return null;
				}
				xmlBaseDefinition = xmlBaseStack.Skip(1).First();
			}
			return xmlBaseDefinition.BaseUri;
		}
	}

	internal bool DisableInStreamErrorDetection
	{
		get
		{
			return disableInStreamErrorDetection;
		}
		set
		{
			disableInStreamErrorDetection = value;
		}
	}

	internal BufferingXmlReader(XmlReader reader, Uri parentXmlBaseUri, Uri documentBaseUri, bool disableXmlBase, int maxInnerErrorDepth)
	{
		this.reader = reader;
		lineInfo = reader as IXmlLineInfo;
		this.documentBaseUri = documentBaseUri;
		this.disableXmlBase = disableXmlBase;
		this.maxInnerErrorDepth = maxInnerErrorDepth;
		XmlNameTable nameTable = this.reader.NameTable;
		XmlNamespace = nameTable.Add("http://www.w3.org/XML/1998/namespace");
		XmlBaseAttributeName = nameTable.Add("base");
		ODataMetadataNamespace = nameTable.Add("http://docs.oasis-open.org/odata/ns/metadata");
		ODataNamespace = nameTable.Add("http://docs.oasis-open.org/odata/ns/data");
		ODataErrorElementName = nameTable.Add("error");
		bufferedNodes = new LinkedList<BufferedNode>();
		currentBufferedNode = null;
		endOfInputBufferedNode = BufferedNode.CreateEndOfInput(this.reader.NameTable);
		xmlBaseStack = new Stack<XmlBaseDefinition>();
		if (parentXmlBaseUri != null)
		{
			xmlBaseStack.Push(new XmlBaseDefinition(parentXmlBaseUri, 0));
		}
	}

	public override bool Read()
	{
		if (!disableXmlBase && xmlBaseStack.Count > 0)
		{
			XmlNodeType xmlNodeType = NodeType;
			if (xmlNodeType == XmlNodeType.Attribute)
			{
				MoveToElement();
				xmlNodeType = XmlNodeType.Element;
			}
			if (xmlBaseStack.Peek().Depth == Depth && (xmlNodeType == XmlNodeType.EndElement || (xmlNodeType == XmlNodeType.Element && IsEmptyElement)))
			{
				xmlBaseStack.Pop();
			}
		}
		bool flag = ReadInternal(disableInStreamErrorDetection);
		if (flag && !disableXmlBase && NodeType == XmlNodeType.Element)
		{
			string attributeWithAtomizedName = GetAttributeWithAtomizedName(XmlBaseAttributeName, XmlNamespace);
			if (attributeWithAtomizedName != null)
			{
				Uri uri = new Uri(attributeWithAtomizedName, UriKind.RelativeOrAbsolute);
				if (!uri.IsAbsoluteUri)
				{
					if (xmlBaseStack.Count == 0)
					{
						if (documentBaseUri == null)
						{
							throw new ODataException(Strings.ODataAtomDeserializer_RelativeUriUsedWithoutBaseUriSpecified(attributeWithAtomizedName));
						}
						uri = UriUtils.UriToAbsoluteUri(documentBaseUri, uri);
					}
					else
					{
						uri = UriUtils.UriToAbsoluteUri(xmlBaseStack.Peek().BaseUri, uri);
					}
				}
				xmlBaseStack.Push(new XmlBaseDefinition(uri, Depth));
			}
		}
		return flag;
	}

	public override bool MoveToElement()
	{
		if (bufferedNodes.Count > 0)
		{
			MoveFromAttributeValueNode();
			if (isBuffering)
			{
				if (currentBufferedNodeToReport.Value.NodeType == XmlNodeType.Attribute)
				{
					currentBufferedNodeToReport = currentBufferedNode;
					return true;
				}
				return false;
			}
			if (currentBufferedNodeToReport.Value.NodeType == XmlNodeType.Attribute)
			{
				currentBufferedNodeToReport = bufferedNodes.First;
				return true;
			}
			return false;
		}
		return reader.MoveToElement();
	}

	public override bool MoveToFirstAttribute()
	{
		if (bufferedNodes.Count > 0)
		{
			BufferedNode currentElementNode = GetCurrentElementNode();
			if (currentElementNode.NodeType == XmlNodeType.Element && currentElementNode.AttributeNodes.Count > 0)
			{
				currentAttributeNode = null;
				currentBufferedNodeToReport = currentElementNode.AttributeNodes.First;
				return true;
			}
			return false;
		}
		return reader.MoveToFirstAttribute();
	}

	public override bool MoveToNextAttribute()
	{
		if (bufferedNodes.Count > 0)
		{
			LinkedListNode<BufferedNode> linkedListNode = currentAttributeNode;
			if (linkedListNode == null)
			{
				linkedListNode = currentBufferedNodeToReport;
			}
			if (linkedListNode.Value.NodeType == XmlNodeType.Attribute)
			{
				if (linkedListNode.Next != null)
				{
					currentAttributeNode = null;
					currentBufferedNodeToReport = linkedListNode.Next;
					return true;
				}
				return false;
			}
			if (currentBufferedNodeToReport.Value.NodeType == XmlNodeType.Element)
			{
				if (currentBufferedNodeToReport.Value.AttributeNodes.Count > 0)
				{
					currentBufferedNodeToReport = currentBufferedNodeToReport.Value.AttributeNodes.First;
					return true;
				}
				return false;
			}
			return false;
		}
		return reader.MoveToNextAttribute();
	}

	public override bool ReadAttributeValue()
	{
		if (bufferedNodes.Count > 0)
		{
			if (currentBufferedNodeToReport.Value.NodeType != XmlNodeType.Attribute)
			{
				return false;
			}
			if (currentAttributeNode != null)
			{
				return false;
			}
			BufferedNode value = new BufferedNode(currentBufferedNodeToReport.Value.Value, currentBufferedNodeToReport.Value.Depth, NameTable);
			LinkedListNode<BufferedNode> linkedListNode = new LinkedListNode<BufferedNode>(value);
			currentAttributeNode = currentBufferedNodeToReport;
			currentBufferedNodeToReport = linkedListNode;
			return true;
		}
		return reader.ReadAttributeValue();
	}

	public override string GetAttribute(int i)
	{
		if (bufferedNodes.Count > 0)
		{
			if (i < 0 || i >= AttributeCount)
			{
				throw new ArgumentOutOfRangeException("i");
			}
			return FindAttributeBufferedNode(i)?.Value.Value;
		}
		return reader.GetAttribute(i);
	}

	public override string GetAttribute(string name, string namespaceURI)
	{
		if (bufferedNodes.Count > 0)
		{
			return FindAttributeBufferedNode(name, namespaceURI)?.Value.Value;
		}
		return reader.GetAttribute(name, namespaceURI);
	}

	public override string GetAttribute(string name)
	{
		if (bufferedNodes.Count > 0)
		{
			return FindAttributeBufferedNode(name)?.Value.Value;
		}
		return reader.GetAttribute(name);
	}

	public override string LookupNamespace(string prefix)
	{
		throw new NotSupportedException();
	}

	public override bool MoveToAttribute(string name, string ns)
	{
		if (bufferedNodes.Count > 0)
		{
			LinkedListNode<BufferedNode> linkedListNode = FindAttributeBufferedNode(name, ns);
			if (linkedListNode != null)
			{
				currentAttributeNode = null;
				currentBufferedNodeToReport = linkedListNode;
				return true;
			}
			return false;
		}
		return reader.MoveToAttribute(name, ns);
	}

	public override bool MoveToAttribute(string name)
	{
		if (bufferedNodes.Count > 0)
		{
			LinkedListNode<BufferedNode> linkedListNode = FindAttributeBufferedNode(name);
			if (linkedListNode != null)
			{
				currentAttributeNode = null;
				currentBufferedNodeToReport = linkedListNode;
				return true;
			}
			return false;
		}
		return reader.MoveToAttribute(name);
	}

	public override void ResolveEntity()
	{
		throw new InvalidOperationException(Strings.ODataException_GeneralError);
	}

	bool IXmlLineInfo.HasLineInfo()
	{
		return HasLineInfo();
	}

	internal void StartBuffering()
	{
		if (bufferedNodes.Count == 0)
		{
			bufferedNodes.AddFirst(BufferCurrentReaderNode());
		}
		else
		{
			removeOnNextRead = false;
		}
		currentBufferedNode = bufferedNodes.First;
		currentBufferedNodeToReport = currentBufferedNode;
		int count = xmlBaseStack.Count;
		switch (count)
		{
		case 0:
			bufferStartXmlBaseStack = new Stack<XmlBaseDefinition>();
			break;
		case 1:
			bufferStartXmlBaseStack = new Stack<XmlBaseDefinition>();
			bufferStartXmlBaseStack.Push(xmlBaseStack.Peek());
			break;
		default:
		{
			XmlBaseDefinition[] array = xmlBaseStack.ToArray();
			bufferStartXmlBaseStack = new Stack<XmlBaseDefinition>(count);
			for (int num = count - 1; num >= 0; num--)
			{
				bufferStartXmlBaseStack.Push(array[num]);
			}
			break;
		}
		}
		isBuffering = true;
	}

	internal void StopBuffering()
	{
		isBuffering = false;
		removeOnNextRead = true;
		currentBufferedNode = null;
		if (bufferedNodes.Count > 0)
		{
			currentBufferedNodeToReport = bufferedNodes.First;
		}
		xmlBaseStack = bufferStartXmlBaseStack;
		bufferStartXmlBaseStack = null;
	}

	private bool ReadInternal(bool ignoreInStreamErrors)
	{
		if (removeOnNextRead)
		{
			currentBufferedNodeToReport = currentBufferedNodeToReport.Next;
			bufferedNodes.RemoveFirst();
			removeOnNextRead = false;
		}
		bool result;
		if (isBuffering)
		{
			MoveFromAttributeValueNode();
			if (currentBufferedNode.Next != null)
			{
				currentBufferedNode = currentBufferedNode.Next;
				currentBufferedNodeToReport = currentBufferedNode;
				result = true;
			}
			else if (ignoreInStreamErrors)
			{
				result = reader.Read();
				bufferedNodes.AddLast(BufferCurrentReaderNode());
				currentBufferedNode = bufferedNodes.Last;
				currentBufferedNodeToReport = currentBufferedNode;
			}
			else
			{
				result = ReadNextAndCheckForInStreamError();
			}
		}
		else if (bufferedNodes.Count == 0)
		{
			result = (ignoreInStreamErrors ? reader.Read() : ReadNextAndCheckForInStreamError());
		}
		else
		{
			currentBufferedNodeToReport = bufferedNodes.First;
			BufferedNode value = currentBufferedNodeToReport.Value;
			result = !IsEndOfInputNode(value);
			removeOnNextRead = true;
		}
		return result;
	}

	private bool ReadNextAndCheckForInStreamError()
	{
		bool result = ReadInternal(ignoreInStreamErrors: true);
		if (!disableInStreamErrorDetection && NodeType == XmlNodeType.Element && this.LocalNameEquals(ODataErrorElementName) && this.NamespaceEquals(ODataMetadataNamespace))
		{
			ODataError error = ODataAtomErrorDeserializer.ReadErrorElement(this, maxInnerErrorDepth);
			throw new ODataErrorException(error);
		}
		return result;
	}

	private bool IsEndOfInputNode(BufferedNode node)
	{
		return object.ReferenceEquals(node, endOfInputBufferedNode);
	}

	private BufferedNode BufferCurrentReaderNode()
	{
		if (reader.EOF)
		{
			return endOfInputBufferedNode;
		}
		BufferedNode bufferedNode = new BufferedNode(reader);
		if (reader.NodeType == XmlNodeType.Element)
		{
			while (reader.MoveToNextAttribute())
			{
				bufferedNode.AttributeNodes.AddLast(new BufferedNode(reader));
			}
			reader.MoveToElement();
		}
		return bufferedNode;
	}

	private BufferedNode GetCurrentElementNode()
	{
		if (isBuffering)
		{
			return currentBufferedNode.Value;
		}
		return bufferedNodes.First.Value;
	}

	private LinkedListNode<BufferedNode> FindAttributeBufferedNode(int index)
	{
		BufferedNode currentElementNode = GetCurrentElementNode();
		if (currentElementNode.NodeType == XmlNodeType.Element && currentElementNode.AttributeNodes.Count > 0)
		{
			LinkedListNode<BufferedNode> linkedListNode = currentElementNode.AttributeNodes.First;
			int num = 0;
			while (linkedListNode != null)
			{
				if (num == index)
				{
					return linkedListNode;
				}
				num++;
				linkedListNode = linkedListNode.Next;
			}
		}
		return null;
	}

	private LinkedListNode<BufferedNode> FindAttributeBufferedNode(string localName, string namespaceUri)
	{
		BufferedNode currentElementNode = GetCurrentElementNode();
		if (currentElementNode.NodeType == XmlNodeType.Element && currentElementNode.AttributeNodes.Count > 0)
		{
			for (LinkedListNode<BufferedNode> linkedListNode = currentElementNode.AttributeNodes.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
			{
				BufferedNode value = linkedListNode.Value;
				if (string.CompareOrdinal(value.NamespaceUri, namespaceUri) == 0 && string.CompareOrdinal(value.LocalName, localName) == 0)
				{
					return linkedListNode;
				}
			}
		}
		return null;
	}

	private LinkedListNode<BufferedNode> FindAttributeBufferedNode(string qualifiedName)
	{
		BufferedNode currentElementNode = GetCurrentElementNode();
		if (currentElementNode.NodeType == XmlNodeType.Element && currentElementNode.AttributeNodes.Count > 0)
		{
			for (LinkedListNode<BufferedNode> linkedListNode = currentElementNode.AttributeNodes.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
			{
				BufferedNode value = linkedListNode.Value;
				bool flag = !string.IsNullOrEmpty(value.Prefix);
				if ((!flag && string.CompareOrdinal(value.LocalName, qualifiedName) == 0) || (flag && string.CompareOrdinal(value.Prefix + ":" + value.LocalName, qualifiedName) == 0))
				{
					return linkedListNode;
				}
			}
		}
		return null;
	}

	private void MoveFromAttributeValueNode()
	{
		if (currentAttributeNode != null)
		{
			currentBufferedNodeToReport = currentAttributeNode;
			currentAttributeNode = null;
		}
	}

	private string GetAttributeWithAtomizedName(string name, string namespaceURI)
	{
		if (bufferedNodes.Count > 0)
		{
			for (LinkedListNode<BufferedNode> linkedListNode = GetCurrentElementNode().AttributeNodes.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
			{
				BufferedNode value = linkedListNode.Value;
				if (object.ReferenceEquals(namespaceURI, value.NamespaceUri) && object.ReferenceEquals(name, value.LocalName))
				{
					return linkedListNode.Value.Value;
				}
			}
			return null;
		}
		string result = null;
		while (reader.MoveToNextAttribute())
		{
			if (object.ReferenceEquals(name, reader.LocalName) && object.ReferenceEquals(namespaceURI, reader.NamespaceURI))
			{
				result = reader.Value;
				break;
			}
		}
		reader.MoveToElement();
		return result;
	}

	[Conditional("DEBUG")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "This is a DEBUG only method.")]
	private void ValidateInternalState()
	{
	}

	private bool HasLineInfo()
	{
		if (lineInfo != null)
		{
			return lineInfo.HasLineInfo();
		}
		return false;
	}
}
