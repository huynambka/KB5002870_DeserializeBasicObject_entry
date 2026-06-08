using System;
using System.IO;
using System.IO.Compression;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml;

namespace Microsoft.Office.Project.Server.Library;

public class GeneralUtility
{
	public static XmlDocument StringToXMLDoc(string data)
	{
		if (string.IsNullOrEmpty(data))
		{
			throw new ArgumentNullException(data);
		}
		StringReader stringReader = null;
		try
		{
			stringReader = new StringReader(data);
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlReader reader = XmlReader.Create(stringReader))
			{
				stringReader = null;
				xmlDocument.Load(reader);
			}
			return xmlDocument;
		}
		finally
		{
			stringReader?.Dispose();
		}
	}

	public static byte[] Compress(byte[] data)
	{
		using MemoryStream memoryStream = new MemoryStream(data, writable: false);
		using MemoryStream memoryStream2 = new MemoryStream(data.Length / 4);
		using (DeflateStream deflateStream = new DeflateStream(memoryStream2, CompressionMode.Compress, leaveOpen: true))
		{
			int num = 16384;
			byte[] buffer = new byte[num];
			int num2 = memoryStream.Read(buffer, 0, num);
			while (0 < num2)
			{
				deflateStream.Write(buffer, 0, num2);
				num2 = memoryStream.Read(buffer, 0, num);
			}
			deflateStream.Flush();
		}
		memoryStream2.Flush();
		return memoryStream2.ToArray();
	}

	public static byte[] Decompress(byte[] data)
	{
		using MemoryStream stream = new MemoryStream(data, writable: false);
		using MemoryStream memoryStream = new MemoryStream(data.Length * 10);
		using DeflateStream deflateStream = new DeflateStream(stream, CompressionMode.Decompress, leaveOpen: true);
		int num = 16384;
		byte[] buffer = new byte[num];
		int num2 = deflateStream.Read(buffer, 0, num);
		while (0 < num2)
		{
			memoryStream.Write(buffer, 0, num2);
			num2 = deflateStream.Read(buffer, 0, num);
		}
		memoryStream.Flush();
		return memoryStream.ToArray();
	}

	public static byte[] CompressFromObject(object obj)
	{
		if (obj == null)
		{
			return null;
		}
		using MemoryStream memoryStream = new MemoryStream(262144);
		using (DeflateStream deflateStream = new DeflateStream(memoryStream, CompressionMode.Compress, leaveOpen: true))
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(deflateStream, obj);
			deflateStream.Flush();
		}
		memoryStream.Flush();
		return memoryStream.ToArray();
	}

	public static object DecompressToObject(byte[] data)
	{
		if (data == null || 0 >= data.Length)
		{
			return null;
		}
		using MemoryStream stream = new MemoryStream(data, writable: false);
		using DeflateStream serializationStream = new DeflateStream(stream, CompressionMode.Decompress, leaveOpen: true);
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		return binaryFormatter.Deserialize(serializationStream);
	}
}
