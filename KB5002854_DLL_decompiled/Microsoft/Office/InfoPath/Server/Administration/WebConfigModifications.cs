using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server.Administration;

internal sealed class WebConfigModifications
{
	internal const string IPFSOwner = "FormServer";

	private const string BackCompatWebConfigFragment = "\r\n\t\t\t\t<dependentAssembly>\r\n\t\t\t\t\t<assemblyIdentity name=\"{3}\" publicKeyToken=\"{2}\" culture=\"neutral\" />\r\n\t\t\t\t\t<bindingRedirect oldVersion=\"{0}\" newVersion=\"{1}\" />\r\n\t\t\t\t</dependentAssembly>\r\n\t\t\t\t";

	internal static SPWebConfigModification[] GetWebConfigModifications()
	{
		return (SPWebConfigModification[])(object)new SPWebConfigModification[2]
		{
			CreateBackCompatWebConfigModification("12.0.0.0", "Microsoft.Office.InfoPath"),
			CreateBackCompatWebConfigModification("12.0.0.0", "Microsoft.Office.InfoPath.Server")
		};
	}

	internal static void WriteIpfsConfig(StreamWriter sr)
	{
		sr.WriteLine("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\r\n\t\t\t<configuration>\r\n\t\t\t\t<runtime>\r\n\t\t\t\t\t<assemblyBinding xmlns=\"urn:schemas-microsoft-com:asm.v1\">");
		SPWebConfigModification[] webConfigModifications = GetWebConfigModifications();
		foreach (SPWebConfigModification val in webConfigModifications)
		{
			if (val.Name == "dependentAssembly")
			{
				sr.WriteLine(val.Value);
			}
		}
		sr.WriteLine("\r\n\t\t\t\t\t</assemblyBinding>\r\n\t\t\t\t</runtime>\r\n\t\t\t</configuration>\r\n\t\t\t");
	}

	private static SPWebConfigModification CreateBackCompatWebConfigModification(string versionFrom, string assemblyName)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		string text = "16.0.0.0";
		SPWebConfigModification val = new SPWebConfigModification("dependentAssembly", "configuration/runtime/*[local-name(.)='assemblyBinding' and namespace-uri(.)='urn:schemas-microsoft-com:asm.v1']");
		val.Owner = "FormServer";
		val.Sequence = 500u;
		val.Type = (SPWebConfigModificationType)0;
		val.Value = string.Format(CultureInfo.InvariantCulture, "\r\n\t\t\t\t<dependentAssembly>\r\n\t\t\t\t\t<assemblyIdentity name=\"{3}\" publicKeyToken=\"{2}\" culture=\"neutral\" />\r\n\t\t\t\t\t<bindingRedirect oldVersion=\"{0}\" newVersion=\"{1}\" />\r\n\t\t\t\t</dependentAssembly>\r\n\t\t\t\t", versionFrom, text, "71e9bce111e9429c", assemblyName);
		return val;
	}
}
