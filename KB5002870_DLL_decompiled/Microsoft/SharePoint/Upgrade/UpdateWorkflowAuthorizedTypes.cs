using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.2.0")]
internal class UpdateWorkflowAuthorizedTypes : SPWebConfigWebServerAction
{
	public override string Description => "Update the authorized types section of web.config for O15.";

	public override void Upgrade()
	{
		XmlNode xmlNode = base.ConfigWebConfig.SelectSingleNode("configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes");
		if (xmlNode != null && xmlNode is XmlElement xeAuthorizedTypes)
		{
			WorkflowAuthorizedTypesFixUp4 workflowAuthorizedTypesFixUp = new WorkflowAuthorizedTypesFixUp4();
			if (workflowAuthorizedTypesFixUp.UpgradeInternal(base.ConfigWebConfig, xeAuthorizedTypes))
			{
				base.ConfigWebConfigModified = true;
			}
		}
	}
}
