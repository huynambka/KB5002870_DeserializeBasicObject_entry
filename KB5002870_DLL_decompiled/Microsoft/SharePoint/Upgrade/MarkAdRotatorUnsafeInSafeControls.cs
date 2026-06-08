using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.10", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class MarkAdRotatorUnsafeInSafeControls : SPWebConfigIisSiteAction
{
	public override string Description => "Marking System.Web.UI.WebControls.AdRotator as unsafe in SafeControls in web.config";

	public override void Upgrade()
	{
		string xml = string.Format("<SafeControl Assembly=\"{0}\" Namespace=\"{1}\" TypeName=\"{2}\" Safe=\"False\" AllowRemoteDesigner=\"False\" SafeAgainstScript=\"False\" />", "System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Web.UI.WebControls", "AdRotator");
		XmlDocument appWebConfig = base.AppWebConfig;
		XmlNode xmlNode = appWebConfig.SelectSingleNode(string.Format("configuration/SharePoint/SafeControls/SafeControl[@Assembly='{0}'][@Namespace='{1}'][@TypeName='{2}']", "System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Web.UI.WebControls", "AdRotator"));
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/SharePoint/SafeControls", appWebConfig, xml);
			base.AppWebConfigModified = true;
		}
	}
}
