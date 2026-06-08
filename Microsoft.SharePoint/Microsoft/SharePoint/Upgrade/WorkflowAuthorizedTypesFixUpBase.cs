using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031F5 RID: 12789
	internal abstract class WorkflowAuthorizedTypesFixUpBase : SPWebConfigIisSiteAction
	{
		// Token: 0x0601E7BE RID: 124862 RVA: 0x00A7FFD4 File Offset: 0x00A7E1D4
		public override void Upgrade()
		{
			XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes");
			if (xmlNode == null)
			{
				return;
			}
			XmlElement xmlElement = xmlNode as XmlElement;
			if (xmlElement == null)
			{
				return;
			}
			if (this.UpgradeInternal(base.AppWebConfig, xmlElement))
			{
				base.AppWebConfigModified = true;
			}
		}

		// Token: 0x0601E7BF RID: 124863
		public abstract bool UpgradeInternal(XmlDocument doc, XmlElement xeAuthorizedTypes);

		// Token: 0x17009D77 RID: 40311
		// (get) Token: 0x0601E7C0 RID: 124864 RVA: 0x00A80017 File Offset: 0x00A7E217
		protected string MscorLibReference
		{
			get
			{
				return "mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089";
			}
		}

		// Token: 0x17009D78 RID: 40312
		// (get) Token: 0x0601E7C1 RID: 124865 RVA: 0x00A8001E File Offset: 0x00A7E21E
		protected string WorkflowRuntimeReference
		{
			get
			{
				return "System.Workflow.Runtime, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";
			}
		}

		// Token: 0x17009D79 RID: 40313
		// (get) Token: 0x0601E7C2 RID: 124866 RVA: 0x00A80025 File Offset: 0x00A7E225
		protected string WorkflowSystemActionsReference
		{
			get
			{
				return "System.Workflow.Activities, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";
			}
		}

		// Token: 0x17009D7A RID: 40314
		// (get) Token: 0x0601E7C3 RID: 124867 RVA: 0x00A8002C File Offset: 0x00A7E22C
		protected string WorkflowSystemActionsReference4
		{
			get
			{
				return "System.Workflow.Activities, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";
			}
		}

		// Token: 0x17009D7B RID: 40315
		// (get) Token: 0x0601E7C4 RID: 124868 RVA: 0x00A80033 File Offset: 0x00A7E233
		protected string SystemWorkflowComponentModel
		{
			get
			{
				return "System.Workflow.ComponentModel, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";
			}
		}

		// Token: 0x17009D7C RID: 40316
		// (get) Token: 0x0601E7C5 RID: 124869 RVA: 0x00A8003A File Offset: 0x00A7E23A
		protected string SystemWorkflowComponentModel4
		{
			get
			{
				return "System.Workflow.ComponentModel, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";
			}
		}

		// Token: 0x17009D7D RID: 40317
		// (get) Token: 0x0601E7C6 RID: 124870 RVA: 0x00A80041 File Offset: 0x00A7E241
		protected string SharePointAssemblyReference
		{
			get
			{
				return typeof(SPWebConfigIisSiteAction).Assembly.FullName;
			}
		}

		// Token: 0x17009D7E RID: 40318
		// (get) Token: 0x0601E7C7 RID: 124871 RVA: 0x00A80058 File Offset: 0x00A7E258
		protected string SharePointActionsReference
		{
			get
			{
				if (string.IsNullOrEmpty(this._workflowActionsAssembly))
				{
					this._workflowActionsAssembly = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.WorkflowActions, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[]
					{
						SPConstant.WSSCurrentStartBuildVersion.ToString(),
						"71e9bce111e9429c"
					});
				}
				return this._workflowActionsAssembly;
			}
		}

		// Token: 0x0601E7C8 RID: 124872 RVA: 0x00A800AC File Offset: 0x00A7E2AC
		protected static bool EnsureAuthorizedType(XmlDocument doc, XmlElement authorizedTypesNode, string assemblyName, string namespaceName, string typeNames, string authorized)
		{
			bool flag = false;
			string text = string.Format(CultureInfo.InvariantCulture, "{0}[@Assembly = '{1}' and @Namespace = '{2}' and @TypeName = '{3}']", new object[] { "authorizedType", assemblyName, namespaceName, typeNames });
			XmlElement xmlElement = authorizedTypesNode.SelectSingleNode(text) as XmlElement;
			if (xmlElement == null)
			{
				flag = true;
				xmlElement = doc.CreateElement("authorizedType");
				xmlElement.SetAttribute("Assembly", assemblyName);
				xmlElement.SetAttribute("Namespace", namespaceName);
				xmlElement.SetAttribute("TypeName", typeNames);
				authorizedTypesNode = authorizedTypesNode.AppendChild(xmlElement) as XmlElement;
			}
			if (string.IsNullOrEmpty(xmlElement.GetAttribute("Authorized")) || string.Compare(xmlElement.GetAttribute("Authorized"), authorized, StringComparison.OrdinalIgnoreCase) != 0)
			{
				flag = true;
				xmlElement.SetAttribute("Authorized", authorized);
			}
			return flag;
		}

		// Token: 0x0601E7C9 RID: 124873 RVA: 0x00A80170 File Offset: 0x00A7E370
		protected static bool RemoveNode(XmlNode baseNode, string subNodePath)
		{
			XmlNode xmlNode = baseNode.SelectSingleNode(subNodePath);
			if (xmlNode != null)
			{
				baseNode.RemoveChild(xmlNode);
				return true;
			}
			return false;
		}

		// Token: 0x04019332 RID: 103218
		private string _workflowActionsAssembly;
	}
}
