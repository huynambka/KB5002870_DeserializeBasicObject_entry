using System;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003237 RID: 12855
	[TargetSchemaVersion("16.0.26.14", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class RegisterWorkflowSafeType2 : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DC2 RID: 40386
		// (get) Token: 0x0601E8BD RID: 125117 RVA: 0x00A84FD8 File Offset: 0x00A831D8
		public override string Description
		{
			get
			{
				return "Register safe workflows types to web.config";
			}
		}

		// Token: 0x0601E8BE RID: 125118 RVA: 0x00A84FE0 File Offset: 0x00A831E0
		public override void Upgrade()
		{
			try
			{
				AuthorizedType[] array = new AuthorizedType[]
				{
					new AuthorizedType
					{
						Assembly = "Microsoft.SharePoint.WorkflowActions, Version=14.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c",
						Namespace = "Microsoft.SharePoint.WorkflowActions",
						TypeName = "*",
						Authorized = "True"
					},
					new AuthorizedType
					{
						Assembly = "Microsoft.SharePoint.WorkflowActions, Version=14.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c",
						Namespace = "Microsoft.SharePoint.WorkflowActions.WithKey",
						TypeName = "*",
						Authorized = "True"
					},
					new AuthorizedType
					{
						Assembly = "Microsoft.Office.Workflow.Actions, Version=14.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c",
						Namespace = "Microsoft.Office.Workflow.Actions",
						TypeName = "*",
						Authorized = "True"
					}
				};
				SPUtility.RegisterAuthorizedTypes(base.AppWebConfigPath, array);
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(506033291U, "Failed to register safe workflows types to web.config, error: {0}", new object[] { ex.Message });
			}
		}
	}
}
