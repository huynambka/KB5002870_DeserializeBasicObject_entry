using System;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.13", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class RegisterWorkflowSafeType : SPWebConfigIisSiteAction
{
	public override string Description => "Register safe workflows types to web.config";

	public override void Upgrade()
	{
		try
		{
			AuthorizedType[] authorizedTypes = new AuthorizedType[4]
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
			Microsoft.SharePoint.Utilities.SPUtility.RegisterAuthorizedTypes(base.AppWebConfigPath, authorizedTypes);
		}
		catch (Exception ex)
		{
			base.Log.ErrorTag(506033292u, "Failed to register safe workflows types to web.config, error: {0}", ex.Message);
		}
	}
}
