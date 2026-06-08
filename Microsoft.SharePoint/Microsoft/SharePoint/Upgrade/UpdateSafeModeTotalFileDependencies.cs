using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200320F RID: 12815
	[TargetSchemaVersion("15.0.4.0", FromBuild = "12.0.0.4518", ToBuild = "16.0.0.0")]
	internal class UpdateSafeModeTotalFileDependencies : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D9A RID: 40346
		// (get) Token: 0x0601E829 RID: 124969 RVA: 0x00A822CA File Offset: 0x00A804CA
		public override string Description
		{
			get
			{
				return "Update SafeMode to have 250 TotalFileDependencies ";
			}
		}

		// Token: 0x0601E82A RID: 124970 RVA: 0x00A822D1 File Offset: 0x00A804D1
		public override void Upgrade()
		{
			this.EnsureTotalFileDependencies();
		}

		// Token: 0x0601E82B RID: 124971 RVA: 0x00A822DC File Offset: 0x00A804DC
		private void EnsureTotalFileDependencies()
		{
			string text = "configuration/SharePoint/SafeMode";
			XmlNode xmlNode = base.AppWebConfig.SelectSingleNode(text);
			if (xmlNode != null)
			{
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

		// Token: 0x04019346 RID: 103238
		private const int nTotalFileDependencies = 250;

		// Token: 0x04019347 RID: 103239
		private const int nTotalFileDependenciesOld = 50;
	}
}
