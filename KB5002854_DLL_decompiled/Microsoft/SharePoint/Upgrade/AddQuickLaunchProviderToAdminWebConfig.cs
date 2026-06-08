using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.8.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.2410.1000")]
internal class AddQuickLaunchProviderToAdminWebConfig : SPWebConfigIisSiteAction
{
	public override string Description => "Add the SPAdministrationQuickLaunchProvider to the admin web.config";

	public override void Upgrade()
	{
		if (base.WebApplication is SPAdministrationWebApplication)
		{
			base.Log.InfoTag(2467164u, string.Format(CultureInfo.InvariantCulture, "Adding SPAdministrationQuickLaunchProvider to web config file at {0}", new object[1] { base.AppWebConfigPath }));
			if (EnsureAdministrationQuickLaunchProviderNode(base.AppWebConfig))
			{
				base.AppWebConfigModified = true;
			}
		}
	}

	private bool EnsureAdministrationQuickLaunchProviderNode(XmlDocument xmlDoc)
	{
		bool result = false;
		string text = "SPAdministrationQuickLaunchProvider";
		string text2 = "Microsoft.SharePoint.Navigation.SPAdministrationQuickLaunchProvider";
		string value = "QuickLaunch navigation provider for the central administration site";
		string text3 = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.ApplicationPages.Administration, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[2]
		{
			SPConstant.WSSCurrentStartBuildVersion.ToString(),
			"71e9bce111e9429c"
		});
		XmlNode xmlNode = xmlDoc.SelectSingleNode("configuration/system.web/siteMap/providers");
		if (xmlNode != null)
		{
			base.Log.InfoTag(2467165u, string.Format(CultureInfo.InvariantCulture, "Looking for {0} under providers", new object[1] { text }));
			XmlNode xmlNode2 = xmlNode.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "add[@name='{0}']", new object[1] { text }));
			if (xmlNode2 == null)
			{
				base.Log.InfoTag(2467166u, string.Format(CultureInfo.InvariantCulture, "Provider {0} not found. Creating it...", new object[1] { text }));
				xmlNode2 = xmlDoc.CreateNode(XmlNodeType.Element, "add", null);
				XmlAttribute xmlAttribute = xmlDoc.CreateAttribute("name");
				xmlAttribute.Value = text;
				xmlNode2.Attributes.Append(xmlAttribute);
				xmlAttribute = xmlDoc.CreateAttribute("description");
				xmlAttribute.Value = value;
				xmlNode2.Attributes.Append(xmlAttribute);
				xmlAttribute = xmlDoc.CreateAttribute("type");
				xmlAttribute.Value = string.Format(CultureInfo.InvariantCulture, "{0},{1}", new object[2] { text2, text3 });
				xmlNode2.Attributes.Append(xmlAttribute);
				xmlNode.AppendChild(xmlNode2);
				base.Log.InfoTag(2467167u, string.Format(CultureInfo.InvariantCulture, "Node {0} created under providers", new object[1] { text }));
				result = true;
			}
			else
			{
				base.Log.InfoTag(2467168u, string.Format(CultureInfo.InvariantCulture, "Provider {0} was found. No action necessary", new object[1] { text }));
			}
		}
		return result;
	}
}
