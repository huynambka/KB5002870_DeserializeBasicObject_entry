using System;
using AbsBlobStore;
using Microsoft.SharePoint.CoordinatedStreamBuffer;

namespace Microsoft.SharePoint.Utilities;

internal class SPABSHostBlob
{
	private long m_bsn;

	private Guid m_Siteid;

	private Guid m_Docid;

	private byte m_Partition;

	private bool m_Filled;

	private SPCoordinatedStreamBuffer m_csb;

	private AbsBlobInfo m_AbsInfo;

	private byte[] m_AbsInfoBytes;

	private string m_streamHashBytes;

	private int m_Length;

	public Guid DocId
	{
		get
		{
			return m_Docid;
		}
		set
		{
			m_Docid = value;
		}
	}

	public Guid SiteId
	{
		get
		{
			return m_Siteid;
		}
		set
		{
			m_Siteid = value;
		}
	}

	public SPCoordinatedStreamBuffer StreamBuffer => m_csb;

	public long BSN
	{
		get
		{
			return m_bsn;
		}
		set
		{
			m_bsn = value;
		}
	}

	public AbsBlobInfo ABSInfo
	{
		get
		{
			return m_AbsInfo;
		}
		set
		{
			m_AbsInfo = value;
		}
	}

	public byte[] AbsInfoAsBytes
	{
		get
		{
			if (m_AbsInfoBytes == null && m_AbsInfo != null)
			{
				m_AbsInfoBytes = m_AbsInfo.AbsInfoBytes;
			}
			return m_AbsInfoBytes;
		}
	}

	public bool StreamFilled
	{
		get
		{
			return m_Filled;
		}
		set
		{
			m_Filled = value;
		}
	}

	internal byte Partition
	{
		get
		{
			return m_Partition;
		}
		set
		{
			m_Partition = value;
		}
	}

	public string StreamHash
	{
		get
		{
			return m_streamHashBytes;
		}
		set
		{
			m_streamHashBytes = value;
		}
	}

	public int Length
	{
		get
		{
			return m_Length;
		}
		set
		{
			m_Length = value;
		}
	}

	public SPABSHostBlob(Guid SiteId, Guid DocId, long bsn, byte Partition, int length, string streamHash, SPCoordinatedStreamBuffer csb, AbsBlobInfo absInfo)
	{
		this.SiteId = SiteId;
		this.DocId = DocId;
		BSN = bsn;
		this.Partition = Partition;
		m_csb = csb;
		m_Filled = false;
		ABSInfo = absInfo;
		Length = length;
		StreamHash = streamHash;
	}
}
