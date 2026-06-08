using System;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[CLSCompliant(false)]
[Serializable]
public class InEditParams : InBaseRenderParams
{
	private byte[] m_xmlBytes;

	private byte[] m_xmlV2Bytes;

	private byte[] m_xmlBatchBytes;

	private byte[] m_binBytes;

	private ushort m_clientWidth;

	private ushort m_clientHeight;

	private double m_devicePixelRatio = 1.0;

	private Guid m_clientId;

	private bool m_updateDocCopy;

	private bool m_skipRender;

	private bool m_fGenerateSerializedModernCommands;

	private bool m_isInHighContrastMode;

	private string m_clientColorSettings;

	private string m_userId;

	private string m_providerId;

	private string m_userName;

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

	public byte[] CiRequestXmlBytes
	{
		get
		{
			return m_xmlV2Bytes;
		}
		set
		{
			m_xmlV2Bytes = value;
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

	public byte[] BinDataBytes
	{
		get
		{
			return m_binBytes;
		}
		set
		{
			m_binBytes = value;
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

	public bool UpdateDocDopy
	{
		get
		{
			return m_updateDocCopy;
		}
		set
		{
			m_updateDocCopy = value;
		}
	}

	public bool SkipRender
	{
		get
		{
			return m_skipRender;
		}
		set
		{
			m_skipRender = value;
		}
	}

	public bool FGenerateSerializedModernCommands
	{
		get
		{
			return m_fGenerateSerializedModernCommands;
		}
		set
		{
			m_fGenerateSerializedModernCommands = value;
		}
	}

	public string UserId
	{
		get
		{
			return m_userId;
		}
		set
		{
			m_userId = value;
		}
	}

	public string ProviderId
	{
		get
		{
			return m_providerId;
		}
		set
		{
			m_providerId = value;
		}
	}

	public string UserName
	{
		get
		{
			return m_userName;
		}
		set
		{
			m_userName = value;
		}
	}
}
