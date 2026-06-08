using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.15.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class EnsureSafeControlEntryForClientSideWebParts : SPWebConfigIisSiteAction
{
	public override string Description => "Add safecontrol entry for Client Side Web Parts";

	public override void Upgrade()
	{
		XmlDocument appWebConfig = base.AppWebConfig;
		base.Log.InfoTag(21877847u, string.Format(CultureInfo.InvariantCulture, "Adding Client Side Web Part control to web config file at {0}", new object[1] { base.AppWebConfigPath }));
		XmlNode xmlNode = appWebConfig.SelectSingleNode("configuration/SharePoint/SafeControls/SafeControl[@Assembly='Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c'][@Namespace='Microsoft.SharePoint.WebPartPages'][@TypeName='ClientSideWebPart']");
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/SharePoint/SafeControls", appWebConfig, "<SafeControl Assembly=\"Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" Namespace=\"Microsoft.SharePoint.WebPartPages\" TypeName=\"ClientSideWebPart\" Safe=\"True\" AllowRemoteDesigner=\"False\" SafeAgainstScript=\"True\" />");
			base.AppWebConfigModified = true;
		}
	}
}
