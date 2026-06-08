using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPServerBinding : SPAutoSerializingObject
{
	[Persisted]
	private string m_hostHeader = string.Empty;

	[Persisted]
	private int m_port = 80;

	private int m_hashValue;

	internal static readonly Guid ServerBindingRegularExpressionKillSwitch = new Guid("b3f0fed9-9224-41d3-a1b7-b030f62e1d68");

	public string HostHeader
	{
		get
		{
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

	public SPServerBinding()
	{
	}

	public SPServerBinding(string binding)
	{
		if (binding == null)
		{
			throw new ArgumentNullException("binding");
		}
		if (!TryParseBinding(binding, out var _, out var port, out var hostHeader))
		{
			ULS.SendTraceTag(24499107u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The IIS server binding can't be parsed, binding: {0}.", binding);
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
		if (!(o is SPServerBinding sPServerBinding))
		{
			return false;
		}
		string text = m_hostHeader;
		if (string.IsNullOrEmpty(text))
		{
			text = string.Empty;
		}
		string text2 = sPServerBinding.m_hostHeader;
		if (string.IsNullOrEmpty(text2))
		{
			text2 = string.Empty;
		}
		if (Port == sPServerBinding.Port)
		{
			return string.Equals(text, text2, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool TryParseBinding(string binding, out string ipAddress, out int port, out string hostHeader)
	{
		ipAddress = null;
		port = 0;
		hostHeader = null;
		Regex regex = new Regex("^(?<IPAddress>.*):(?<Port>\\d+):(?<HostHeader>[^:]*)$", RegexOptions.CultureInvariant);
		Match match;
		try
		{
			match = regex.Match(binding);
		}
		catch (ArgumentNullException)
		{
			ULS.SendTraceTag(24499101u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to parse IIS binding, argument null");
			return false;
		}
		catch (RegexMatchTimeoutException)
		{
			ULS.SendTraceTag(24499102u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to parse IIS binding, regex match timeout, binding: {0}", binding);
			return false;
		}
		if (match.Success)
		{
			if (match.Groups["IPAddress"].Value == "*")
			{
				ipAddress = string.Empty;
			}
			else
			{
				ipAddress = match.Groups["IPAddress"].Value;
			}
			int.TryParse(match.Groups["Port"].Value, NumberStyles.None, NumberFormatInfo.InvariantInfo, out port);
			hostHeader = match.Groups["HostHeader"].Value;
		}
		else
		{
			ULS.SendTraceTag(24499103u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to parse IIS binding, binding: {0}", binding);
		}
		return match.Success;
	}
}
