using System;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003236 RID: 12854
	[TargetSchemaVersion("16.0.26.13", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class RegisterWorkflowSafeType : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DC1 RID: 40385
		// (get) Token: 0x0601E8BA RID: 125114 RVA: 0x00A84E7E File Offset: 0x00A8307E
		public override string Description
		{
			get
			{
				return "Register safe workflows types to web.config";
			}
		}

		// Token: 0x0601E8BB RID: 125115 RVA: 0x00A84E88 File Offset: 0x00A83088
		public override void Upgrade()
		{
			try
			{
				AuthorizedType[] array = new AuthorizedType[]
				{
					new AuthorizedType
					{
						Assembly = "Microsoft.Office.Access.Server.Application, Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c",
						Namespace = "Microsoft.Office.Access.Server.Macro.Runtime",
						TypeName = "*",
						Authorized = "True"
					},
					new AuthorizedType
					{
						Assembly = "System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089",
						Namespace = "System.CodeDom",
						TypeName = "*",
						Authorized = "True"
					},
					new AuthorizedType
					{
						Assembly = "Microsoft.SharePoint.WorkflowActions, Version=16.0.0.0, Culture=neutral, PublicKeyToken=null",
						Namespace = "Microsoft.SharePoint.WorkflowActions.WithKey",
						TypeName = "*",
						Authorized = "True"
					},
					new AuthorizedType
					{
						Assembly = "Microsoft.SharePoint.WorkflowActions, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c",
						Namespace = "Microsoft.SharePoint.WorkflowActions.WithKey",
						TypeName = "*",
						Authorized = "True"
					}
				};
				SPUtility.RegisterAuthorizedTypes(base.AppWebConfigPath, array);
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(506033292U, "Failed to register safe workflows types to web.config, error: {0}", new object[] { ex.Message });
			}
		}
	}
}
