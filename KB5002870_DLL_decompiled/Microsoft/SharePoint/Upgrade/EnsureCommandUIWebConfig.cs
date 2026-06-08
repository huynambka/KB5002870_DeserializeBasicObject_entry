using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.15.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.3715.0000")]
internal class EnsureCommandUIWebConfig : SPWebConfigIisSiteAction
{
	private const string CommandUIAssembly = "<add assembly=\"Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />";

	public override string Description => "Ensure Microsoft.Web.CommandUI.dll related configuration in web.config.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2467220u, string.Format(CultureInfo.InvariantCulture, "Upgrading web config file at {0}", new object[1] { base.AppWebConfigPath }));
		if (EnsureCommandUIEntries(base.AppWebConfig))
		{
			base.AppWebConfigModified = true;
		}
	}

	public static bool EnsureCommandUIEntries(XmlDocument webConfig)
	{
		bool result = false;
		XmlNode xmlNode = webConfig.SelectSingleNode("configuration/system.web/compilation/assemblies/add[@assembly='Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c']");
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/system.web/compilation/assemblies", webConfig, "<add assembly=\"Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />");
			result = true;
		}
		return result;
	}
}
