using System.IO;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

internal class CListItem
{
	private const int BlobVerifier = 267505152;

	public string m_strXml;

	public string m_strAclXml;

	public bool m_fSecurityOnly;

	public string m_strScopeId;

	public bool m_fRequiresOpenItemPermission;

	private byte[] m_msXml;

	private int m_lXmlSize;

	private byte[] m_msAclXml;

	private int m_lAclXmlSize;

	public static CListItem DeserializeListItem(byte[] array)
	{
		if (array == null || array.Length == 0)
		{
			return null;
		}
		CListItem cListItem = new CListItem();
		using (MemoryStream input = new MemoryStream(array))
		{
			using BinaryReader binaryReader = new BinaryReader(input);
			int num = binaryReader.ReadInt32();
			if (num != 267505152)
			{
				ULS.SendTraceTag(4072384u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "Verifier in the blob is unexpected {0}", num);
				return null;
			}
			cListItem.m_fSecurityOnly = binaryReader.ReadBoolean();
			cListItem.m_fRequiresOpenItemPermission = binaryReader.ReadBoolean();
			cListItem.m_strScopeId = ReadString(binaryReader);
			cListItem.m_msXml = ReadByteArray(binaryReader);
			cListItem.m_lXmlSize = binaryReader.ReadInt32();
			cListItem.m_msAclXml = ReadByteArray(binaryReader);
			cListItem.m_lAclXmlSize = binaryReader.ReadInt32();
		}
		cListItem.Decompress();
		return cListItem;
	}

	public byte[] SerializeListItem()
	{
		Compress();
		using MemoryStream memoryStream = new MemoryStream();
		using BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(267505152);
		binaryWriter.Write(m_fSecurityOnly);
		binaryWriter.Write(m_fRequiresOpenItemPermission);
		WriteString(m_strScopeId, binaryWriter);
		WriteByteArray(m_msXml, binaryWriter);
		binaryWriter.Write(m_lXmlSize);
		WriteByteArray(m_msAclXml, binaryWriter);
		binaryWriter.Write(m_lAclXmlSize);
		return memoryStream.ToArray();
	}

	private static void WriteByteArray(byte[] array, BinaryWriter writer)
	{
		if (array != null)
		{
			writer.Write(array.Length);
			if (array.Length > 0)
			{
				writer.Write(array);
			}
		}
		else
		{
			writer.Write(-1);
		}
	}

	private static void WriteString(string value, BinaryWriter writer)
	{
		if (value != null)
		{
			writer.Write(value.Length);
			writer.Write(value);
		}
		else
		{
			writer.Write(-1);
		}
	}

	private static string ReadString(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		if (num >= 0)
		{
			return reader.ReadString();
		}
		return null;
	}

	private static byte[] ReadByteArray(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		if (num > 0)
		{
			return reader.ReadBytes(num);
		}
		if (num == 0)
		{
			return new byte[0];
		}
		return null;
	}

	public void Compress()
	{
		m_lXmlSize = 2 * m_strXml.Length;
		m_msXml = CCompress.CompressString(m_strXml);
		m_strXml = null;
		if (!string.IsNullOrEmpty(m_strAclXml))
		{
			m_lAclXmlSize = 2 * m_strAclXml.Length;
			m_msAclXml = CCompress.CompressString(m_strAclXml);
			m_strAclXml = null;
		}
	}

	public void Decompress()
	{
		m_strXml = CCompress.DecompressString(m_msXml, m_lXmlSize);
		m_msXml = null;
		if (m_lAclXmlSize > 0)
		{
			m_strAclXml = CCompress.DecompressString(m_msAclXml, m_lAclXmlSize);
			m_msAclXml = null;
		}
	}
}
