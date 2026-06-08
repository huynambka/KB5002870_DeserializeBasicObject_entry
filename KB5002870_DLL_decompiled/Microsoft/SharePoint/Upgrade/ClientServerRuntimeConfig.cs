using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.9.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.2526.1000")]
internal class ClientServerRuntimeConfig : SPWebConfigIisSiteAction
{
	private const string ClientSectionGroup = "<sectionGroup name=\"microsoft.sharepoint.client\" >\r\n      <section name=\"serverRuntime\" type=\"{0}\" />\r\n    </sectionGroup>";

	private const string ClientHostTypes = "<microsoft.sharepoint.client>\r\n        <serverRuntime>\r\n          <hostTypes>\r\n            <add type=\"{0}\" />\r\n          </hostTypes>\r\n        </serverRuntime>\r\n    </microsoft.sharepoint.client>";

	public override string Description => "Ensure Microsoft.SharePoint.Client related configuration in web.config.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2467169u, string.Format(CultureInfo.InvariantCulture, "Upgrading web config file at {0}", new object[1] { base.AppWebConfigPath }));
		if (EnsureClientServerRuntimeConfig(base.AppWebConfig))
		{
			base.AppWebConfigModified = true;
		}
	}

	public static bool EnsureClientServerRuntimeConfig(XmlDocument webConfig)
	{
		bool result = false;
		XmlNode xmlNode = webConfig.SelectSingleNode("configuration/configSections/sectionGroup[@name='microsoft.sharepoint.client']");
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/configSections", webConfig, string.Format(CultureInfo.InvariantCulture, "<sectionGroup name=\"microsoft.sharepoint.client\" >\r\n      <section name=\"serverRuntime\" type=\"{0}\" />\r\n    </sectionGroup>", new object[1] { typeof(ClientServiceServerRuntimeSection).AssemblyQualifiedName }));
			result = true;
		}
		xmlNode = webConfig.SelectSingleNode("configuration/microsoft.sharepoint.client");
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration", webConfig, string.Format(CultureInfo.InvariantCulture, "<microsoft.sharepoint.client>\r\n        <serverRuntime>\r\n          <hostTypes>\r\n            <add type=\"{0}\" />\r\n          </hostTypes>\r\n        </serverRuntime>\r\n    </microsoft.sharepoint.client>", new object[1] { typeof(SPClientServiceHost).AssemblyQualifiedName }));
			result = true;
		}
		return result;
	}
}
