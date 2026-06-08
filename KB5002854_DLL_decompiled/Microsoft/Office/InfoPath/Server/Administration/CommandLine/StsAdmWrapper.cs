using System.Collections.Specialized;
using System.Reflection;
using Microsoft.SharePoint.StsAdmin;

namespace Microsoft.Office.InfoPath.Server.Administration.CommandLine;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class StsAdmWrapper : ISPStsadmCommand
{
	public int Run(string command, StringDictionary keyValues, out string output)
	{
		return StsAdmCommandsHandler.Run(command, keyValues, out output);
	}

	public string GetHelpMessage(string command)
	{
		return StsAdmCommandsHandler.GetHelpMessage(command);
	}
}
