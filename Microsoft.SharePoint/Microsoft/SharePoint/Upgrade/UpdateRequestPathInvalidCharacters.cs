using System;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003210 RID: 12816
	[TargetSchemaVersion("16.0.1.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class UpdateRequestPathInvalidCharacters : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D9B RID: 40347
		// (get) Token: 0x0601E82D RID: 124973 RVA: 0x00A82351 File Offset: 0x00A80551
		public override string Description
		{
			get
			{
				return "Update requestPathInvalidCharacters to allow : in the request ";
			}
		}

		// Token: 0x0601E82E RID: 124974 RVA: 0x00A82358 File Offset: 0x00A80558
		public override void Upgrade()
		{
			this.UpdateWebConfigFileToAllowColonInRequest();
		}

		// Token: 0x0601E82F RID: 124975 RVA: 0x00A82360 File Offset: 0x00A80560
		private void UpdateWebConfigFileToAllowColonInRequest()
		{
			XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/system.web/httpRuntime");
			if (xmlNode != null)
			{
				XmlAttribute xmlAttribute = xmlNode.Attributes["requestPathInvalidCharacters"];
				if (xmlAttribute != null)
				{
					string text = xmlAttribute.Value.ToString();
					if (text.Equals(":,\\,*,?,<,>", StringComparison.OrdinalIgnoreCase))
					{
						xmlAttribute.Value = "\\,*,?,<,>";
						base.AppWebConfigModified = true;
					}
				}
			}
		}

		// Token: 0x04019348 RID: 103240
		private const string requestPathInvalidCharactersOld = ":,\\,*,?,<,>";

		// Token: 0x04019349 RID: 103241
		private const string requestPathInvalidCharactersNew = "\\,*,?,<,>";

		// Token: 0x0401934A RID: 103242
		private const string xaRequestPathInvalidCharacter = "requestPathInvalidCharacters";

		// Token: 0x0401934B RID: 103243
		private const string httpRuntimeXPath = "configuration/system.web/httpRuntime";
	}
}
