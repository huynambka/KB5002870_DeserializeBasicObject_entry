using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.4.0", FromBuild = "12.0.0.4518", ToBuild = "16.0.0.0")]
internal class UpdateSafeModeTotalFileDependencies : SPWebConfigIisSiteAction
{
	private const int nTotalFileDependencies = 250;

	private const int nTotalFileDependenciesOld = 50;

	public override string Description => "Update SafeMode to have 250 TotalFileDependencies ";

	public override void Upgrade()
	{
		EnsureTotalFileDependencies();
	}

	private void EnsureTotalFileDependencies()
	{
		string xpath = "configuration/SharePoint/SafeMode";
		XmlNode xmlNode = base.AppWebConfig.SelectSingleNode(xpath);
		if (xmlNode == null)
		{
			return;
		}
		XmlAttribute xmlAttribute = xmlNode.Attributes["TotalFileDependencies"];
		if (xmlAttribute != null)
		{
			int num = int.Parse(xmlAttribute.Value, CultureInfo.InvariantCulture);
			if (num == 50)
			{
				xmlAttribute.Value = 250.ToString(CultureInfo.InvariantCulture);
				base.AppWebConfigModified = true;
			}
		}
	}
}
