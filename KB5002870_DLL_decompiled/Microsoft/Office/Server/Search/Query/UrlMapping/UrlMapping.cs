using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.Office.Server.Security;

namespace Microsoft.Office.Server.Search.Query.UrlMapping;

public class UrlMapping
{
	private byte[] urlMappingBytes;

	private IDictionary<string, string> forwardUrlMapping;

	private IDictionary<string, string> reverseUrlMapping;

	public DateTime LastUpdated { get; set; }

	public byte[] UrlMappingBytes
	{
		get
		{
			if (urlMappingBytes == null)
			{
				SerializeMappingTables();
			}
			return urlMappingBytes;
		}
		set
		{
			urlMappingBytes = value;
		}
	}

	public IDictionary<string, string> ForwardUrlMapping
	{
		get
		{
			if (forwardUrlMapping == null)
			{
				DeserializeMappingTables();
			}
			return forwardUrlMapping;
		}
		set
		{
			forwardUrlMapping = value;
		}
	}

	public IDictionary<string, string> ReverseUrlMapping
	{
		get
		{
			if (reverseUrlMapping == null)
			{
				DeserializeMappingTables();
			}
			return reverseUrlMapping;
		}
		set
		{
			reverseUrlMapping = value;
		}
	}

	private void SerializeMappingTables()
	{
		if (forwardUrlMapping != null)
		{
			MemoryStream memoryStream = new MemoryStream();
			using (GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress))
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				binaryFormatter.Serialize(gZipStream, forwardUrlMapping);
				gZipStream.Flush();
			}
			urlMappingBytes = memoryStream.GetBuffer();
		}
	}

	private void DeserializeMappingTables()
	{
		if (urlMappingBytes == null)
		{
			return;
		}
		MemoryStream stream = new MemoryStream(urlMappingBytes);
		using GZipStream serializationStream = new GZipStream(stream, CompressionMode.Decompress);
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Binder = new Microsoft.Office.Server.Security.SafeSerialization.ExplicitReferenceSerializationBinder<Dictionary<string, string>>("DeserializeMappingTables");
		forwardUrlMapping = (Dictionary<string, string>)binaryFormatter.Deserialize(serializationStream);
		reverseUrlMapping = new Dictionary<string, string>(forwardUrlMapping.Count);
		foreach (KeyValuePair<string, string> item in forwardUrlMapping)
		{
			reverseUrlMapping.Add(item.Value, item.Key);
		}
	}
}
