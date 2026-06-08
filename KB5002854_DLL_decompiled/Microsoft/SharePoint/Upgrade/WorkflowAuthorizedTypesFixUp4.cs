using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.1.0", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
internal class WorkflowAuthorizedTypesFixUp4 : WorkflowAuthorizedTypesFixUpBase
{
	public override string Description => "Ban the WorkflowCompiler type and the WhileActivity, ConditionedActivityGroup, and ReplicatorActivity for Workflow 4.0.";

	public override bool UpgradeInternal(XmlDocument doc, XmlElement xeAuthorizedTypes)
	{
		bool flag = false;
		XmlNode xmlNode = doc.SelectSingleNode("configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes/targetFx");
		XmlElement authorizedTypesNode = xmlNode as XmlElement;
		flag |= WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, base.WorkflowSystemActionsReference4, "System.Workflow.*", "WhileActivity", "False");
		flag |= WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, base.WorkflowSystemActionsReference4, "System.Workflow.*", "ConditionedActivityGroup", "False");
		flag |= WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, base.WorkflowSystemActionsReference4, "System.Workflow.*", "ReplicatorActivity", "False");
		flag |= WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, base.SystemWorkflowComponentModel, "System.Workflow.*", "WorkflowCompiler", "False");
		return flag | WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, authorizedTypesNode, base.SystemWorkflowComponentModel4, "System.Workflow.*", "WorkflowCompiler", "False");
	}
}
