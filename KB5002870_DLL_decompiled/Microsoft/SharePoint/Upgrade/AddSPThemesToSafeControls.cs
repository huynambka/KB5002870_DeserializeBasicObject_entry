using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.5", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class AddSPThemesToSafeControls : SPWebConfigIisSiteAction
{
	public override string Description => "Adding Microsoft.SharePoint.ApplicationPages.SPThemes to SafeControls in web.config as a disallowed RemoteDesigner and SafeAgainstScript Control.";

	public override void Upgrade()
	{
		string xml = string.Format("<SafeControl Assembly=\"{0}\" Namespace=\"{1}\" TypeName=\"{2}\" Safe=\"True\" AllowRemoteDesigner=\"False\" SafeAgainstScript=\"False\" />", "Microsoft.SharePoint.ApplicationPages, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.SharePoint.ApplicationPages", "SPThemes");
		XmlDocument appWebConfig = base.AppWebConfig;
		XmlNode xmlNode = appWebConfig.SelectSingleNode(string.Format("configuration/SharePoint/SafeControls/SafeControl[@Assembly='{0}'][@Namespace='{1}'][@TypeName='{2}']", "Microsoft.SharePoint.ApplicationPages, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.SharePoint.ApplicationPages", "SPThemes"));
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/SharePoint/SafeControls", appWebConfig, xml);
			base.AppWebConfigModified = true;
		}
	}
}
