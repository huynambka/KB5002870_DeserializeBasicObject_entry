using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Portal.Topology;

internal class SPServerBinding
{
	internal static readonly Guid ServerBindingRegularExpressionKillSwitch = new Guid("b3f0fed9-9224-41d3-a1b7-b030f62e1d68");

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
