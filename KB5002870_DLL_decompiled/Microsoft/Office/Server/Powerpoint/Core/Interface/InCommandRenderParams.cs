using System;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[CLSCompliant(false)]
[Serializable]
public sealed class InCommandRenderParams : InBaseRenderParams
{
	private byte[] m_xmlBytes;

	private byte[] m_xmlBatchBytes;

	private ushort m_clientWidth;

	private ushort m_clientHeight;

	private double m_devicePixelRatio = 1.0;

	private Guid m_clientId;

	private bool m_isInHighContrastMode;

	private string m_clientColorSettings;

	public byte[] XmlBytes
	{
		get
		{
			return m_xmlBytes;
		}
		set
		{
			m_xmlBytes = value;
		}
	}

	public byte[] BatchXmlBytes
	{
		get
		{
			return m_xmlBatchBytes;
		}
		set
		{
			m_xmlBatchBytes = value;
		}
	}

	public ushort ClientWidth
	{
		get
		{
			return m_clientWidth;
		}
		set
		{
			m_clientWidth = value;
		}
	}

	public ushort ClientHeight
	{
		get
		{
			return m_clientHeight;
		}
		set
		{
			m_clientHeight = value;
		}
	}

	public double DevicePixelRatio
	{
		get
		{
			return m_devicePixelRatio;
		}
		set
		{
			m_devicePixelRatio = value;
		}
	}

	public Guid ClientId
	{
		get
		{
			return m_clientId;
		}
		set
		{
			m_clientId = value;
		}
	}

	public bool IsInHighContrastMode
	{
		get
		{
			return m_isInHighContrastMode;
		}
		set
		{
			m_isInHighContrastMode = value;
		}
	}

	public string ClientColorSettings
	{
		get
		{
			return m_clientColorSettings;
		}
		set
		{
			m_clientColorSettings = value;
		}
	}
}
