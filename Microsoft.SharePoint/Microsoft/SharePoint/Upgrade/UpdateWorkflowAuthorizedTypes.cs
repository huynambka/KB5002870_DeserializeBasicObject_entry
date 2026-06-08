using System;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003257 RID: 12887
	[TargetSchemaVersion("15.0.2.0")]
	internal class UpdateWorkflowAuthorizedTypes : SPWebConfigWebServerAction
	{
		// Token: 0x17009DED RID: 40429
		// (get) Token: 0x0601E933 RID: 125235 RVA: 0x00A87108 File Offset: 0x00A85308
		public override string Description
		{
			get
			{
				return "Update the authorized types section of web.config for O15.";
			}
		}

		// Token: 0x0601E934 RID: 125236 RVA: 0x00A87110 File Offset: 0x00A85310
		public override void Upgrade()
		{
			XmlNode xmlNode = base.ConfigWebConfig.SelectSingleNode("configuration/System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes");
			if (xmlNode == null)
			{
				return;
			}
			XmlElement xmlElement = xmlNode as XmlElement;
			if (xmlElement == null)
			{
				return;
			}
			WorkflowAuthorizedTypesFixUp4 workflowAuthorizedTypesFixUp = new WorkflowAuthorizedTypesFixUp4();
			if (workflowAuthorizedTypesFixUp.UpgradeInternal(base.ConfigWebConfig, xmlElement))
			{
				base.ConfigWebConfigModified = true;
			}
		}
	}
}
