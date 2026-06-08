using System;
using System.IO;
using System.Net.Mime;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Cobalt.Base.IO;

namespace Cobalt;

public class XmlProtocolReader : ProtocolReader
{
	private static readonly Regex MatchXmlOrMime = new Regex("^\\s*(<|\\w+-\\w+:)");

	private readonly XmlReader _xmlReader;

	private readonly QuotaLimits _quotaLimits;

	private readonly DataFormat _dataFormat;

	private string _firstElementName;

	private readonly ProtocolType _protocolType;

	private readonly ProtocolVersion _protocolVersion;

	public override ProtocolType ProtocolType => _protocolType;

	public override ProtocolVersion ProtocolVersion => _protocolVersion;

	public override QuotaLimits QuotaLimits => _quotaLimits;

	public XmlReader XmlReader
	{
		get
		{
			EnsureFirstElement();
			return _xmlReader;
		}
	}

	public string FirstElementName
	{
		get
		{
			EnsureFirstElement();
			return _firstElementName;
		}
	}

	public DataFormat TheDataFormat => _dataFormat;

	public static XmlProtocolReader CreateInstance(CobaltStream data, DataFormat dataFormat, QuotaLimits quotaLimits = null, bool nullIfSchemaError = false)
	{
		if (dataFormat == DataFormat.Unknown)
		{
			IsXmlOrMime(data, out var isXmlOrMime, out var isXml);
			if (!isXmlOrMime)
			{
				if (nullIfSchemaError)
				{
					return null;
				}
				throw new ErrorExceptionTag(19178376u, ErrorValue.InvalidSerialization);
			}
			dataFormat = ((!isXml) ? DataFormat.MultiPartMime : DataFormat.Xml);
		}
		XmlReader xmlReader;
		if (dataFormat == DataFormat.Xml)
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
			XmlReaderSettings settings = xmlReaderSettings;
			xmlReader = XmlReader.Create(data, settings);
		}
		else
		{
			xmlReader = XmlDictionaryReader.CreateMtomReader(data, Encoding.UTF8, XmlDictionaryReaderQuotas.Max);
		}
		return CreateInstance(xmlReader, dataFormat, quotaLimits, nullIfSchemaError);
	}

	public static XmlProtocolReader CreateInstance(CobaltStream body, ContentType bodyContentType, QuotaLimits quotaLimits = null)
	{
		if (bodyContentType.MediaType.Equals("multipart/related", StringComparison.InvariantCultureIgnoreCase))
		{
			AtomBuilder atomBuilder = new AtomBuilder();
			StreamWriter streamWriter = new StreamWriter(atomBuilder);
			streamWriter.WriteLine("Content-Type: {0}", bodyContentType);
			streamWriter.Flush();
			return CreateInstance(CobaltStream.Concat(CobaltStream.Get(atomBuilder.FinishBuild()), body), DataFormat.MultiPartMime, quotaLimits);
		}
		return CreateInstance(body, DataFormat.Xml, quotaLimits);
	}

	public static XmlProtocolReader CreateInstance(XmlReader xmlReader, DataFormat dataFormat, QuotaLimits quotaLimits, bool nullIfSchemaError = false)
	{
		if (dataFormat != DataFormat.Xml && dataFormat != DataFormat.MultiPartMime)
		{
			throw new ArgumentException();
		}
		while ((xmlReader.Name == null || (xmlReader.Name != "RequestVersion" && xmlReader.Name != "ResponseVersion")) && xmlReader.Read())
		{
		}
		ProtocolType protocolType;
		if (xmlReader.Name == "RequestVersion")
		{
			protocolType = ProtocolType.Input;
		}
		else
		{
			if (!(xmlReader.Name == "ResponseVersion"))
			{
				if (nullIfSchemaError)
				{
					return null;
				}
				throw new ErrorExceptionTag(36766368u, ErrorValue.RequestStreamSchemaError, "Not a Cobalt request/response");
			}
			protocolType = ProtocolType.Output;
		}
		return new XmlProtocolReader(xmlReader, quotaLimits, dataFormat, protocolType);
	}

	private XmlProtocolReader(XmlReader xmlReader, QuotaLimits quotaLimits, DataFormat dataFormat, ProtocolType protocolType)
	{
		_xmlReader = xmlReader;
		_quotaLimits = quotaLimits;
		_dataFormat = dataFormat;
		_protocolType = protocolType;
		_protocolVersion = ProtocolVersion.FssHttp;
	}

	private void EnsureFirstElement()
	{
		if (_firstElementName == null)
		{
			if (_xmlReader.NodeType == XmlNodeType.None && !_xmlReader.Read())
			{
				throw new ErrorExceptionTag(19178377u, ErrorValue.InvalidSerialization);
			}
			if (_xmlReader.NodeType != XmlNodeType.Element)
			{
				throw new ErrorExceptionTag(19178378u, ErrorValue.InvalidSerialization);
			}
			_firstElementName = _xmlReader.Name;
		}
	}

	public static void IsXmlOrMime(CobaltStream data, out bool isXmlOrMime, out bool isXml)
	{
		try
		{
			using (new StreamPin(data, seekStreamToPinOnDispose: true))
			{
				StreamReader streamReader = new StreamReader(data, Encoding.UTF8);
				char[] array = new char[1024];
				int length = streamReader.Read(array, 0, array.Length);
				string input = new string(array, 0, length);
				Match match = MatchXmlOrMime.Match(input);
				isXmlOrMime = match.Success;
				isXml = isXmlOrMime && match.Groups.Count >= 2 && match.Groups[1].Captures.Count == 1 && match.Groups[1].Captures[0].Value == "<";
			}
		}
		catch (Exception e)
		{
			if (HostServices.Current.IsInternalHostException(e))
			{
				throw;
			}
			isXmlOrMime = false;
			isXml = false;
		}
	}
}
