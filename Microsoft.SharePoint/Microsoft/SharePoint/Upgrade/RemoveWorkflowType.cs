using System;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003238 RID: 12856
	[TargetSchemaVersion("16.0.26.15", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class RemoveWorkflowType : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DC3 RID: 40387
		// (get) Token: 0x0601E8C0 RID: 125120 RVA: 0x00A850F4 File Offset: 0x00A832F4
		public override string Description
		{
			get
			{
				return "Remove workflows types from web.config";
			}
		}

		// Token: 0x0601E8C1 RID: 125121 RVA: 0x00A850FC File Offset: 0x00A832FC
		public override void Upgrade()
		{
			try
			{
				AuthorizedType[] array = new AuthorizedType[]
				{
					new AuthorizedType
					{
						Assembly = "System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089",
						Namespace = "System.CodeDom",
						TypeName = "*",
						Authorized = "True"
					}
				};
				SPUtility.UnregisterAuthorizedTypes(base.AppWebConfigPath, array);
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(505988699U, "Failed to remove workflows types to web.config, error: {0}", new object[] { ex.Message });
			}
		}
	}
}
