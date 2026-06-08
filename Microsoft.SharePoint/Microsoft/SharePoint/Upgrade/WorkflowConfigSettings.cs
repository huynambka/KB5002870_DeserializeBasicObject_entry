using System;
using System.Collections;
using System.Xml;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031F3 RID: 12787
	[TargetSchemaVersion("4.0.5.0", FromBuild = "12.0.0.4518", ToBuild = "13.0.1707.1000")]
	internal class WorkflowConfigSettings : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D75 RID: 40309
		// (get) Token: 0x0601E7B3 RID: 124851 RVA: 0x00A7FB6D File Offset: 0x00A7DD6D
		public override string Description
		{
			get
			{
				return "Ensure the current application web.config has default workflow services registered.";
			}
		}

		// Token: 0x0601E7B4 RID: 124852 RVA: 0x00A7FB74 File Offset: 0x00A7DD74
		public override void Upgrade()
		{
			if (WorkflowConfigSettings.UpdateWorkflowConfigSettings(base.AppWebConfig))
			{
				base.AppWebConfigModified = true;
			}
		}

		// Token: 0x0601E7B5 RID: 124853 RVA: 0x00A7FB8A File Offset: 0x00A7DD8A
		private static XmlNode UpdateNode(XmlDocument doc, XmlNode parent, string nodeName, Queue attributes)
		{
			return WorkflowConfigSettings.UpdateNode(doc, parent, nodeName, nodeName, attributes);
		}

		// Token: 0x0601E7B6 RID: 124854 RVA: 0x00A7FB98 File Offset: 0x00A7DD98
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

		// Token: 0x0601E7B7 RID: 124855 RVA: 0x00A7FBD0 File Offset: 0x00A7DDD0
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
			queue.Enqueue(new DictionaryEntry("name", WorkflowConfigSettings.workflowServices));
			queue.Enqueue(new DictionaryEntry("type", typeof(ServiceConfigurationSection).AssemblyQualifiedName));
			WorkflowConfigSettings.UpdateNode(webConfig, xmlNode2, "section[@name=\"" + WorkflowConfigSettings.workflowServices + "\"]", "section", queue);
			queue.Clear();
			XmlNode xmlNode4 = WorkflowConfigSettings.UpdateNode(webConfig, xmlNode3, WorkflowConfigSettings.workflowServices, queue);
			foreach (Type type in WorkflowConfigSettings.defaultPluggedClasses)
			{
				queue.Clear();
				queue.Enqueue(new DictionaryEntry("Class", type.FullName));
				queue.Enqueue(new DictionaryEntry("Assembly", type.Assembly.FullName));
				WorkflowConfigSettings.UpdateNode(webConfig, xmlNode4, WorkflowConfigSettings.workflowService + "[@Class=\"" + type.FullName + "\"]", WorkflowConfigSettings.workflowService, queue);
			}
			return true;
		}

		// Token: 0x0401932F RID: 103215
		internal static readonly Type[] defaultPluggedClasses = new Type[]
		{
			typeof(SPWinOEWSSService),
			typeof(SPWinOETaskService)
		};

		// Token: 0x04019330 RID: 103216
		internal static readonly string workflowServices = "WorkflowServices";

		// Token: 0x04019331 RID: 103217
		internal static readonly string workflowService = "WorkflowService";
	}
}
