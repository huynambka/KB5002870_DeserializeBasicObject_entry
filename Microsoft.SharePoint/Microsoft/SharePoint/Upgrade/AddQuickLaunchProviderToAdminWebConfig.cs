using System;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031F7 RID: 12791
	[TargetSchemaVersion("4.0.8.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.2410.1000")]
	internal class AddQuickLaunchProviderToAdminWebConfig : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D80 RID: 40320
		// (get) Token: 0x0601E7CE RID: 124878 RVA: 0x00A804B4 File Offset: 0x00A7E6B4
		public override string Description
		{
			get
			{
				return "Add the SPAdministrationQuickLaunchProvider to the admin web.config";
			}
		}

		// Token: 0x0601E7CF RID: 124879 RVA: 0x00A804BC File Offset: 0x00A7E6BC
		public override void Upgrade()
		{
			if (base.WebApplication is SPAdministrationWebApplication)
			{
				base.Log.InfoTag(2467164U, string.Format(CultureInfo.InvariantCulture, "Adding SPAdministrationQuickLaunchProvider to web config file at {0}", new object[] { base.AppWebConfigPath }));
				if (this.EnsureAdministrationQuickLaunchProviderNode(base.AppWebConfig))
				{
					base.AppWebConfigModified = true;
				}
			}
		}

		// Token: 0x0601E7D0 RID: 124880 RVA: 0x00A8051C File Offset: 0x00A7E71C
		private bool EnsureAdministrationQuickLaunchProviderNode(XmlDocument xmlDoc)
		{
			bool flag = false;
			string text = "SPAdministrationQuickLaunchProvider";
			string text2 = "Microsoft.SharePoint.Navigation.SPAdministrationQuickLaunchProvider";
			string text3 = "QuickLaunch navigation provider for the central administration site";
			string text4 = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.ApplicationPages.Administration, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[]
			{
				SPConstant.WSSCurrentStartBuildVersion.ToString(),
				"71e9bce111e9429c"
			});
			XmlNode xmlNode = xmlDoc.SelectSingleNode("configuration/system.web/siteMap/providers");
			if (xmlNode != null)
			{
				base.Log.InfoTag(2467165U, string.Format(CultureInfo.InvariantCulture, "Looking for {0} under providers", new object[] { text }));
				if (xmlNode.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "add[@name='{0}']", new object[] { text })) == null)
				{
					base.Log.InfoTag(2467166U, string.Format(CultureInfo.InvariantCulture, "Provider {0} not found. Creating it...", new object[] { text }));
					XmlNode xmlNode2 = xmlDoc.CreateNode(XmlNodeType.Element, "add", null);
					XmlAttribute xmlAttribute = xmlDoc.CreateAttribute("name");
					xmlAttribute.Value = text;
					xmlNode2.Attributes.Append(xmlAttribute);
					xmlAttribute = xmlDoc.CreateAttribute("description");
					xmlAttribute.Value = text3;
					xmlNode2.Attributes.Append(xmlAttribute);
					xmlAttribute = xmlDoc.CreateAttribute("type");
					xmlAttribute.Value = string.Format(CultureInfo.InvariantCulture, "{0},{1}", new object[] { text2, text4 });
					xmlNode2.Attributes.Append(xmlAttribute);
					xmlNode.AppendChild(xmlNode2);
					base.Log.InfoTag(2467167U, string.Format(CultureInfo.InvariantCulture, "Node {0} created under providers", new object[] { text }));
					flag = true;
				}
				else
				{
					base.Log.InfoTag(2467168U, string.Format(CultureInfo.InvariantCulture, "Provider {0} was found. No action necessary", new object[] { text }));
				}
			}
			return flag;
		}
	}
}
