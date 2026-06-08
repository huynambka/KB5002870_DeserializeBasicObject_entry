using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Access.Server;

[CLSCompliant(false)]
public sealed class RestrictPermissionEventReceiver : SPItemEventReceiver
{
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemAdding(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		try
		{
			CheckPermission(properties);
		}
		catch (Exception ex)
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			ULS.SendExceptionTag(5275734u, ULSCat.msoulscat_ACCSRV14_Data, ex, "RestrictPermissionEventReceiver.ItemAdding: Failed due to exception.");
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemUpdating(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		try
		{
			CheckPermission(properties);
		}
		catch (Exception ex)
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			ULS.SendExceptionTag(5275736u, ULSCat.msoulscat_ACCSRV14_Data, ex, "RestrictPermissionEventReceiver.ItemUpdating: Failed due to exception.");
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemDeleting(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		try
		{
			CheckPermission(properties);
		}
		catch (Exception ex)
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			ULS.SendExceptionTag(5275738u, ULSCat.msoulscat_ACCSRV14_Data, ex, "RestrictPermissionEventReceiver.ItemDeleting: Failed due to exception.");
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemCheckingOut(SPItemEventProperties properties)
	{
		try
		{
			CheckPermission(properties);
		}
		catch (Exception ex)
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			ULS.SendExceptionTag(5275739u, ULSCat.msoulscat_ACCSRV14_Data, ex, "RestrictPermissionEventReceiver.ItemCheckingOut: Failed due to exception.");
		}
	}

	private static void CheckPermission(SPItemEventProperties properties)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I8
		if ((long)(((SPSecurableObject)properties.Web).EffectiveBasePermissions & 0x800) == 0)
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			((SPEventPropertiesBase)properties).ErrorMessage = StringManager.GetString(StringManager.StringId.AuthorizationError_NotMemberOfRole);
		}
	}
}
