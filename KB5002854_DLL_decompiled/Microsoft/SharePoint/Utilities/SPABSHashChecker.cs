using System;
using System.IO;
using System.Security.Cryptography;

namespace Microsoft.SharePoint.Utilities;

internal class SPABSHashChecker : IDisposable
{
	private byte[] m_BufferForHash;

	private byte[] m_HashBytes;

	private MD5 m_hashAlgorithm;

	internal SPABSHashChecker()
	{
		m_BufferForHash = new byte[8000];
		m_HashBytes = new byte[16];
		m_hashAlgorithm = MD5.Create();
	}

	internal string SQLBinaryHash(Stream stream)
	{
		string result = null;
		int num = 0;
		long num2 = 0L;
		Array.Clear(m_BufferForHash, 0, m_BufferForHash.Length);
		Array.Clear(m_HashBytes, 0, m_HashBytes.Length);
		stream.Seek(0L, SeekOrigin.Begin);
		using (SPChunkedStream sPChunkedStream = new SPChunkedStream())
		{
			using (BinaryReader binaryReader = new BinaryReader(stream))
			{
				while ((num = binaryReader.Read(m_BufferForHash, 0, m_BufferForHash.Length)) > 0)
				{
					m_HashBytes = m_hashAlgorithm.ComputeHash(m_BufferForHash, 0, num);
					sPChunkedStream.Write(m_HashBytes, 0, m_HashBytes.Length);
					num2 += num;
				}
			}
			if (num2 > m_BufferForHash.Length)
			{
				result = SQLBinaryHash(sPChunkedStream);
			}
			else
			{
				sPChunkedStream.Seek(0L, SeekOrigin.Begin);
				sPChunkedStream.Read(m_HashBytes, 0, m_HashBytes.Length);
				if (m_HashBytes != null)
				{
					result = SPUtility.HexStringFromBytes(m_HashBytes);
				}
			}
		}
		return result;
	}

	public void Dispose()
	{
		if (m_hashAlgorithm != null)
		{
			m_hashAlgorithm.Dispose();
			m_BufferForHash = null;
			m_HashBytes = null;
			m_hashAlgorithm = null;
		}
	}
}
