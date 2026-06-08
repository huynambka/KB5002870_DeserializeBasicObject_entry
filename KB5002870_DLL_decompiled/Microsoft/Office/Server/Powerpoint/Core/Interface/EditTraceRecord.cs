using System;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[CLSCompliant(false)]
[Serializable]
public struct EditTraceRecord
{
	private Guid m_correlation;

	private uint m_tag;

	private int m_level;

	private int m_logCategory;

	private string m_message;

	public Guid Correlation
	{
		get
		{
			return m_correlation;
		}
		set
		{
			m_correlation = value;
		}
	}

	public uint Tag
	{
		get
		{
			return m_tag;
		}
		set
		{
			m_tag = value;
		}
	}

	public int Level
	{
		get
		{
			return m_level;
		}
		set
		{
			m_level = value;
		}
	}

	public int LogCategory
	{
		get
		{
			return m_logCategory;
		}
		set
		{
			m_logCategory = value;
		}
	}

	public string Message
	{
		get
		{
			return m_message;
		}
		set
		{
			m_message = value;
		}
	}
}
