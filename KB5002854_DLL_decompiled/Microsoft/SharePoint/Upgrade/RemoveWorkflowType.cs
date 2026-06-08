using System;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.15", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class RemoveWorkflowType : SPWebConfigIisSiteAction
{
	public override string Description => "Remove workflows types from web.config";

	public override void Upgrade()
	{
		try
		{
			AuthorizedType[] authorizedTypes = new AuthorizedType[1]
			{
				new AuthorizedType
				{
					Assembly = "System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089",
					Namespace = "System.CodeDom",
					TypeName = "*",
					Authorized = "True"
				}
			};
			Microsoft.SharePoint.Utilities.SPUtility.UnregisterAuthorizedTypes(base.AppWebConfigPath, authorizedTypes);
		}
		catch (Exception ex)
		{
			base.Log.ErrorTag(505988699u, "Failed to remove workflows types to web.config, error: {0}", ex.Message);
		}
	}
}
