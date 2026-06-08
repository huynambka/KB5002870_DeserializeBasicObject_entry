using System;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.14", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class RegisterWorkflowSafeType2 : SPWebConfigIisSiteAction
{
	public override string Description => "Register safe workflows types to web.config";

	public override void Upgrade()
	{
		try
		{
			AuthorizedType[] authorizedTypes = new AuthorizedType[3]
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
			Microsoft.SharePoint.Utilities.SPUtility.RegisterAuthorizedTypes(base.AppWebConfigPath, authorizedTypes);
		}
		catch (Exception ex)
		{
			base.Log.ErrorTag(506033291u, "Failed to register safe workflows types to web.config, error: {0}", ex.Message);
		}
	}
}
