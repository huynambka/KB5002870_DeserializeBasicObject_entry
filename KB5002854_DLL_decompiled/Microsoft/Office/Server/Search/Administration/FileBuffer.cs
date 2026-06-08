using System.IO;

namespace Microsoft.Office.Server.Search.Administration;

internal class FileBuffer
{
	private int m_BuffSize;

	private int m_inbuff;

	private string m_DstPath;

	private byte[] m_Buffer;

	public string DstPath
	{
		get
		{
			return m_DstPath;
		}
		set
		{
			m_DstPath = value;
		}
	}

	public bool IsEmpty => 0 == m_inbuff;

	public bool IsInvalid => 0 == m_BuffSize;

	public bool IsLast => m_inbuff < m_BuffSize;

	public bool IsFirst => null != m_DstPath;

	public FileBuffer(int buff_size)
	{
		m_BuffSize = buff_size;
		if (0 < buff_size)
		{
			m_Buffer = new byte[buff_size];
		}
	}

	public void SetEmpty()
	{
		m_inbuff = 0;
		m_DstPath = null;
	}

	public long ReadBuffFrom(FileStream fs)
	{
		m_inbuff = fs.Read(m_Buffer, 0, m_BuffSize);
		return m_inbuff;
	}

	public ulong WriteBuffTo(FileStream fs)
	{
		fs.Write(m_Buffer, 0, m_inbuff);
		return (ulong)m_inbuff;
	}
}
