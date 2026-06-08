using System;
using System.Globalization;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Administration;

[Obsolete("Deprecated O12 object. Do not use outside upgrade.", false)]
internal sealed class WebServerBinding : SPAutoSerializingObject
{
	[Persisted]
	private int m_Port;

	public int Port
	{
		get
		{
			return m_Port;
		}
		set
		{
			if (0 >= value || 65535 < value)
			{
				throw new ArgumentOutOfRangeException("port", StringResourceManager.GetString("InvalidPortNumberError"));
			}
			m_Port = value;
		}
	}

	public WebServerBinding()
	{
	}

	public WebServerBinding(int port)
	{
		if (0 >= port || 65535 < port)
		{
			throw new ArgumentOutOfRangeException("port", StringResourceManager.GetString("InvalidPortNumberError"));
		}
		m_Port = port;
	}

	internal string MakeLocalIisServerBinding()
	{
		return string.Format(CultureInfo.InvariantCulture, ":{0}:", new object[1] { m_Port });
	}
}
