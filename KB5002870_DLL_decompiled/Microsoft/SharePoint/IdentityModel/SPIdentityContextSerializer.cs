using System;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.IdentityModel.OAuth2;

namespace Microsoft.SharePoint.IdentityModel;

public sealed class SPIdentityContextSerializer
{
	private IIdentityClaimsResolver _resolver;

	public SPIdentityContextSerializer(IIdentityClaimsResolver resolver)
	{
		if (resolver == null)
		{
			throw new ArgumentNullException("resolver");
		}
		_resolver = resolver;
	}

	public byte[] GetBytes(SPIdentityContext identity)
	{
		if (identity == null)
		{
			return null;
		}
		using MemoryStream memoryStream = new MemoryStream();
		using (XmlDictionaryWriter xmlDictionaryWriter = JsonReaderWriterFactory.CreateJsonWriter(memoryStream, Encoding.UTF8, ownsStream: false))
		{
			xmlDictionaryWriter.WriteStartElement("root");
			xmlDictionaryWriter.WriteAttributeString("type", "object");
			Write(xmlDictionaryWriter, identity);
			xmlDictionaryWriter.WriteEndElement();
		}
		return memoryStream.ToArray();
	}

	public SPIdentityContext GetIdentityContext(byte[] serialized)
	{
		if (serialized == null)
		{
			return null;
		}
		using MemoryStream stream = new MemoryStream(serialized);
		using XmlDictionaryReader xmlDictionaryReader = JsonReaderWriterFactory.CreateJsonReader(stream, XmlDictionaryReaderQuotas.Max);
		xmlDictionaryReader.ReadStartElement("root");
		SPIdentityContext result = Read(xmlDictionaryReader);
		xmlDictionaryReader.ReadEndElement();
		return result;
	}

	private void Write(XmlDictionaryWriter writer, SPIdentityContext identity)
	{
		if (identity == null)
		{
			throw new ArgumentNullException("identity");
		}
		identity.WriteTo(writer, _resolver);
	}

	private SPIdentityContext Read(XmlDictionaryReader reader)
	{
		return SPIdentityContext.ReadFrom(reader, _resolver);
	}
}
