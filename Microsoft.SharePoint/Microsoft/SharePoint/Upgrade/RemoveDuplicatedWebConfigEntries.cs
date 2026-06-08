using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003234 RID: 12852
	[TargetSchemaVersion("16.0.26.11", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class RemoveDuplicatedWebConfigEntries : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DBF RID: 40383
		// (get) Token: 0x0601E8B1 RID: 125105 RVA: 0x00A84C2C File Offset: 0x00A82E2C
		public override string Description
		{
			get
			{
				return "Remove duplicated web.config entries.";
			}
		}

		// Token: 0x0601E8B2 RID: 125106 RVA: 0x00A84C34 File Offset: 0x00A82E34
		public override void Upgrade()
		{
			XmlDocument appWebConfig = base.AppWebConfig;
			if (SPFarm.Local != null && !SPFarm.Local.ServerDebugFlags.Contains(RemoveDuplicatedWebConfigEntries.DisableFilterSilentRedirect))
			{
				this.RemoveDuplicateElement(appWebConfig, "configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx/authorizedType");
				this.RemoveDuplicateElement(appWebConfig, "configuration/SharePoint/SafeControls/SafeControl");
			}
		}

		// Token: 0x0601E8B3 RID: 125107 RVA: 0x00A84C83 File Offset: 0x00A82E83
		private XElement XmlElementToXElement(XmlNode e)
		{
			return XElement.Parse(e.OuterXml);
		}

		// Token: 0x0601E8B4 RID: 125108 RVA: 0x00A84C90 File Offset: 0x00A82E90
		private void RemoveDuplicateElement(XmlDocument xd, string xPath)
		{
			XmlNodeList xmlNodeList = xd.SelectNodes(xPath);
			List<XmlNode> list = new List<XmlNode>();
			List<XmlNode> list2 = new List<XmlNode>();
			if (xmlNodeList == null)
			{
				return;
			}
			for (int i = 0; i < xmlNodeList.Count; i++)
			{
				XmlNode xmlNode = xmlNodeList[i];
				if (!(typeof(XmlElement) != xmlNode.GetType()))
				{
					bool flag = true;
					for (int j = 0; j < list.Count; j++)
					{
						XmlNode xmlNode2 = list[j];
						if (XNode.DeepEquals(this.XmlElementToXElement(xmlNode), this.XmlElementToXElement(xmlNode2)))
						{
							flag = false;
							list2.Add(xmlNode);
							break;
						}
					}
					if (flag)
					{
						list.Add(xmlNode);
					}
				}
			}
			if (list2.Count > 0)
			{
				foreach (XmlNode xmlNode3 in list2)
				{
					base.Log.DebugTag(507533067U, "Remove duplicated node {0}", new object[] { xmlNode3.OuterXml });
					xmlNode3.ParentNode.RemoveChild(xmlNode3);
				}
			}
			base.AppWebConfigModified = true;
		}

		// Token: 0x04019376 RID: 103286
		private const string authorizedTypePath = "configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx/authorizedType";

		// Token: 0x04019377 RID: 103287
		private const string safeControlPath = "configuration/SharePoint/SafeControls/SafeControl";

		// Token: 0x04019378 RID: 103288
		private static int DisableFilterSilentRedirect = 55000;
	}
}
