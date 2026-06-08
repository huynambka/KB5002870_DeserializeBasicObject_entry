using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.11", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class RemoveDuplicatedWebConfigEntries : SPWebConfigIisSiteAction
{
	private const string authorizedTypePath = "configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx/authorizedType";

	private const string safeControlPath = "configuration/SharePoint/SafeControls/SafeControl";

	private static int DisableFilterSilentRedirect = 55000;

	public override string Description => "Remove duplicated web.config entries.";

	public override void Upgrade()
	{
		XmlDocument appWebConfig = base.AppWebConfig;
		if (SPFarm.Local != null && !SPFarm.Local.ServerDebugFlags.Contains(DisableFilterSilentRedirect))
		{
			RemoveDuplicateElement(appWebConfig, "configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx/authorizedType");
			RemoveDuplicateElement(appWebConfig, "configuration/SharePoint/SafeControls/SafeControl");
		}
	}

	private XElement XmlElementToXElement(XmlNode e)
	{
		return XElement.Parse(e.OuterXml);
	}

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
			if (typeof(XmlElement) != xmlNode.GetType())
			{
				continue;
			}
			bool flag = true;
			for (int j = 0; j < list.Count; j++)
			{
				XmlNode e = list[j];
				if (XNode.DeepEquals(XmlElementToXElement(xmlNode), XmlElementToXElement(e)))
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
		if (list2.Count > 0)
		{
			foreach (XmlNode item in list2)
			{
				base.Log.DebugTag(507533067u, "Remove duplicated node {0}", item.OuterXml);
				item.ParentNode.RemoveChild(item);
			}
		}
		base.AppWebConfigModified = true;
	}
}
