using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.12", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class DeclareSPThemesAsUnsafeControl : SPWebConfigIisSiteAction
{
	public override string Description => "Declare Microsoft.SharePoint.ApplicationPages.SPThemes as unsafe control in SafeControls in web.config";

	public override void Upgrade()
	{
		base.Log.InfoTag(2115022u, string.Format(CultureInfo.InvariantCulture, "Declare Microsoft.SharePoint.ApplicationPages.SPThemes as unsafe control in SafeControls in web.config. {0}", new object[1] { base.AppWebConfigPath }));
		string xpath = "SafeControl[@TypeName = 'SPThemes' and @Namespace = 'Microsoft.SharePoint.ApplicationPages' and @Assembly = 'Microsoft.SharePoint.ApplicationPages, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c']";
		XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/SharePoint/SafeControls");
		XmlNode xmlNode2 = xmlNode.SelectSingleNode(xpath);
		if (xmlNode2 != null && xmlNode2.Attributes != null && xmlNode2.Attributes["Safe"] != null)
		{
			xmlNode2.Attributes["Safe"].Value = "False";
			base.AppWebConfigModified = true;
		}
	}
}
