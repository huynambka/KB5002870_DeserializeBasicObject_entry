using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.10.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.2727.1000")]
internal class SvcHandlerConfig : SPWebConfigIisSiteAction
{
	private const string SvcWebServiceHandlerRemoveResource = "<remove name=\"svc-Integrated\" />";

	private const string SvcWebServiceHandlerResource = "<add name=\"svc-Integrated\" path=\"*.svc\" verb=\"*\" type=\"System.ServiceModel.Activation.HttpHandler, System.ServiceModel.Activation, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" preCondition=\"integratedMode\" />";

	public override string Description => "Ensure svc handler related configuration in web.config.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2467170u, string.Format(CultureInfo.InvariantCulture, "Upgrading web config file at {0}", new object[1] { base.AppWebConfigPath }));
		if (EnsureSvcHandlerRuntimeConfig(base.AppWebConfig))
		{
			base.AppWebConfigModified = true;
		}
	}

	public static bool EnsureSvcHandlerRuntimeConfig(XmlDocument webConfig)
	{
		bool result = false;
		XmlNode xmlNode = webConfig.SelectSingleNode("configuration/system.webServer/handlers/remove[@name='svc-Integrated']");
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/system.webServer/handlers", webConfig, "<remove name=\"svc-Integrated\" />");
			result = true;
		}
		xmlNode = webConfig.SelectSingleNode("configuration/system.webServer/handlers/add[@name='svc-Integrated']");
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/system.webServer/handlers", webConfig, "<add name=\"svc-Integrated\" path=\"*.svc\" verb=\"*\" type=\"System.ServiceModel.Activation.HttpHandler, System.ServiceModel.Activation, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" preCondition=\"integratedMode\" />");
			result = true;
		}
		return result;
	}
}
