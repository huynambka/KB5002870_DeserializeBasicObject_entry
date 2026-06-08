using System;
using System.Collections;
using System.Xml;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.5.0", FromBuild = "12.0.0.4518", ToBuild = "13.0.1707.1000")]
internal class WorkflowConfigSettings : SPWebConfigIisSiteAction
{
	internal static readonly Type[] defaultPluggedClasses = new Type[2]
	{
		typeof(SPWinOEWSSService),
		typeof(SPWinOETaskService)
	};

	internal static readonly string workflowServices = "WorkflowServices";

	internal static readonly string workflowService = "WorkflowService";

	public override string Description => "Ensure the current application web.config has default workflow services registered.";

	public override void Upgrade()
	{
		if (UpdateWorkflowConfigSettings(base.AppWebConfig))
		{
			base.AppWebConfigModified = true;
		}
	}

	private static XmlNode UpdateNode(XmlDocument doc, XmlNode parent, string nodeName, Queue attributes)
	{
		return UpdateNode(doc, parent, nodeName, nodeName, attributes);
	}

	private static XmlNode UpdateNode(XmlDocument doc, XmlNode parent, string childXPath, string nodeName, Queue attributes)
	{
		XmlNode xmlNode = parent.SelectSingleNode(childXPath);
		XmlNode xmlNode2 = SPActionUtility.FillInXmlNode(doc, nodeName, attributes);
		if (xmlNode != null)
		{
			parent.ReplaceChild(xmlNode2, xmlNode);
		}
		else
		{
			parent.AppendChild(xmlNode2);
		}
		return xmlNode2;
	}

	internal static bool UpdateWorkflowConfigSettings(XmlDocument webConfig)
	{
		XmlNode xmlNode = webConfig.SelectSingleNode("configuration/configSections");
		if (xmlNode == null)
		{
			return false;
		}
		XmlNode xmlNode2 = xmlNode.SelectSingleNode("sectionGroup[@name=\"SharePoint\"]");
		if (xmlNode2 == null)
		{
			return false;
		}
		XmlNode xmlNode3 = webConfig.SelectSingleNode("configuration/SharePoint");
		if (xmlNode3 == null)
		{
			return false;
		}
		Queue queue = new Queue();
		queue.Enqueue(new DictionaryEntry("name", workflowServices));
		queue.Enqueue(new DictionaryEntry("type", typeof(ServiceConfigurationSection).AssemblyQualifiedName));
		UpdateNode(webConfig, xmlNode2, "section[@name=\"" + workflowServices + "\"]", "section", queue);
		queue.Clear();
		XmlNode parent = UpdateNode(webConfig, xmlNode3, workflowServices, queue);
		Type[] array = defaultPluggedClasses;
		foreach (Type type in array)
		{
			queue.Clear();
			queue.Enqueue(new DictionaryEntry("Class", type.FullName));
			queue.Enqueue(new DictionaryEntry("Assembly", type.Assembly.FullName));
			UpdateNode(webConfig, parent, workflowService + "[@Class=\"" + type.FullName + "\"]", workflowService, queue);
		}
		return true;
	}
}
