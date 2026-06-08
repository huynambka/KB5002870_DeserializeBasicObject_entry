using System;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[Serializable]
public class OutEditRenderParams : OutBaseRenderParams
{
	private byte[] m_xmlBytes;

	private int m_perfTime;

	public byte[] EditPresInfoXmlBytes
	{
		get
		{
			return m_xmlBytes;
		}
		set
		{
			if (value != null)
			{
				m_xmlBytes = value;
				return;
			}
			throw new ArgumentNullException("value");
		}
	}

	public int PerfTime
	{
		get
		{
			return m_perfTime;
		}
		set
		{
			m_perfTime = value;
		}
	}
}
