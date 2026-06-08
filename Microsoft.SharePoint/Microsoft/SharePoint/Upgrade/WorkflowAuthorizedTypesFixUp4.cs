using System;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200320D RID: 12813
	[TargetSchemaVersion("15.0.1.0", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
	internal class WorkflowAuthorizedTypesFixUp4 : WorkflowAuthorizedTypesFixUpBase
	{
		// Token: 0x17009D98 RID: 40344
		// (get) Token: 0x0601E822 RID: 124962 RVA: 0x00A82166 File Offset: 0x00A80366
		public override string Description
		{
			get
			{
				return "Ban the WorkflowCompiler type and the WhileActivity, ConditionedActivityGroup, and ReplicatorActivity for Workflow 4.0.";
			}
		}

		// Token: 0x0601E823 RID: 124963 RVA: 0x00A82170 File Offset: 0x00A80370
		public override bool UpgradeInternal(XmlDocument doc, XmlElement xeAuthorizedTypes)
		{
			bool flag = false;
			XmlNode xmlNode = doc.SelectSingleNode("configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx");
			XmlElement xmlElement = xmlNode as XmlElement;
			flag |= WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, base.WorkflowSystemActionsReference4, "System.Workflow.*", "WhileActivity", "False");
			flag |= WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, base.WorkflowSystemActionsReference4, "System.Workflow.*", "ConditionedActivityGroup", "False");
			flag |= WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, base.WorkflowSystemActionsReference4, "System.Workflow.*", "ReplicatorActivity", "False");
			flag |= WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, base.SystemWorkflowComponentModel, "System.Workflow.*", "WorkflowCompiler", "False");
			return flag | WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xmlElement, base.SystemWorkflowComponentModel4, "System.Workflow.*", "WorkflowCompiler", "False");
		}
	}
}
