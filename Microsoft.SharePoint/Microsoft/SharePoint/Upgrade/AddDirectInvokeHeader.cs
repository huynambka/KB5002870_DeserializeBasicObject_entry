using System;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200320E RID: 12814
	[TargetSchemaVersion("15.0.2.0", FromBuild = "12.0.0.4518", ToBuild = "16.0.0.0")]
	internal class AddDirectInvokeHeader : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D99 RID: 40345
		// (get) Token: 0x0601E825 RID: 124965 RVA: 0x00A82236 File Offset: 0x00A80436
		public override string Description
		{
			get
			{
				return "Add X-MS-InvokeApp header for interoperability with Windows 8 and Internet Explorer 10.";
			}
		}

		// Token: 0x0601E826 RID: 124966 RVA: 0x00A8223D File Offset: 0x00A8043D
		public override void Upgrade()
		{
			this.EnsureCustomHeader("X-MS-InvokeApp", "1; RequireReadOnly");
		}

		// Token: 0x0601E827 RID: 124967 RVA: 0x00A82250 File Offset: 0x00A80450
		private void EnsureCustomHeader(string headerName, string defaultValue)
		{
			string text = "configuration/system.webServer/httpProtocol/customHeaders";
			string text2 = text + "/add[@name='" + headerName + "']";
			if (base.AppWebConfig.SelectSingleNode(text2) == null)
			{
				XmlElement xmlElement = base.AppWebConfig.CreateElement("add");
				xmlElement.SetAttribute("name", headerName);
				xmlElement.SetAttribute("value", defaultValue);
				SPUtility.AppendXmlElementToXmlDocument(text, base.AppWebConfig, xmlElement);
				base.AppWebConfigModified = true;
			}
		}
	}
}
