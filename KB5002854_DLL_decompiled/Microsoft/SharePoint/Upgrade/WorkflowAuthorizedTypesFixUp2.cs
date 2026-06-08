using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.20.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.4115.1000")]
internal class WorkflowAuthorizedTypesFixUp2 : WorkflowAuthorizedTypesFixUpBase
{
	public override string Description => "Ensure that the application config file contains the removes While, ConditionedActivityGroup, and Replicator from AuthorizedTypes section entries.";

	public override bool UpgradeInternal(XmlDocument doc, XmlElement xeAuthorizedTypes)
	{
		bool result = false;
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.WorkflowSystemActionsReference, "System.Workflow.*", "WhileActivity", "False"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.WorkflowSystemActionsReference, "System.Workflow.*", "ConditionedActivityGroup", "False"))
		{
			result = true;
		}
		if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.WorkflowSystemActionsReference, "System.Workflow.*", "ReplicatorActivity", "False"))
		{
			result = true;
		}
		return result;
	}
}
