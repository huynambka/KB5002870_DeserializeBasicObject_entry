using System;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Search.Connector;

public class CItemCache
{
	private int m_flags;

	private byte[] m_content;

	public bool UpdateSecurity
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return (byte)(m_flags & 1) != 0;
		}
	}

	public bool RevertToFullCrawl
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return (byte)((m_flags >>> 1) & 1) != 0;
		}
	}

	public byte[] Content => m_content;

	public CItemCache([MarshalAs(UnmanagedType.U1)] bool revertToFullCrawl, [MarshalAs(UnmanagedType.U1)] bool updateSecurity)
	{
		if (revertToFullCrawl)
		{
			m_flags = 1;
		}
		if (updateSecurity)
		{
			m_flags = (m_flags << 1) | 1;
		}
	}

	public CItemCache()
	{
		m_flags = 0;
	}

	public void Cache(IInfo info)
	{
		ICacheableItemInfo val = (ICacheableItemInfo)(object)((info is ICacheableItemInfo) ? info : null);
		if (null != val)
		{
			MemoryStream memoryStream = new MemoryStream();
			GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress);
			val.SerializeItem((Stream)gZipStream);
			gZipStream.Close();
			byte[] buffer = memoryStream.GetBuffer();
			if ((nint)buffer.LongLength < 8000)
			{
				m_content = buffer;
			}
			memoryStream.Close();
			return;
		}
		ICacheableItemChangeInfo val2 = (ICacheableItemChangeInfo)(object)((info is ICacheableItemChangeInfo) ? info : null);
		if (null != val2)
		{
			MemoryStream memoryStream2 = new MemoryStream();
			GZipStream gZipStream2 = new GZipStream(memoryStream2, CompressionMode.Compress);
			val2.SerializeItem((Stream)gZipStream2);
			gZipStream2.Close();
			byte[] buffer2 = memoryStream2.GetBuffer();
			if ((nint)buffer2.LongLength < 8000)
			{
				m_content = buffer2;
			}
			memoryStream2.Close();
		}
	}

	public byte[] Serialize()
	{
		int num = 1;
		byte[] content = m_content;
		if (null != content)
		{
			int num2 = content.Length;
			if (num2 > 0)
			{
				num = num2 + 1;
			}
		}
		byte[] array = new byte[num];
		if (null != content)
		{
			int num3 = content.Length;
			if (num3 > 0)
			{
				Array.Copy(content, 0, array, 0, num3);
			}
		}
		array[num - 1] = (byte)m_flags;
		return array;
	}

	public unsafe static CItemCache Deserialize(byte* pBytes, uint cBytes)
	{
		CItemCache cItemCache = new CItemCache();
		if (0L != (nint)pBytes && cBytes != 0)
		{
			if (cBytes > 1)
			{
				cItemCache.m_content = new byte[cBytes - 1];
				IntPtr source = new IntPtr(pBytes);
				byte[] content = cItemCache.m_content;
				Marshal.Copy(source, content, 0, content.Length);
			}
			cItemCache.m_flags = *(byte*)(cBytes - 1 + (nint)pBytes);
		}
		return cItemCache;
	}
}
