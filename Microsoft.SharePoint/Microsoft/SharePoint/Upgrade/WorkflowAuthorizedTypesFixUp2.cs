using System;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003203 RID: 12803
	[TargetSchemaVersion("4.0.20.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.4115.1000")]
	internal class WorkflowAuthorizedTypesFixUp2 : WorkflowAuthorizedTypesFixUpBase
	{
		// Token: 0x17009D8C RID: 40332
		// (get) Token: 0x0601E7FB RID: 124923 RVA: 0x00A81567 File Offset: 0x00A7F767
		public override string Description
		{
			get
			{
				return "Ensure that the application config file contains the removes While, ConditionedActivityGroup, and Replicator from AuthorizedTypes section entries.";
			}
		}

		// Token: 0x0601E7FC RID: 124924 RVA: 0x00A81570 File Offset: 0x00A7F770
		public override bool UpgradeInternal(XmlDocument doc, XmlElement xeAuthorizedTypes)
		{
			bool flag = false;
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.WorkflowSystemActionsReference, "System.Workflow.*", "WhileActivity", "False"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.WorkflowSystemActionsReference, "System.Workflow.*", "ConditionedActivityGroup", "False"))
			{
				flag = true;
			}
			if (WorkflowAuthorizedTypesFixUpBase.EnsureAuthorizedType(doc, xeAuthorizedTypes, base.WorkflowSystemActionsReference, "System.Workflow.*", "ReplicatorActivity", "False"))
			{
				flag = true;
			}
			return flag;
		}
	}
}
