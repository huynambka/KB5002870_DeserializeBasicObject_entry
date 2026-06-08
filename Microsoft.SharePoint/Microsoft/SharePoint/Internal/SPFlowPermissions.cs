using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Internal
{
	// Token: 0x0200148D RID: 5261
	[ClientCallableType(Name = "FlowPermissions", ScriptClientNamespace = "SP.Internal", ServerTypeId = "{7A26287C-5A02-4AD4-9093-0DCD5AF1EB66}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPFlowPermissions
	{
		// Token: 0x17004109 RID: 16649
		// (get) Token: 0x0600D4F7 RID: 54519 RVA: 0x0054607F File Offset: 0x0054427F
		private static SPFlowPermissions.IFlowPermissions FlowPermissions
		{
			get
			{
				return CompMgrRoot.CreateInstance("Microsoft.SharePoint.Connector.FlowPermissions") as SPFlowPermissions.IFlowPermissions;
			}
		}

		// Token: 0x0600D4F8 RID: 54520 RVA: 0x00546090 File Offset: 0x00544290
		[ClientCallableMethod(OperationType = OperationType.Read, IsBeta = true)]
		internal static SPConnectorResult GetFlowPermissionLevelOnList(string listName)
		{
			if (!SPKillSwitch.IsActivated(new Guid("{456890D6-7FF0-4427-BBE6-597BE7139C9E}"), "06/13/2017", "SPFormsCustomization:GetFlowPermissionLevel"))
			{
				ULS.SendTraceTag(23613711U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFlowPermissions:GetFlowPermissionLevelOnList - Calling FlowPermissions module.");
				SPConnectorResult flowPermissionLevelOnList = SPFlowPermissions.FlowPermissions.GetFlowPermissionLevelOnList(SPContext.Current, listName);
				ULS.SendTraceTag(23613712U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFlowPermissions:GetFlowPermissionLevelOnList - Returning from FlowPermissions module.");
				return flowPermissionLevelOnList;
			}
			ULS.SendTraceTag(23613713U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFlowPermissions:GetFlowPermissionLevelOnList - Killswitch activated.");
			throw new ResourceNotFoundException();
		}

		// Token: 0x0200148E RID: 5262
		public interface IFlowPermissions
		{
			// Token: 0x0600D4FA RID: 54522
			SPConnectorResult GetFlowPermissionLevelOnList(SPContext context, string listName);
		}
	}
}
