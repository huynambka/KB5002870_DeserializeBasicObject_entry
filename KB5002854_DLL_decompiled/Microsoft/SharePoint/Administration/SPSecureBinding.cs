using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSecureBinding : SPAutoSerializingObject
{
	[Persisted]
	private string m_hostHeader = string.Empty;

	[Persisted]
	private int m_port = 443;

	private int m_hashValue;

	public string HostHeader
	{
		get
		{
			if (m_hostHeader == null)
			{
				return string.Empty;
			}
			return m_hostHeader;
		}
		set
		{
			m_hostHeader = value;
		}
	}

	public int Port
	{
		get
		{
			return m_port;
		}
		set
		{
			m_port = value;
		}
	}

	public SPSecureBinding()
	{
	}

	public SPSecureBinding(string binding)
	{
		if (binding == null)
		{
			throw new ArgumentNullException("binding");
		}
		if (!SPServerBinding.TryParseBinding(binding, out var _, out var port, out var hostHeader))
		{
			ULS.SendTraceTag(24499136u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The IIS server binding can't be parsed, binding: {0}.", binding);
			throw new FormatException(SPResource.GetString("ParseIISBindingStringFailed"));
		}
		Port = port;
		HostHeader = hostHeader;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		if (m_hashValue == 0)
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(HostHeader))
			{
				text = HostHeader;
			}
			m_hashValue = Port ^ text.GetHashCode();
		}
		return m_hashValue;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object o)
	{
		if (o == null)
		{
			return false;
		}
		if (!(o is SPSecureBinding sPSecureBinding))
		{
			return false;
		}
		string text = m_hostHeader;
		if (string.IsNullOrEmpty(text))
		{
			text = string.Empty;
		}
		string text2 = sPSecureBinding.m_hostHeader;
		if (string.IsNullOrEmpty(text2))
		{
			text2 = string.Empty;
		}
		if (Port == sPSecureBinding.Port)
		{
			return string.Equals(text, text2, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}
}
