using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Internal;

[ClientCallableType(Name = "FlowPermissions", ScriptClientNamespace = "SP.Internal", ServerTypeId = "{7A26287C-5A02-4AD4-9093-0DCD5AF1EB66}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPFlowPermissions
{
	public interface IFlowPermissions
	{
		SPConnectorResult GetFlowPermissionLevelOnList(SPContext context, string listName);
	}

	private static IFlowPermissions FlowPermissions => CompMgrRoot.CreateInstance("Microsoft.SharePoint.Connector.FlowPermissions") as IFlowPermissions;

	[ClientCallableMethod(OperationType = OperationType.Read, IsBeta = true)]
	internal static SPConnectorResult GetFlowPermissionLevelOnList(string listName)
	{
		SPConnectorResult sPConnectorResult = null;
		if (!SPKillSwitch.IsActivated(new Guid("{456890D6-7FF0-4427-BBE6-597BE7139C9E}"), "06/13/2017", "SPFormsCustomization:GetFlowPermissionLevel"))
		{
			ULS.SendTraceTag(23613711u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFlowPermissions:GetFlowPermissionLevelOnList - Calling FlowPermissions module.");
			sPConnectorResult = FlowPermissions.GetFlowPermissionLevelOnList(SPContext.Current, listName);
			ULS.SendTraceTag(23613712u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFlowPermissions:GetFlowPermissionLevelOnList - Returning from FlowPermissions module.");
			return sPConnectorResult;
		}
		ULS.SendTraceTag(23613713u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFlowPermissions:GetFlowPermissionLevelOnList - Killswitch activated.");
		throw new ResourceNotFoundException();
	}
}
