using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Xml;
using System.Xml.Schema;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class XmlaReader : XmlReader
{
	private interface IWhiteSpaceHandlingRestorer : IDisposable
	{
		void Initialize(WhitespaceHandling handling);
	}

	private sealed class WhiteSpaceHandlingRestorer : IWhiteSpaceHandlingRestorer, IDisposable
	{
		private WhitespaceHandling handling = WhitespaceHandling.None;

		private XmlTextReader baseTextReader;

		internal WhiteSpaceHandlingRestorer(XmlTextReader reader)
		{
			baseTextReader = reader;
		}

		public void Initialize(WhitespaceHandling handling)
		{
			this.handling = baseTextReader.WhitespaceHandling;
			if (baseTextReader != null && baseTextReader.ReadState != ReadState.Closed)
			{
				baseTextReader.WhitespaceHandling = handling;
			}
		}

		public void Dispose()
		{
			if (baseTextReader != null && baseTextReader.ReadState != ReadState.Closed)
			{
				baseTextReader.WhitespaceHandling = handling;
			}
			handling = WhitespaceHandling.None;
		}
	}

	private sealed class WhiteSpaceHandlingRestorerEmpty : IWhiteSpaceHandlingRestorer, IDisposable
	{
		internal WhiteSpaceHandlingRestorerEmpty(XmlReader reader)
		{
		}

		public void Initialize(WhitespaceHandling handling)
		{
		}

		public void Dispose()
		{
		}
	}

	internal class ClientLocaleHelper : IDisposable
	{
		private readonly CultureInfo prevUICulture;

		internal static IDisposable SetupThreadUICultureToMatchXmlaRequest(XmlaClient xmlaClient)
		{
			return new ClientLocaleHelper(xmlaClient);
		}

		private ClientLocaleHelper(XmlaClient client)
		{
			if (client == null || client.ConnectionInfo == null)
			{
				return;
			}
			object obj = client.ConnectionInfo.ExtendedProperties["LocaleIdentifier"];
			if (obj != null)
			{
				string s = (string)obj;
				int num = XmlConvert.ToInt32(s);
				if (num != Thread.CurrentThread.CurrentUICulture.LCID)
				{
					prevUICulture = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(num);
				}
			}
		}

		public void Dispose()
		{
			if (prevUICulture != null)
			{
				Thread.CurrentThread.CurrentUICulture = prevUICulture;
			}
		}
	}

	private static string ReturnElement = "return";

	private static string ReturnElementNamespace = "urn:schemas-microsoft-com:xml-analysis";

	private static string SchemaElement = "schema";

	private XmlaClient client;

	private NamespacesMgr namespacesManager;

	private bool skipUnknownElements;

	private XmlReader xmlReader;

	private bool detached;

	private bool maskEndOfStream;

	private int topNodeDepth;

	private IWhiteSpaceHandlingRestorer whiteSpaceHandlingRestorer;

	private bool hasExtendedErrorInfoBeenRead;

	private bool ShouldSkipUnknownElements
	{
		get
		{
			if (skipUnknownElements)
			{
				return namespacesManager != null;
			}
			return false;
		}
	}

	internal bool MaskEndOfStream
	{
		get
		{
			return maskEndOfStream;
		}
		set
		{
			maskEndOfStream = value;
			if (maskEndOfStream)
			{
				topNodeDepth = Depth;
			}
			else
			{
				topNodeDepth = 0;
			}
		}
	}

	internal bool SkipElements
	{
		get
		{
			return skipUnknownElements;
		}
		set
		{
			skipUnknownElements = value;
		}
	}

	internal bool HasExtendedErrorInfoBeenRead => hasExtendedErrorInfoBeenRead;

	public override XmlReaderSettings Settings
	{
		get
		{
			try
			{
				return xmlReader.Settings;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override IXmlSchemaInfo SchemaInfo
	{
		get
		{
			try
			{
				return xmlReader.SchemaInfo;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override Type ValueType
	{
		get
		{
			try
			{
				return xmlReader.ValueType;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override XmlNodeType NodeType
	{
		get
		{
			try
			{
				return xmlReader.NodeType;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override string Name
	{
		get
		{
			try
			{
				return xmlReader.Name;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override string LocalName
	{
		get
		{
			try
			{
				return xmlReader.LocalName;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override string NamespaceURI
	{
		get
		{
			try
			{
				return xmlReader.NamespaceURI;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override string Prefix
	{
		get
		{
			try
			{
				return xmlReader.Prefix;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override bool HasValue
	{
		get
		{
			try
			{
				return xmlReader.HasValue;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override string Value
	{
		get
		{
			try
			{
				return xmlReader.Value;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override int Depth
	{
		get
		{
			try
			{
				return xmlReader.Depth - topNodeDepth;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override string BaseURI
	{
		get
		{
			try
			{
				return xmlReader.BaseURI;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override bool IsEmptyElement
	{
		get
		{
			try
			{
				return xmlReader.IsEmptyElement;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override bool IsDefault
	{
		get
		{
			try
			{
				return xmlReader.IsDefault;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override char QuoteChar
	{
		get
		{
			try
			{
				return xmlReader.QuoteChar;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override XmlSpace XmlSpace
	{
		get
		{
			try
			{
				return xmlReader.XmlSpace;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override string XmlLang
	{
		get
		{
			try
			{
				return xmlReader.XmlLang;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override int AttributeCount
	{
		get
		{
			try
			{
				return xmlReader.AttributeCount;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override bool CanResolveEntity
	{
		get
		{
			try
			{
				return xmlReader.CanResolveEntity;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override bool EOF
	{
		get
		{
			try
			{
				if (MaskEndOfStream)
				{
					return xmlReader.EOF || ReachedClosingReturn();
				}
				return xmlReader.EOF;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override ReadState ReadState
	{
		get
		{
			try
			{
				if (MaskEndOfStream && ReachedClosingReturn())
				{
					SkipToTheEnd();
				}
				return xmlReader.ReadState;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override bool HasAttributes
	{
		get
		{
			try
			{
				return xmlReader.HasAttributes;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override XmlNameTable NameTable
	{
		get
		{
			try
			{
				return xmlReader.NameTable;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override bool CanReadBinaryContent
	{
		get
		{
			try
			{
				return xmlReader.CanReadBinaryContent;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override bool CanReadValueChunk
	{
		get
		{
			try
			{
				return xmlReader.CanReadValueChunk;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override string this[int i]
	{
		get
		{
			try
			{
				return xmlReader[i];
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override string this[string name]
	{
		get
		{
			try
			{
				return xmlReader[name];
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	public override string this[string name, string namespaceURI]
	{
		get
		{
			try
			{
				return xmlReader[name, namespaceURI];
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
		}
	}

	internal bool IsReaderDetached => detached;

	internal XmlaReader(XmlReader baseReader, XmlaClient client, NamespacesMgr namespacesManager)
	{
		this.client = client;
		this.namespacesManager = namespacesManager;
		skipUnknownElements = true;
		xmlReader = baseReader;
		if (xmlReader is XmlTextReader)
		{
			whiteSpaceHandlingRestorer = new WhiteSpaceHandlingRestorer((XmlTextReader)xmlReader);
		}
		else
		{
			whiteSpaceHandlingRestorer = new WhiteSpaceHandlingRestorerEmpty(xmlReader);
		}
	}

	internal XmlSchema ReadSchema()
	{
		try
		{
			XmlSchema result = null;
			if (!ShouldSkipUnknownElements)
			{
				result = XmlSchema.Read(this.xmlReader, null);
				this.xmlReader.ReadEndElement();
			}
			else
			{
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(NameTable);
				if (this.xmlReader is IXmlNamespaceResolver xmlNamespaceResolver)
				{
					IDictionary<string, string> namespacesInScope = xmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope.ExcludeXml);
					IEnumerator<KeyValuePair<string, string>> enumerator = namespacesInScope.GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlNamespaceManager.AddNamespace(enumerator.Current.Key, enumerator.Current.Value);
					}
				}
				XmlParserContext inputContext = new XmlParserContext(NameTable, xmlNamespaceManager, XmlLang, XmlSpace);
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
				XmlReader xmlReader = XmlReader.Create(new StringReader(GetCleanedUpSchemaDefinition()), xmlReaderSettings, inputContext);
				try
				{
					result = XmlSchema.Read(xmlReader, null);
				}
				finally
				{
					xmlReader.Close();
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	internal string GetExtendedErrorInfo()
	{
		hasExtendedErrorInfoBeenRead = true;
		using (ClientLocaleHelper.SetupThreadUICultureToMatchXmlaRequest(client))
		{
			if (client != null && client.xmlaStream != null)
			{
				return client.xmlaStream.GetExtendedErrorInfo();
			}
		}
		return string.Empty;
	}

	internal IDisposable GetWhitespaceHandlingRestorer(WhitespaceHandling handling)
	{
		whiteSpaceHandlingRestorer.Initialize(handling);
		return whiteSpaceHandlingRestorer;
	}

	public override string GetAttribute(string name)
	{
		try
		{
			return xmlReader.GetAttribute(name);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override string GetAttribute(string name, string namespaceURI)
	{
		try
		{
			return xmlReader.GetAttribute(name, namespaceURI);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override string GetAttribute(int i)
	{
		try
		{
			return xmlReader.GetAttribute(i);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override bool MoveToAttribute(string name)
	{
		try
		{
			return xmlReader.MoveToAttribute(name);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override bool MoveToAttribute(string name, string ns)
	{
		try
		{
			return xmlReader.MoveToAttribute(name, ns);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override void MoveToAttribute(int i)
	{
		try
		{
			xmlReader.MoveToAttribute(i);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override bool MoveToFirstAttribute()
	{
		try
		{
			return xmlReader.MoveToFirstAttribute();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override bool MoveToNextAttribute()
	{
		try
		{
			return xmlReader.MoveToNextAttribute();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override bool MoveToElement()
	{
		try
		{
			return xmlReader.MoveToElement();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override bool Read()
	{
		try
		{
			if (MaskEndOfStream)
			{
				bool result = xmlReader.Read();
				if (ReachedClosingReturn())
				{
					SkipToTheEnd();
					result = false;
				}
				return result;
			}
			return xmlReader.Read();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override void Close()
	{
		if (xmlReader == null)
		{
			return;
		}
		if (IsReaderDetached)
		{
			try
			{
				ReturnReader(callEndReceival: true);
				return;
			}
			catch (Exception ex)
			{
				Exception ex2;
				if ((ex2 = HandleException(ex)) != null)
				{
					throw ex2;
				}
				throw;
			}
			finally
			{
				if (xmlReader != null)
				{
					xmlReader.Close();
				}
			}
		}
		xmlReader.Close();
	}

	internal void CloseWithoutEndReceival()
	{
		xmlReader?.Close();
	}

	public override void Skip()
	{
		try
		{
			xmlReader.Skip();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override string ReadString()
	{
		try
		{
			return xmlReader.ReadString();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override XmlNodeType MoveToContent()
	{
		try
		{
			if (ShouldSkipUnknownElements)
			{
				while (xmlReader.MoveToContent() == XmlNodeType.Element)
				{
					if (namespacesManager.IsNamespaceSkippable(NamespaceURI))
					{
						xmlReader.Skip();
						continue;
					}
					return NodeType;
				}
				return NodeType;
			}
			return xmlReader.MoveToContent();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override void ReadStartElement()
	{
		try
		{
			xmlReader.ReadStartElement();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override void ReadStartElement(string name)
	{
		try
		{
			xmlReader.ReadStartElement(name);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override void ReadStartElement(string localname, string ns)
	{
		try
		{
			xmlReader.ReadStartElement(localname, ns);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override string ReadElementString()
	{
		try
		{
			MoveToContent();
			return xmlReader.ReadElementString();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override string ReadElementString(string name)
	{
		try
		{
			MoveToContent();
			return xmlReader.ReadElementString(name);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override string ReadElementString(string localname, string ns)
	{
		try
		{
			MoveToContent();
			return xmlReader.ReadElementString(localname, ns);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override void ReadEndElement()
	{
		try
		{
			MoveToContent();
			xmlReader.ReadEndElement();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override bool IsStartElement()
	{
		try
		{
			MoveToContent();
			return xmlReader.IsStartElement();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override bool IsStartElement(string name)
	{
		try
		{
			MoveToContent();
			return xmlReader.IsStartElement(name);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override bool IsStartElement(string localname, string ns)
	{
		try
		{
			MoveToContent();
			return xmlReader.IsStartElement(localname, ns);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override string ReadInnerXml()
	{
		try
		{
			return xmlReader.ReadInnerXml();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override string ReadOuterXml()
	{
		try
		{
			return xmlReader.ReadOuterXml();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override string LookupNamespace(string prefix)
	{
		try
		{
			return xmlReader.LookupNamespace(prefix);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override void ResolveEntity()
	{
		try
		{
			xmlReader.ResolveEntity();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override bool ReadAttributeValue()
	{
		try
		{
			return xmlReader.ReadAttributeValue();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override DateTime ReadContentAsDateTime()
	{
		try
		{
			return xmlReader.ReadContentAsDateTime();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override double ReadContentAsDouble()
	{
		try
		{
			return xmlReader.ReadContentAsDouble();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override int ReadContentAsInt()
	{
		try
		{
			return xmlReader.ReadContentAsInt();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override long ReadContentAsLong()
	{
		try
		{
			return xmlReader.ReadContentAsLong();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override object ReadContentAsObject()
	{
		try
		{
			return xmlReader.ReadContentAsObject();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override object ReadContentAs(Type type, IXmlNamespaceResolver resolver)
	{
		try
		{
			return xmlReader.ReadContentAs(type, resolver);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override int ReadContentAsBase64(byte[] buffer, int index, int count)
	{
		try
		{
			return xmlReader.ReadContentAsBase64(buffer, index, count);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
	{
		try
		{
			return xmlReader.ReadContentAsBinHex(buffer, index, count);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override object ReadElementContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver)
	{
		try
		{
			return xmlReader.ReadElementContentAs(returnType, namespaceResolver);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override object ReadElementContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver, string localName, string namespaceURI)
	{
		try
		{
			return xmlReader.ReadElementContentAs(returnType, namespaceResolver, localName, namespaceURI);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
	{
		try
		{
			return xmlReader.ReadElementContentAsBase64(buffer, index, count);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
	{
		try
		{
			return xmlReader.ReadElementContentAsBinHex(buffer, index, count);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override bool ReadElementContentAsBoolean()
	{
		try
		{
			return xmlReader.ReadElementContentAsBoolean();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override bool ReadElementContentAsBoolean(string localName, string namespaceURI)
	{
		try
		{
			return xmlReader.ReadElementContentAsBoolean(localName, namespaceURI);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override DateTime ReadElementContentAsDateTime()
	{
		try
		{
			return xmlReader.ReadElementContentAsDateTime();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override DateTime ReadElementContentAsDateTime(string localName, string namespaceURI)
	{
		try
		{
			return xmlReader.ReadElementContentAsDateTime(localName, namespaceURI);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override double ReadElementContentAsDouble()
	{
		try
		{
			return xmlReader.ReadElementContentAsDouble();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override double ReadElementContentAsDouble(string localName, string namespaceURI)
	{
		try
		{
			return xmlReader.ReadElementContentAsDouble(localName, namespaceURI);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override int ReadElementContentAsInt()
	{
		try
		{
			return xmlReader.ReadElementContentAsInt();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override int ReadElementContentAsInt(string localName, string namespaceURI)
	{
		try
		{
			return xmlReader.ReadElementContentAsInt(localName, namespaceURI);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override long ReadElementContentAsLong()
	{
		try
		{
			return xmlReader.ReadElementContentAsLong();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override long ReadElementContentAsLong(string localName, string namespaceURI)
	{
		try
		{
			return xmlReader.ReadElementContentAsLong(localName, namespaceURI);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override object ReadElementContentAsObject()
	{
		try
		{
			return xmlReader.ReadElementContentAsObject();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override object ReadElementContentAsObject(string localName, string namespaceURI)
	{
		try
		{
			return xmlReader.ReadElementContentAsObject(localName, namespaceURI);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override string ReadElementContentAsString()
	{
		try
		{
			return xmlReader.ReadElementContentAsString();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override string ReadElementContentAsString(string localName, string namespaceURI)
	{
		try
		{
			return xmlReader.ReadElementContentAsString(localName, namespaceURI);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override bool ReadToFollowing(string name)
	{
		try
		{
			return xmlReader.ReadToFollowing(name);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override bool ReadToFollowing(string localName, string namespaceURI)
	{
		try
		{
			return xmlReader.ReadToFollowing(localName, namespaceURI);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override bool ReadToNextSibling(string name)
	{
		try
		{
			return xmlReader.ReadToNextSibling(name);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override bool ReadToNextSibling(string localName, string namespaceURI)
	{
		try
		{
			return xmlReader.ReadToNextSibling(localName, namespaceURI);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override bool ReadToDescendant(string name)
	{
		try
		{
			return xmlReader.ReadToDescendant(name);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override bool ReadToDescendant(string localName, string ns)
	{
		try
		{
			return xmlReader.ReadToDescendant(localName, ns);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override XmlReader ReadSubtree()
	{
		try
		{
			return xmlReader.ReadSubtree();
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public override int ReadValueChunk(char[] buffer, int index, int count)
	{
		try
		{
			return xmlReader.ReadValueChunk(buffer, index, count);
		}
		catch (Exception ex)
		{
			Exception ex2;
			if ((ex2 = HandleException(ex)) != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	internal void DetachReader()
	{
		if (!IsReaderDetached)
		{
			detached = true;
		}
	}

	private void ReturnReader(bool callEndReceival)
	{
		if (!IsReaderDetached)
		{
			return;
		}
		detached = false;
		if (ReadState != ReadState.Closed && callEndReceival && client != null)
		{
			if (client.IsConnected)
			{
				client.EndReceival(closeReader: false);
			}
			client = null;
		}
	}

	private Exception HandleException(Exception ex)
	{
		if (!IsReaderDetached || ex is XmlException || ex is XmlSchemaException || ex is AdomdUnknownResponseException)
		{
			return null;
		}
		try
		{
			if (client != null)
			{
				ReturnReader(callEndReceival: false);
				if (xmlReader != null)
				{
					xmlReader.Close();
				}
				client.Disconnect(endSession: false);
				client = null;
			}
		}
		finally
		{
			if (xmlReader != null)
			{
				xmlReader.Close();
			}
			client = null;
		}
		if (!(ex is IOException))
		{
			return null;
		}
		return new AdomdConnectionException(XmlaSR.ConnectionBroken, ex);
	}

	private bool ReachedClosingReturn()
	{
		if (!xmlReader.EOF && NodeType == XmlNodeType.EndElement && LocalName == ReturnElement)
		{
			return LookupNamespace(Prefix) == ReturnElementNamespace;
		}
		return false;
	}

	private void SkipToTheEnd()
	{
		while (!xmlReader.EOF)
		{
			xmlReader.Read();
		}
	}

	private string GetCleanedUpSchemaDefinition()
	{
		if (IsStartElement(SchemaElement, "http://www.w3.org/2001/XMLSchema"))
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
			try
			{
				xmlTextWriter.QuoteChar = QuoteChar;
				int depth = Depth;
				xmlTextWriter.WriteStartElement(xmlReader.Prefix, xmlReader.LocalName, xmlReader.NamespaceURI);
				xmlTextWriter.WriteAttributes(this, defattr: true);
				if (xmlReader.IsEmptyElement)
				{
					xmlTextWriter.WriteEndElement();
				}
				else
				{
					bool flag = !xmlReader.Read();
					while (!flag && xmlReader.Depth > depth)
					{
						switch (xmlReader.NodeType)
						{
						case XmlNodeType.Element:
							if (namespacesManager.IsNamespaceSkippable(xmlReader.NamespaceURI))
							{
								xmlReader.Skip();
								flag = EOF;
								continue;
							}
							xmlTextWriter.WriteStartElement(xmlReader.Prefix, xmlReader.LocalName, xmlReader.NamespaceURI);
							xmlTextWriter.WriteAttributes(this, defattr: true);
							if (xmlReader.IsEmptyElement)
							{
								xmlTextWriter.WriteEndElement();
							}
							break;
						case XmlNodeType.Text:
							xmlTextWriter.WriteString(xmlReader.Value);
							break;
						case XmlNodeType.EntityReference:
							xmlTextWriter.WriteEntityRef(xmlReader.Name);
							break;
						case XmlNodeType.EndElement:
							xmlTextWriter.WriteFullEndElement();
							break;
						}
						flag = !xmlReader.Read();
					}
					if (depth == xmlReader.Depth && xmlReader.NodeType == XmlNodeType.EndElement)
					{
						xmlTextWriter.WriteFullEndElement();
						xmlReader.Read();
					}
				}
			}
			finally
			{
				xmlTextWriter?.Close();
			}
			return stringWriter.ToString();
		}
		throw new AdomdUnknownResponseException(XmlaSR.MissingElement(SchemaElement, "http://www.w3.org/2001/XMLSchema"), "");
	}
}
