using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

[Guid("415CECA2-125D-492D-8FD0-9E0F7670D881")]
public class SPWebProxyConfig : SPPersistedObject
{
	[Persisted]
	private int m_responseTimeout = 30;

	[Persisted]
	private int m_maxResponseSize = 204800;

	[Persisted]
	private int m_maxActiveRequestCountPerFrontEnd = 100;

	private static SPPersistedObject s_parent;

	public static SPWebProxyConfig Current
	{
		get
		{
			SPWebProxyConfig sPWebProxyConfig = GetParent().GetChild<SPWebProxyConfig>();
			if (sPWebProxyConfig == null)
			{
				sPWebProxyConfig = new SPWebProxyConfig();
			}
			return sPWebProxyConfig;
		}
	}

	public int ResponseTimeout
	{
		get
		{
			return m_responseTimeout;
		}
		set
		{
			if (value <= 0)
			{
				throw new ArgumentOutOfRangeException("value", SPResource.GetString("WebProxyConfigValueMustBePositive"));
			}
			ULS.SendTraceTag(1978648u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] Change of config setting ResponseTimeout from {0} to {1} not persisted yet.", m_responseTimeout, value);
			m_responseTimeout = value;
			Update();
		}
	}

	public int MaxResponseSize
	{
		get
		{
			return m_maxResponseSize;
		}
		set
		{
			if (value <= 0)
			{
				throw new ArgumentOutOfRangeException("value", SPResource.GetString("WebProxyConfigValueMustBePositive"));
			}
			ULS.SendTraceTag(1978649u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] Change of config setting MaxResponseSize from {0} to {1} not persisted yet.", m_maxResponseSize, value);
			m_maxResponseSize = value;
			Update();
		}
	}

	public int MaxActiveRequestCountPerFrontEnd
	{
		get
		{
			return m_maxActiveRequestCountPerFrontEnd;
		}
		set
		{
			if (value <= 0)
			{
				throw new ArgumentOutOfRangeException("value", SPResource.GetString("WebProxyConfigValueMustBePositive"));
			}
			ULS.SendTraceTag(1978650u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] Change of config setting MaxActiveRequestCountPerFrontEnd form {0} to {1} not persisted yet.", m_maxActiveRequestCountPerFrontEnd, value);
			m_maxActiveRequestCountPerFrontEnd = value;
			Update();
		}
	}

	public int MaxActiveRequestCountPerAppPerFrontEnd
	{
		get
		{
			int num = m_maxActiveRequestCountPerFrontEnd * 2 / 100;
			if (num >= 2)
			{
				return num;
			}
			return 2;
		}
	}

	private static SPPersistedObject GetParent()
	{
		if (s_parent == null)
		{
			s_parent = SPWebService.ContentService;
		}
		return s_parent;
	}

	public SPWebProxyConfig()
		: base(string.Empty, GetParent())
	{
	}
}
